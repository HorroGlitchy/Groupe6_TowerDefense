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
    [SerializeField] private Button towerUpgrade;
    [SerializeField] private Button confirmUpgrade;
    [SerializeField] private Button denyUpgrade;

    private static Canvas canvasActif;

    private bool hasBeenClicked = false;


    void Start()
    {
        towerUpgradeCanva.enabled = false;
        confirmUpgrade.enabled = false;
        denyUpgrade.enabled = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        print("hello tower");
        //if (EventSystem.current.IsPointerOverGameObject())
        //    return;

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
            confirmUpgrade.enabled = false;
            denyUpgrade.enabled = false;
            canvasActif = towerUpgradeCanva;
        }

        Debug.Log(name + " a été cliqué !");
        towerUpgradeCanva.enabled = true;
    }

    public void BuyTowerUpgrade()
    {
        towerUpgrade.enabled = false;
        denyUpgrade.enabled = true;
        confirmUpgrade.enabled = true;
    }

    public void ConfirmChoice()
    {
        Instantiate(upgradePrefab, gameObject.transform);
        Destroy(gameObject);
    }

    public void DenyChoice()
    {
        confirmUpgrade.enabled = false;
        denyUpgrade.enabled = false;
    }
}
