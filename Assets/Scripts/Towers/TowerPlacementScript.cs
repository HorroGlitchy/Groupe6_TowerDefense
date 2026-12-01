//Code made by VEROT Loïc

using UnityEngine;
using UnityEngine.InputSystem;

namespace workshopTD
{
    public class TowerPlacementScript : MonoBehaviour
    {
        [SerializeField] private InputActionReference selectTile;
        [SerializeField] private GameObject currentTileCibled;
        public LayerMask towerPlacement;
        void Start()
        {
        
        }

        void Update()
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                 Vector2 mousePos = Mouse.current.position.ReadValue();
                 Ray ray = Camera.main.ScreenPointToRay(mousePos);
                 RaycastHit hit;
                 if (Physics.Raycast(ray, out hit, towerPlacement))
                 {
                    currentTileCibled = hit.collider.gameObject;
                    Debug.Log("Tile founded!");
                 } else
                 {
                    currentTileCibled = null;
                    Debug.Log("No tile founded!");
                 }
            }
        }

    }

}
