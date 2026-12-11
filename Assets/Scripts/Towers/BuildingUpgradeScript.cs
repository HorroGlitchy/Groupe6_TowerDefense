using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using workshopTD;

public enum Runes
{
    FireRune,
    IceRune,
    ThunderRune
}

[Serializable]
public class TowerCost
{
    public int goldCost;
    public int runeCost;
    public Runes rune;
}

public class BuildingUpgradeScript : MonoBehaviour, IPointerClickHandler
{
    [Header("Upgrades Options")]
    [SerializeField] private GameObject upgradePrefab;
    [SerializeField] private TowerCost cost;

    [Header("Upgrades UI")]
    [SerializeField] private Canvas towerUpgradeCanva;
    [SerializeField] private Button towerUpgrade;
    [SerializeField] private Button denyUpgrade;
    [SerializeField] private Button sellTower;

    private int countTo = 0;

    private static Canvas canvasActif;

    private CurrencyManagerScript currencyManagerScript;
    private TowerScript towerScript;
    void Awake()
    {
        currencyManagerScript = FindAnyObjectByType<CurrencyManagerScript>();
        towerScript = FindAnyObjectByType<TowerScript>();
    }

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
        countTo++;
        if (cost.goldCost <= currencyManagerScript.goldAmount && currencyManagerScript.TryTakeRune(cost.rune, cost.runeCost))
        {
            currencyManagerScript.TakeGold(cost.goldCost);
            //currencyManagerScript.TryTakeRune(cost.rune, cost.runeCost);

            Vector3 pos = transform.position;
            Quaternion rot = transform.rotation;
            Destroy(gameObject);
            Instantiate(upgradePrefab, pos, rot);
        }
    }

    public void DenyChoice()
    {
        denyUpgrade.enabled = false;
    }

    public void SellTower()
    {
        currencyManagerScript.AddGold((cost.goldCost / 2));
        print(cost);
        Destroy(gameObject);
    }
}
