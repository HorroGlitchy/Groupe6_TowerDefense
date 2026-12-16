//Code made by VEROT Loïc

using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static workshopTD.TowerPlacementScript;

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
        [SerializeField] private InputActionReference cancelPlaceTower;

        [Header("Tower Deadzone")]
        [SerializeField] private float deadZone;
        [SerializeField] private float gridSize = 1f;

        public LayerMask groundLayer;
        public LayerMask towerLayer;

        [SerializeField] private bool isActive = false;

        private TowerScript towerScript;
        private CurrencyManagerScript currencyManagerScript;
        public TowerCost cost;

        public static bool IsPlacing;
        public static float LastPlaceTime;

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

                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Path") || hit.collider.gameObject.layer == LayerMask.NameToLayer("Tower"))
                {
                    canPlace = false;
                }
                else
                {
                    canPlace = true;
                }

                if (currentTower == null)
                {
                    currentTower = Instantiate(towerPrefabTest, gridPoint, Quaternion.identity);
                    currentTower.GetComponent<TowerScript>().enabled = false;
                    currentTower.GetComponent<Collider>().enabled = false;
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

                Renderer[] renderers = currentTower.GetComponentsInChildren<Renderer>();
                Color targetColor = canPlace ? Color.green : Color.red;

                foreach (Renderer r in renderers)
                {
                    foreach (Material m in r.materials)
                    {
                        if (m.HasProperty("_Color"))
                            m.SetColor("_Color", targetColor);
                        else if (m.HasProperty("_BaseColor")) 
                            m.SetColor("_BaseColor", targetColor);
                        else if (m.HasProperty("_TintColor")) 
                            m.SetColor("_TintColor", targetColor);
                    }
                }

                if (cancelPlaceTower.action.WasPressedThisFrame())
                {
                    isActive = false;
                    //IsPlacing = false;
                    towerPrefabTest = null;
                    Destroy(currentTower);
                }

                if (canPlace && placeTower != null && placeTower.action.WasPressedThisFrame())
                {
                    if (towerScript.towerGoldCost <= currencyManagerScript.goldAmount && currencyManagerScript.TryTakeRune(cost.rune, cost.runeCost))
                    {
                        print(currentTower + " current tower");
                        print(towerScript.towerGoldCost + " cost of the current tower placed");
                        print(towerScript.cost.runeCost + " cost of rune of the current tower placed");
                        currencyManagerScript.TakeGold(towerScript.towerGoldCost);
                        currencyManagerScript.TryTakeRune(cost.rune, towerScript.cost.runeCost);
                        Instantiate(towerPrefabTest, gridPoint, Quaternion.identity);

                        Destroy(currentTower);
                        currentTower = null;
                        isActive = false;
                        IsPlacing = false;
                        LastPlaceTime = Time.time;
                    }
                }
            }
        }


        public void ActivateTowerPlacement(GameObject tower)
        {
            if (towerScript.towerGoldCost <= currencyManagerScript.goldAmount && currencyManagerScript.TryTakeRune(cost.rune, cost.runeCost))
            {
                isActive = true;
                IsPlacing = true;
                towerPrefabTest = tower;
                towerScript = towerPrefabTest.GetComponent<TowerScript>();
                print(towerScript);
            }
        }

    }
}

