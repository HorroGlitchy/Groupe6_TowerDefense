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

        public LayerMask groundLayer;

        void Start()
        {
        }

        void Update()
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, groundLayer))
            {
                Collider[] colliders = Physics.OverlapBox(hit.point, new Vector3(deadZone, 0f, deadZone));
                if (currentTower == null)
                {
                    //if (towerPrefabTest.GetComponent<TowerScript>().towerCost <= FindAnyObjectByType<GoldManagerScript>().goldAmount)
                    //{
                    currentTower = Instantiate(towerPrefabTest, hit.point, Quaternion.identity);
                    //}
                }

                else
                {
                    currentTower.transform.position = hit.point;
                }

                //Checking numbers of colliders to know if it can place towers (if it works, it works. I'll modify it later)
                Renderer previewRenderer = currentTower.GetComponentInChildren<Renderer>();

                if (colliders.Length >= 6)
                {
                    previewRenderer.material.color = Color.red;
                }
                else
                {
                    previewRenderer.material.color = Color.green;
                }

                if (placeTower != null && placeTower.action.WasPressedThisFrame() && colliders.Length < 6)
                {
                    //if (towerPrefabTest.GetComponent<TowerScript>().towerCost <= FindAnyObjectByType<GoldManagerScript>().goldAmount)
                    //{
                    //FindAnyObjectByType<GoldManagerScript>().TakeGold(towerPrefabTest.GetComponent<TowerScript>().towerCost);
                    Instantiate(towerPrefabTest, hit.point, Quaternion.identity);
                    //}
                }
            }

        }

    }
}
