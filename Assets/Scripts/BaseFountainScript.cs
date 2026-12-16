//Code made by VEROT Loïc

using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace workshopTD
{
    public class BaseFountainScript : MonoBehaviour
    {
        [Header("Fountain Options")]
        [SerializeField] private int fountainMaxLife = 1000;
        [SerializeField] private int fountainLife;
        [SerializeField] private int manaGenerated;
        [SerializeField] private int maxManaStock;
        [SerializeField] public int manaStock;
        [SerializeField] private float timeTillMana = 0.2f;

        [Header("Fountain UI")]
        [SerializeField] public Slider manaStockUI;
        [SerializeField] private Slider fountainLifeBar;
        private float baseTimer = 0.01f;
        private float timer;

        private bool CHEAT_infMana = false;

        public static BaseFountainScript Instance;


        private GameObject enemyWhoAttacked;

        private void Awake()
        {
            Instance = this;
            fountainLifeBar.value = fountainLife;
        }
        void Start()
        {
            fountainLife = fountainMaxLife;
            fountainLifeBar.value = fountainLife;
            fountainLifeBar.maxValue = fountainMaxLife;

            manaGenerated = 6;
            manaStockUI.value = 0;
            manaStockUI.maxValue = maxManaStock;
        }

        void Update()
        {
            fountainLifeBar.value = fountainLife;
            if (CHEAT_infMana)
            {
                manaStock = maxManaStock;
                UpdateManaBar();
                return;
            }
            timer = timer += Time.deltaTime;
            if (timer >= timeTillMana)
            {
                manaStock += manaGenerated;
                timer = baseTimer;
                if (manaStock >= maxManaStock)
                {
                    manaStock = maxManaStock;
                }
                UpdateManaBar();
            }
        }

        public void TakeDamageFromEnemy(int enemyDamage)
        {
            //Debug.Log()
            fountainLife -= enemyDamage;
            fountainLifeBar.value = fountainLife;

            if (fountainLife <= 0)
            {
                FindAnyObjectByType<UiManagerScript>().ShowLose();
            }
        }
        public void UpdateManaBar()
        {
            manaStockUI.value = manaStock;
        }

        private void UpgradeManaBar()
        {
            manaStockUI.maxValue = maxManaStock;
            manaStockUI.value = manaStock;
        }

        public void CHEAT_InfiniteMana()
        {
            CHEAT_infMana = true;
            maxManaStock = 10000000;
            manaStock = maxManaStock;
            UpgradeManaBar();
        }

        public void CHEAT_LotsOfHealth(int amount)
        {
            fountainMaxLife = amount;
            fountainLife = fountainMaxLife;
            fountainLifeBar.maxValue = fountainMaxLife;
            fountainLifeBar.value = fountainLife;
        }

    }
}
