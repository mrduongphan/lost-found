using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections;

[System.Serializable]
public class PopupAnimationSettings
{
    [Header("Animation Timing")]
    public float showDuration = 0.3f;
    public float hideDuration = 0.25f;
    
    [Header("Animation Curves")]
    public AnimationCurve showCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public AnimationCurve hideCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    [Header("Scale Settings")]
    public Vector3 startScale = Vector3.zero;
    public Vector3 targetScale = Vector3.one;
    
    [Header("Optional Fade Effect")]
    public bool useFadeEffect = false;
    public CanvasGroup canvasGroup;
}

public class PopupAnimator : MonoBehaviour
{
    [Header("Animation Settings")]
    public PopupAnimationSettings animationSettings;
    
    [Header("UI References")]
    public GameObject popupPanel;
    public Button[] closeButtons;
    
    [Header("Events")]
    public UnityEvent OnShowStart;
    public UnityEvent OnShowComplete;
    public UnityEvent OnHideStart;
    public UnityEvent OnHideComplete;
    
    private bool isAnimating = false;
    private bool isVisible = false;
    private Coroutine currentAnimation;
    
    void Start()
    {
        InitializePopup();
        SetupCloseButtons();
    }
    
    void InitializePopup()
    {
        if (popupPanel == null)
            popupPanel = gameObject;
            
        // Ẩn popup ban đầu - chỉ ẩn panel chứ không ẩn main GameObject
        if (popupPanel != gameObject)
        {
            popupPanel.SetActive(false);
        }
        else
        {
            // Nếu popupPanel chính là gameObject này, chỉ set scale = 0
            transform.localScale = animationSettings.startScale;
        }
        
        isVisible = false;
        
        // Setup CanvasGroup nếu sử dụng fade effect
        if (animationSettings.useFadeEffect && animationSettings.canvasGroup == null)
        {
            animationSettings.canvasGroup = popupPanel.GetComponent<CanvasGroup>();
            if (animationSettings.canvasGroup == null)
                animationSettings.canvasGroup = popupPanel.AddComponent<CanvasGroup>();
        }
    }
    
    void SetupCloseButtons()
    {
        if (closeButtons != null)
        {
            foreach (Button btn in closeButtons)
            {
                if (btn != null)
                    btn.onClick.AddListener(Hide);
            }
        }
    }
    
    [ContextMenu("Show Popup")]
    public void Show()
    {
        if (isAnimating || isVisible) return;
        
        // Đảm bảo GameObject active trước khi start coroutine
        if (!gameObject.activeInHierarchy)
            gameObject.SetActive(true);
        
        if (currentAnimation != null)
            StopCoroutine(currentAnimation);
            
        currentAnimation = StartCoroutine(ShowAnimation());
    }
    
    [ContextMenu("Hide Popup")]
    public void Hide()
    {
        if (isAnimating || !isVisible) return;
        
        // Kiểm tra GameObject có active không trước khi start coroutine
        if (!gameObject.activeInHierarchy) 
        {
            // Nếu không active, chỉ cần set trạng thái và return
            isVisible = false;
            OnHideComplete?.Invoke();
            return;
        }
        
        if (currentAnimation != null)
            StopCoroutine(currentAnimation);
            
        currentAnimation = StartCoroutine(HideAnimation());
    }
    
    public void Toggle()
    {
        if (isVisible)
            Hide();
        else
            Show();
    }
    
    private IEnumerator ShowAnimation()
    {
        isAnimating = true;
        OnShowStart?.Invoke();
        
        // Hiển thị popup
        if (popupPanel != gameObject)
        {
            popupPanel.SetActive(true);
        }
        isVisible = true;
        
        // Set scale và alpha ban đầu
        popupPanel.transform.localScale = animationSettings.startScale;
        if (animationSettings.useFadeEffect)
            animationSettings.canvasGroup.alpha = 0f;
        
        float elapsedTime = 0f;
        
        while (elapsedTime < animationSettings.showDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float progress = elapsedTime / animationSettings.showDuration;
            float curveValue = animationSettings.showCurve.Evaluate(progress);
            
            // Scale animation
            Vector3 currentScale = Vector3.Lerp(
                animationSettings.startScale, 
                animationSettings.targetScale, 
                curveValue
            );
            popupPanel.transform.localScale = currentScale;
            
            // Fade animation
            if (animationSettings.useFadeEffect)
            {
                animationSettings.canvasGroup.alpha = Mathf.Lerp(0f, 1f, curveValue);
            }
            
            yield return null;
        }
        
        // Đảm bảo giá trị cuối cùng chính xác
        popupPanel.transform.localScale = animationSettings.targetScale;
        if (animationSettings.useFadeEffect)
            animationSettings.canvasGroup.alpha = 1f;
        
        isAnimating = false;
        OnShowComplete?.Invoke();
    }
    
    private IEnumerator HideAnimation()
    {
        isAnimating = true;
        OnHideStart?.Invoke();
        
        float elapsedTime = 0f;
        Vector3 startScale = popupPanel.transform.localScale;
        float startAlpha = animationSettings.useFadeEffect ? animationSettings.canvasGroup.alpha : 1f;
        
        while (elapsedTime < animationSettings.hideDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float progress = elapsedTime / animationSettings.hideDuration;
            float curveValue = animationSettings.hideCurve.Evaluate(progress);
            
            // Scale animation
            Vector3 currentScale = Vector3.Lerp(
                startScale, 
                animationSettings.startScale, 
                curveValue
            );
            popupPanel.transform.localScale = currentScale;
            
            // Fade animation
            if (animationSettings.useFadeEffect)
            {
                animationSettings.canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, curveValue);
            }
            
            yield return null;
        }
        
        // Đảm bảo giá trị cuối cùng chính xác
        popupPanel.transform.localScale = animationSettings.startScale;
        if (animationSettings.useFadeEffect)
            animationSettings.canvasGroup.alpha = 0f;
        
        // Ẩn popup
        if (popupPanel != gameObject)
        {
            popupPanel.SetActive(false);
        }
        isVisible = false;
        
        isAnimating = false;
        OnHideComplete?.Invoke();
    }
    
    // Utility methods
    public bool IsVisible => isVisible;
    public bool IsAnimating => isAnimating;
    
    public void SetAnimationDuration(float showDuration, float hideDuration)
    {
        animationSettings.showDuration = showDuration;
        animationSettings.hideDuration = hideDuration;
    }
    
    public void AddCloseButton(Button button)
    {
        if (button != null)
            button.onClick.AddListener(Hide);
    }
    
    public void RemoveCloseButton(Button button)
    {
        if (button != null)
            button.onClick.RemoveListener(Hide);
    }
}