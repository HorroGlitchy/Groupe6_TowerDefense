//Code made by VEROT Loïc

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;
using static UnityEngine.GraphicsBuffer;

namespace workshopTD
{
    public class CameraScript : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionReference move;

        [Header("Movement Statistics")]
        [SerializeField] private float moveSpeed = 10f;

        #region AutoMove
        private static CameraScript Instance;
        private bool isMoving = false;
        private static readonly float OFFSET_XZ = -9.43f;
        private static readonly float OFFSET_Y = 19.04504f;
        private static readonly Vector3 OFFSET = new(OFFSET_XZ, 0f, OFFSET_XZ);
        private static float lerpTime = 0.5f;
        private float currentTime;
        private Vector3 origPos;
        private Vector3 targetPos;
        #endregion

        private Vector3 dir;
        private Vector3 rotationInput;

        private void Awake()
        {
            Instance = this;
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
                return;
            }

            dir = move.action.ReadValue<Vector2>();
            Quaternion rotation = Quaternion.Euler(0, 45f, 0);
            transform.position += rotation * new Vector3(dir.x, 0.0f, dir.y) * moveSpeed * Time.deltaTime;
        }

        public void MoveTo(GameObject Obj)
        {
            Vector3 location = Obj.transform.position;
            Instance.isMoving = true;
            Instance.currentTime = 0;
            Instance.origPos = Instance.transform.position;
            Instance.targetPos = location + OFFSET;
            Instance.targetPos.y = OFFSET_Y;
        }
    }

}
