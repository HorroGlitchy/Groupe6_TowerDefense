//Code made by VEROT Loïc

using UnityEngine;
using UnityEngine.InputSystem;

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
                Debug.Log("Founded a tile!");
             } else
            {
                Debug.Log("No tile founded!");
            }
        }
    }

}
