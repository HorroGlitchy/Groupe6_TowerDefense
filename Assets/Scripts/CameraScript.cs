//Code made by VEROT Loïc

using UnityEngine;
using UnityEngine.InputSystem;

namespace workshopTD
{
    public class CameraScript : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionReference move;
        [SerializeField] private InputActionReference zoom;

        [Header("Movement Statistics")]
        [SerializeField] private float moveSpeed = 10f;

        #region AutoMove
        private static CameraScript Instance;
        private bool isMoving = false;
        private static float OFFSET_Y;
        private static float lerpTime = 0.5f;
        private float currentTime;
        private Vector3 origPos;
        private Vector3 targetPos;
        #endregion

        [Header("Zoom")]
        [SerializeField, Min(2.5f), Tooltip("lowest height above ground")] private float minZoom = 5f;
        [SerializeField, Min(2.5f), Tooltip("highest height above ground")] private float maxZoom = 30f;
        private float currentZoom;
        private float zoomMult = 1f;
        private float minZoomMult = 1f;
        [SerializeField] private float maxZoomMult = 5f;

        private Vector3 dir;
        private Vector3 rotationInput;

        private void Awake()
        {
            Instance = this;
            OFFSET_Y = Instance.transform.position.y;

            if (zoom != null)
            {
                zoom.action.performed += Zoom;
            }
        }

        private void Start()
        {
            if (Physics.Raycast(new Ray(transform.position, transform.forward), out RaycastHit hit))
            {
                currentZoom = (transform.position - hit.point).y;
            }
            SetZoomSpeed();
        }


        void Update()
        {
            if (isMoving)
            {
                currentTime += Time.deltaTime;
                float lerpValue = currentTime / lerpTime;
                if (lerpValue >= 1)
                {
                    transform.position = targetPos;
                    isMoving = false;
                    return;
                }
                transform.position = Vector3.Lerp(origPos, targetPos, lerpValue);
                SetZoomSpeed();
                return;
            }

            dir = move.action.ReadValue<Vector2>();
            //Quaternion rotation = Quaternion.Euler(0, 45f, 0);

            Vector3 pos = transform.position;
            Physics.Raycast(new Ray(transform.position, transform.forward), out RaycastHit hit);
            Vector3 hitPoint = hit.point;
            float y = (transform.position - hitPoint).y;
            if (y < minZoom)
            {
                currentZoom = minZoom;
                SetZoomSpeed();
            }
            else if (y > maxZoom)
            {
                currentZoom = maxZoom;
                SetZoomSpeed();
            }
            pos.y = hitPoint.y + currentZoom;
            transform.position = pos;

            transform.position += new Vector3(dir.y, 0.0f, -dir.x) * moveSpeed * zoomMult * Time.deltaTime;

        }

        public void MoveTo(GameObject Obj)
        {
            Vector3 location = Obj.transform.position;
            Instance.isMoving = true;
            Instance.currentTime = 0;
            Instance.origPos = Instance.transform.position;
            Instance.targetPos = location;
            Instance.targetPos.y = OFFSET_Y;
        }

        private void Zoom(InputAction.CallbackContext ctx)
        {
            Vector2 zoom = ctx.ReadValue<Vector2>();
            if (zoom.magnitude <= 0.001f)
                return;
            Vector3 pos = transform.position;
            pos.y += zoom.y;
            currentZoom += zoom.y;
            transform.position = pos;
            SetZoomSpeed();
        }

        private void SetZoomSpeed()
        {

            float t = Mathf.InverseLerp(minZoom, maxZoom, currentZoom);
            zoomMult = Mathf.Lerp(minZoomMult, maxZoomMult, t);
        }
    }

}
