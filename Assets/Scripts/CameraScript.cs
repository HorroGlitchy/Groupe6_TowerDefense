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

        private Vector3 dir;
        private Vector3 rotationInput;

        void Update()
        {
            dir = move.action.ReadValue<Vector2>();
            Quaternion rotation = Quaternion.Euler(0, 45f, 0);
            transform.position += rotation * new Vector3(dir.x, 0.0f, dir.y) * moveSpeed * Time.deltaTime;
        }
    }

}
