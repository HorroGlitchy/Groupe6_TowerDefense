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
    [SerializeField] private Button denyUpgrade;

    private static Canvas canvasActif;

    void Start()
    {
        towerUpgradeCanva.enabled = false;
        denyUpgrade.enabled = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        print("hello tower");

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

    public void BuyTowerUpgrade()
    {
        Vector3 pos = transform.position;
        Quaternion rot = transform.rotation;
        Destroy(gameObject);
        Instantiate(upgradePrefab, pos, rot);
    }

    public void DenyChoice()
    {
        denyUpgrade.enabled = false;
    }
}
