//Code made by VEROT Loïc

using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace workshopTD
{
    public class BaseFountainScript : MonoBehaviour
    {
        [SerializeField] private int fountainMaxLife = 100;
        [SerializeField] private int fountainLife;
        [SerializeField] private Slider fountainLifeBar;
        private GameObject enemyWhoAttacked;
        void Start()
        {
            fountainLife = fountainMaxLife;
            fountainLifeBar.value = fountainMaxLife;
            fountainLifeBar.maxValue = fountainMaxLife;
        }

        void Update()
        {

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
        
    }

}
