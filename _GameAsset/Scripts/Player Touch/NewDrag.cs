using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine.UI;
public class SmoothDragDropLift3D : MonoBehaviour
{
    private Ray _ray;
    private Camera _mainCam;
    // Biến cho SmoothDamp
    [SerializeField] Trash trash;
    [SerializeField] TutorialTrash tutorialTrash;
    [SerializeField] LayerMask _dragLayer;
    [SerializeField] LayerMask _groundLayer;
    [SerializeField] LayerMask _customerLayer;
    [SerializeField] LayerMask _trashLayer;
    [SerializeField] float _maxRayCastDistance = 100f;
    [SerializeField] float _fixedY = 1.0f;
    [SerializeField] GameObject uiItemName;
    [SerializeField] TMP_Text uiTextName;
    //[SerializeField] TMP_Text uiTextValue;
    [SerializeField] float _snapDistance = 2.0f; // Khoảng cách để phát hiện target object gần nhất
    [SerializeField] float _snapDuration = 0.5f; // Thời gian để snap đến target object
    [SerializeField] float _snapHeight = 1.0f;
    [SerializeField] float _trashCheckDistance = 2.0f;
    Rigidbody _draggingObject;
    Vector3 _hitGround;
    Vector3 _currentVelocity;
    bool _isDragging;
    Touch _touch;
    RectTransform _uiPos;
    [SerializeField] float _dragSmoothing = 15f;
    private int _originalLayer;
    private bool isHavingTrash = false;
    private void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        _mainCam = Camera.main;
        _maxRayCastDistance = _mainCam.farClipPlane;
        _uiPos = uiItemName.GetComponent<RectTransform>();

    }

    private void Update()
    {

        if (Input.touchCount > 0)
        {
            _touch = Input.GetTouch(0);
            if (_touch.phase == TouchPhase.Began && !_isDragging)
            {
                // Nếu chạm vào UI thì không drag
                if (IsTouchOverAnyUI(_touch.position)) return;
                StartDrag();
            }
            else if (_touch.phase == TouchPhase.Ended && _isDragging)
            {
                EndDrag();
            }
        }
    }

    private void StartDrag()
    {
        _ray = _mainCam.ScreenPointToRay(_touch.position);
        if (Physics.Raycast(_ray, out RaycastHit hitItem, _maxRayCastDistance, _dragLayer))
        {

            if (hitItem.rigidbody)
            {
                if (Physics.Raycast(_ray, out RaycastHit hitGround, _maxRayCastDistance, _groundLayer))
                {
                    _hitGround = hitGround.point;
                }
                _draggingObject = hitItem.rigidbody;
                _draggingObject.velocity = Vector3.zero;
                _draggingObject.isKinematic = true;
                _originalLayer = _draggingObject.gameObject.layer;
                _draggingObject.gameObject.layer = LayerMask.NameToLayer("Dragging");
                ItemID itemID = _draggingObject.GetComponent<ItemID>();
                //check spray
                Spray spray = _draggingObject.GetComponentInChildren<Spray>(true);
                if (spray)
                    spray.StartSpray();

                QRCodeReaderGamePlay qRCodeReaderGamePlay = _draggingObject.GetComponentInChildren<QRCodeReaderGamePlay>();
                if (qRCodeReaderGamePlay)
                {
                    qRCodeReaderGamePlay.StartScan();
                    uiTextName.text = "QR Code Reader";
                    uiItemName.SetActive(true);

                }
                // Chỉ hiện UI nếu object có layer là "Item"
                if (itemID)
                {
                    bool hasMagnifyingGlass = PlayerPrefs.GetInt("MagnifiyingGlass", 0) == 1;

                    if (hasMagnifyingGlass)
                    {
                        uiTextName.text = $"{itemID.ItemName} - ${itemID.value}";
                    }
                    else
                    {
                        uiTextName.text = itemID.ItemName;
                    }

                    _uiPos.position = new Vector2(0, 200) + _touch.position;
                    uiItemName.SetActive(true);
                }
                else
                // hiện tên item khi drag note
                {
                    TMP_Text tMP_Text = _draggingObject.gameObject.GetComponentInChildren<TMP_Text>();
                    if (tMP_Text != null)
                    {
                        string text = tMP_Text.text.Replace("-", "");
                        uiTextName.text = GameManager.Instance.itemDatabase.items[CustomerManager.Instance.CustomerWaitDict[int.Parse(text)].ItemId - 1].itemName;
                        uiItemName.SetActive(true);
                    }
                }
                _isDragging = true;
            }

        }
    }

    private void EndDrag()
    {
        if (_draggingObject)
        {
            if (isHavingTrash)
                if (trash) trash.SetAnimBool(false);
                else tutorialTrash.SetAnimBool(false);
            Rigidbody objectToCheck = _draggingObject;
            uiItemName.SetActive(false);
            if (_originalLayer == LayerMask.NameToLayer("Item"))
            {
                Collider[] nearbyTargets = Physics.OverlapSphere(objectToCheck.position, _snapDistance, _customerLayer);

                if (nearbyTargets.Length > 0)
                {
                    StartCoroutine(SnapToCustomer(objectToCheck, nearbyTargets));
                }
                else
                {
                    objectToCheck.isKinematic = false;
                    objectToCheck.gameObject.layer = _originalLayer;
                }
            }
            else
            {
                Spray spray = _draggingObject.GetComponentInChildren<Spray>();
                if (spray)
                    spray.EndSpray();
                QRCodeReaderGamePlay qRCodeReaderGamePlay = _draggingObject.GetComponentInChildren<QRCodeReaderGamePlay>();
                if (qRCodeReaderGamePlay)
                    qRCodeReaderGamePlay.EndScan();
                objectToCheck.isKinematic = false;
                objectToCheck.gameObject.layer = _originalLayer;


            }

            _draggingObject = null;
        }

        _isDragging = false;
    }
    #region Snap to customer
    // Coroutine mới để xử lý snap vào customer chỉ khi đã tìm thấy target
    private IEnumerator SnapToCustomer(Rigidbody objectToSnap, Collider[] nearbyTargets)
    {
        // Tìm target gần nhất
        Transform nearestTarget = nearbyTargets[0].transform;
        float closestDistance = Vector3.Distance(objectToSnap.position, nearbyTargets[0].transform.position);

        for (int i = 1; i < nearbyTargets.Length; i++)
        {
            float distance = Vector3.Distance(objectToSnap.position, nearbyTargets[i].transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearestTarget = nearbyTargets[i].transform;
            }
        }

        // Debug.Log($"Snapping to target: {nearestTarget.name}");

        // Vị trí snap đến (phía trên target)
        Vector3 snapPosition = new Vector3(
            nearestTarget.position.x,
            nearestTarget.position.y + _snapHeight,
            nearestTarget.position.z
        );
        // Di chuyển đối tượng đến vị trí snap
        yield return StartCoroutine(SnapToPosition(objectToSnap, snapPosition));
        nearbyTargets = null;
        // Sau khi snap xong, set layer thành Customer
        objectToSnap.gameObject.layer = LayerMask.NameToLayer("Item");

        //Debug.Log($"Snap completed to {nearestTarget.name}, object layer set to Customer");
    }

    // Coroutine để di chuyển mượt đến vị trí snap
    private IEnumerator SnapToPosition(Rigidbody objectToSnap, Vector3 targetPosition)
    {
        float elapsedTime = 0f;
        Vector3 startingPosition = objectToSnap.position;

        // Đảm bảo object vẫn là kinematic trong quá trình snap để không bị ảnh hưởng bởi vật lý
        objectToSnap.isKinematic = true;

        // Tạo hiệu ứng di chuyển mượt đến target
        while (elapsedTime < _snapDuration)
        {
            // Sử dụng hàm EaseInOutQuad để tạo chuyển động mượt mà hơn
            float t = EaseInOutQuad(elapsedTime / _snapDuration);
            objectToSnap.position = Vector3.Lerp(startingPosition, targetPosition, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        objectToSnap.isKinematic = false;
        // Đảm bảo object ở đúng vị trí cuối cùng
        objectToSnap.position = targetPosition;

        // Giữ kinematic = true để đối tượng không rơi khỏi target
        // Không tắt kinematic để giữ đối tượng cố định tại vị trí snap

    }

    // Hàm tạo hiệu ứng easing cho chuyển động mượt mà hơn
    private float EaseInOutQuad(float t)
    {
        return t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
    }
    #endregion
    private void FixedUpdate()
    {
        if (_isDragging && _draggingObject)
        {
            MoveUIName();
            _ray = _mainCam.ScreenPointToRay(_touch.position);

            Ray trashRay = new Ray(_draggingObject.position, (-_mainCam.transform.position + _draggingObject.position).normalized);
            isHavingTrash = Physics.Raycast(trashRay, _trashCheckDistance, _trashLayer);
            if (tutorialTrash) tutorialTrash.SetAnimBool(isHavingTrash);
            else
                trash.SetAnimBool(isHavingTrash);

            if (Physics.Raycast(_ray, out RaycastHit hitGround, _maxRayCastDistance, _groundLayer))
            {
                _hitGround = Vector3.MoveTowards(hitGround.point, _ray.origin, _fixedY);
            }
            else
            {
                // Compute intersection of the ray with the horizontal plane at Y = fixedY
                float t = (_ray.origin.y - _fixedY) / -_ray.direction.y; // Solve for distance along the ray
                Vector3 pointOnPlane = _ray.origin + _ray.direction * t; // Get the world position

                // Keep Y fixed
                _hitGround = new Vector3(pointOnPlane.x, _fixedY, pointOnPlane.z);

            }

            Vector3 smoothedPosition = Vector3.SmoothDamp(
                _draggingObject.position,
                _hitGround,
                ref _currentVelocity,
                1f / _dragSmoothing // smoothTime = 1/dragSmoothing để bạn vẫn chỉnh bằng tham số dragSmoothing
            );
            _draggingObject.MovePosition(smoothedPosition);
            //_deltaPos = _mainCam.ScreenToWorldPoint(Input.mousePosition); //Ko can thiet
        }
    }

    private void MoveUIName()
    {
        if (_uiPos)
            _uiPos.position = new Vector2(0, 150) + _touch.position;
    }
    public static bool IsTouchOverAnyUI(Vector2 touchPosition)
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = touchPosition;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (var result in results)
        {
            // Nếu chạm vào UI mà không có tag "notLock" thì chặn drag
            if (!result.gameObject.CompareTag("notLock"))
            {
                return true;
            }
        }
        return false;
    }
}