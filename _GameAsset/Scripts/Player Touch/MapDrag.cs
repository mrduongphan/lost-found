using TMPro;
using UnityEngine;

public class MapDrag : MonoBehaviour
{
    [Header("Movement Settings")]
    public float touchSensitivity = 0.01f;
    public float smoothSpeed = 10f;
    public float minZ = -18;
    public float maxZ = 84f;
    public float minSwipeDistance = 5f;
    private Vector3 touchWorldPosition;

    private Vector3 targetPosition;
    private Vector3 lastTouchPosition;
    private bool isDragging = false;
    private Vector3 velocity = Vector3.zero;

    public Vector2 clampX = new Vector2(-46, 25);
    public Vector2 clampZ = new Vector2(-18, 84);

    private void Start()
    {
        GameLauncher.Instance.PlayerDataManager.SceneToLoad = "Map";
        targetPosition = transform.position;
        cam = Camera.main;
       
    }

    private void Update()
    {
        HandleTouchInput();
        SmoothMove();
    }

    private bool IsPointerOverUI()
    {
        if (Input.touchCount > 0)
        {
            return UnityEngine.EventSystems.EventSystem.current != null &&
                   UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
        }
        return false;
    }

    private void HandleTouchInput()
    {
        if (Input.touchCount == 1 && !IsPointerOverUI())
        {
            Touch touch = Input.GetTouch(0);
            //Ray ray = Camera.main.ScreenPointToRay(touch.position);
            //float distanceToScreen = Mathf.Abs(transform.position.z - Camera.main.transform.position.z);
            //touchWorldPosition = ray.GetPoint(distanceToScreen);
            zCoord = cam.WorldToScreenPoint(transform.position).z;

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    isDragging = true;
                    //lastTouchPosition = touchWorldPosition;
                    offset = transform.position - GetMouseWorldPos(touch.position);
                    break;

                case TouchPhase.Moved:
                    if (isDragging)
                    {
                        Vector3 worldPos = GetMouseWorldPos(touch.position) + offset;

                        // Giữ nguyên trục Y hiện tại, nếu bạn không muốn di chuyển theo Y
                        worldPos.y = transform.position.y;

                        // Áp dụng giới hạn
                        worldPos.x = Mathf.Clamp(worldPos.x, clampX.x, clampX.y);
                        worldPos.z = Mathf.Clamp(worldPos.z, clampZ.x, clampZ.y);

                        // Cập nhật vị trí mục tiêu
                        targetPosition = worldPos;
                    }
                    break;


                case TouchPhase.Ended:
                    isDragging = false;
                    break;
                case TouchPhase.Canceled:
                    isDragging = false;
                    break;
            }
        }
    }

    private void SmoothMove()
    {
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            1f / smoothSpeed
        );
    }

    private Camera cam;
    private Vector3 offset;
    private float zCoord;

    Vector3 GetMouseWorldPos(Vector3 touchPos)
    {
        // Get current mouse position with correct z-distance
        touchPos.z = zCoord;

        return cam.ScreenToWorldPoint(touchPos);
    }

    #region DragMove use mouse event
    //void OnMouseDown()
    //{
    //    zCoord = cam.WorldToScreenPoint(transform.position).z;

    //    // Calculate world offset between object and mouse
    //    offset = transform.position - GetMouseWorldPos(Input.mousePosition);
    //    isDragging = true;
    //}

    //void OnMouseDrag()
    //{
    //    if (isDragging)
    //    {
    //        targetPosition = GetMouseWorldPos(Input.mousePosition) + offset;
    //        SmoothMove();
    //        //transform.position = GetMouseWorldPos() + offset;
    //    }
    //}

    //void OnMouseUp()
    //{
    //    isDragging = false;
    //}
    #endregion
}
