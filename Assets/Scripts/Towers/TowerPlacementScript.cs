//Code made by VEROT Loïc

using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace workshopTD
{
    public class TowerPlacementScript : MonoBehaviour
    {
        [Header("Placement Settings")]
        public Tower[] towers;
        [Serializable]

        public struct Tower
        {
            public GameObject[] towers;
        }

        [SerializeField] private GameObject towerPrefabTest;
        [SerializeField] private GameObject path;
        private GameObject currentTower;
        [SerializeField] private InputActionReference placeTower;

        [Header("Tower Deadzone")]
        [SerializeField] private float deadZone;
        [SerializeField] private float gridSize = 1f;

        public LayerMask groundLayer;
        public LayerMask towerLayer;

        [SerializeField] private bool isActive = false;

        private TowerScript towerScript;
        private CurrencyManagerScript currencyManagerScript;

        void Awake()
        {
            towerScript = towerPrefabTest.GetComponent<TowerScript>();
            currencyManagerScript = FindAnyObjectByType<CurrencyManagerScript>();
        }



        void Update()
        {
            if (!isActive)
            {
                return;
            }
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, groundLayer))
            {
                bool canPlace = true;

                Vector3 gridPoint = new Vector3(
                    Mathf.Round(hit.point.x / gridSize) * gridSize,
                    hit.point.y,
                    Mathf.Round(hit.point.z / gridSize) * gridSize
                );

                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Path"))
                {
                    canPlace = false;
                }
                else
                {
                    canPlace = true;
                }

                if (currentTower == null)
                {
                    if (towerScript.towerGoldCost <= currencyManagerScript.goldAmount)
                    {
                        currentTower = Instantiate(towerPrefabTest, gridPoint, Quaternion.identity);
                        currentTower.GetComponent<TowerScript>().enabled = false;
                        currentTower.GetComponent<Collider>().enabled = false;
                    }
                }
                else
                {
                    currentTower.transform.position = gridPoint;
                }

                Collider[] colliders = Physics.OverlapBox(gridPoint, new Vector3(deadZone, 0f, deadZone), Quaternion.identity, towerLayer);


                foreach (Collider col in colliders)
                {
                    //Debug.Log(col.gameObject.name);
                    if (col.gameObject == currentTower) continue;
                    canPlace = false;
                    break;
                }

                Renderer previewRenderer = currentTower.GetComponentInChildren<Renderer>();
                previewRenderer.material.color = canPlace ? Color.green : Color.red;

                if (canPlace && placeTower != null && placeTower.action.WasPressedThisFrame())
                {
                    if (towerScript.towerGoldCost <= currencyManagerScript.goldAmount)
                    {
                        print(towerScript.towerGoldCost + " cost of the current tower placed");
                        currencyManagerScript.TakeGold(towerScript.towerGoldCost);
                        Instantiate(towerPrefabTest, gridPoint, Quaternion.identity);

                        Destroy(currentTower);
                        currentTower = null;
                        isActive = false;
                    }
                }
            }
        }


        public void ActivateTowerPlacement(GameObject tower)
        {
            isActive = true;
            towerPrefabTest = tower;
            towerScript = towerPrefabTest.GetComponent<TowerScript>();
        }

    }
}

