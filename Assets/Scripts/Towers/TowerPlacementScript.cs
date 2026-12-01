//Code made by VEROT Loïc

using UnityEngine;
using UnityEngine.InputSystem;

namespace workshopTD
{
    public class TowerPlacementScript : MonoBehaviour
    {
        [Header("Placement Settings")]
        [SerializeField] private GameObject towerPrefabTest;
        private GameObject currentTower;
        [SerializeField] private InputActionReference placeTower;

        [Header("Tower Deadzone")]
        [SerializeField] private float deadZone;
        [SerializeField] private float gridSize = 1f;

        public LayerMask groundLayer;
        public LayerMask towerLayer;

        void Awake()
        {
            //enabled = false;
        }

        void Update()
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, groundLayer))
            {
                Vector3 gridPoint = new Vector3(
                    Mathf.Round(hit.point.x / gridSize) * gridSize,
                    hit.point.y,
                    Mathf.Round(hit.point.z / gridSize) * gridSize
                );

                if (currentTower == null)
                {
                    currentTower = Instantiate(towerPrefabTest, gridPoint, Quaternion.identity);
                }
                else
                {
                    currentTower.transform.position = gridPoint;
                }

                Collider[] colliders = Physics.OverlapBox(gridPoint, new Vector3(deadZone, 0f, deadZone), Quaternion.identity, towerLayer);
                bool canPlace = true;

                foreach (Collider col in colliders)
                {
                    if (col.gameObject == currentTower) continue;
                    canPlace = false;
                    break;
                }

                Renderer previewRenderer = currentTower.GetComponentInChildren<Renderer>();
                previewRenderer.material.color = canPlace ? Color.green : Color.red;

                if (canPlace && placeTower != null && placeTower.action.WasPressedThisFrame())
                {
                    Instantiate(towerPrefabTest, gridPoint, Quaternion.identity);
                    Destroy(currentTower);
                    currentTower = null;
                }
            }
        }
    }
}

