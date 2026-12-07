using UnityEngine;
using UnityEngine.UI;

public class BuildingUpgradeScript : MonoBehaviour
{
    [Header("Fountain Options")]
    [SerializeField] private int manaGenerated;
    //[SerializeField] private float manaGenerated;
    [SerializeField] private int upgradeCost;
    [SerializeField] private int maxManaStock;
    [SerializeField] private int manaStock;

    [Header("Fountain UI")]
    [SerializeField] private Slider manaStockUI;

    void Start()
    {
        manaStock = 0;
    }

    void Update()
    {
        
    }
}
