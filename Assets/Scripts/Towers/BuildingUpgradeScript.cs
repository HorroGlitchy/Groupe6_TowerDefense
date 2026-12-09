using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BuildingUpgradeScript : MonoBehaviour, IPointerClickHandler
{
    [Header("Upgrades Options")]
    [SerializeField] private GameObject upgradePrefab;
    [SerializeField] private int upgradeCost;

    [Header("Upgrades UI")]
    [SerializeField] private Canvas towerUpgradeCanva;
    [SerializeField] private Button towerUpgarde;

    private static Canvas canvasActif;

    private bool hasBeenClicked = false;


    void Start()
    {
        towerUpgradeCanva.enabled = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (canvasActif != null && canvasActif != towerUpgradeCanva)
        {
            canvasActif.gameObject.SetActive(false);
        }
            
        if (towerUpgradeCanva.isActiveAndEnabled)
        {
            towerUpgradeCanva.gameObject.SetActive(false);
        }
            
        else
        {
            towerUpgradeCanva.gameObject.SetActive(true);
            canvasActif = towerUpgradeCanva;
        }

        Debug.Log(name + " a été cliqué !");
        towerUpgradeCanva.enabled = true;
    }

    public void BuyTower()
    {

    }

    public void ConfirmChoice()
    {

    }

    public void DenyChoice()
    {

    }
}
