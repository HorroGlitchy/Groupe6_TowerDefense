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
        [SerializeField] private int fountainMaxLife = 100;
        [SerializeField] private int fountainLife;
        [SerializeField] private int manaGenerated;
        [SerializeField] private int maxManaStock;
        [SerializeField] private int manaStock;
        [SerializeField] private int timeTillMana = 1;

        [Header("Fountain UI")]
        [SerializeField] private Slider manaStockUI;
        [SerializeField] private Slider fountainLifeBar;
        private float baseTimer = 0.01f;
        private float timer;

        public static BaseFountainScript Instance;


        private GameObject enemyWhoAttacked;

        private void Awake()
        {
            Instance = this;
        }
        void Start()
        {
            fountainLife = fountainMaxLife;
            fountainLifeBar.value = fountainMaxLife;
            fountainLifeBar.maxValue = fountainMaxLife;

            //manaStock = maxManaStock;
            manaGenerated = 2;
            manaStockUI.value = 0;
            manaStockUI.maxValue = maxManaStock;
        }

        void Update()
        {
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
        private void UpdateManaBar()
        {
            manaStockUI.value = manaStock;
        }

    }
}
