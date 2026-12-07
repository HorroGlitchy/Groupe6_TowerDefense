//Code made by VEROT Loïc

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Splines;
using UnityEngine.UI;

namespace workshopTD
{
    public class EnemyScript : MonoBehaviour
    {
        public enum EnemyType
        {
            Ground,
            Air
        }

        [Header("Enemy Options")]
        [SerializeField] public EnemyType enemyType;
        [Range(1, 8)]
        [SerializeField] private int goldDropMin;
        [Range(8, 20)]
        [SerializeField] private int goldDropMax;
        [SerializeField] private int damage;
        [SerializeField] private CurrencyManagerScript currencyManager;
        private int goldDropFinal;

        [Header("Enemy Life")]
        [SerializeField] private Slider lifebar;
        [Range(0, 100)]
        [SerializeField] private int life;

        private SplineAnimate splineAnimate;
        public UnityEvent<GameObject> onDeath;

        private void Awake()
        {
            splineAnimate = GetComponentInChildren<SplineAnimate>();
        }

        void Start()
        {
            splineAnimate.Play();
            currencyManager = GameObject.Find("CurrencyManager").GetComponent<CurrencyManagerScript>();
            print(currencyManager);
            lifebar.value = life;
            lifebar.maxValue = life;
        }


        public void TakeDamage(int damage)
        {
            life -= damage;
            UpdateBar();
            if (life <= 0)
            {
                FindAnyObjectByType<WaveManagerScript>().SubCountAllEnemies();
                goldDropFinal = Random.Range(goldDropMin, goldDropMax);
                currencyManager.AddGold(goldDropFinal);
                onDeath.Invoke(gameObject);
                Destroy(gameObject);
            }
        }

        private void UpdateBar()
        {
            lifebar.value = life;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.tag == "Fog")
            {
                Debug.Log($"trigger enter fog: {other.name}");
                GetComponent<Renderer>().enabled = false;
            } else if (other.gameObject.CompareTag("Fountain"))
            {
                Debug.Log("enemy hit the base");
                FindAnyObjectByType<BaseFountainScript>().TakeDamageFromEnemy(damage);
                FindAnyObjectByType<WaveManagerScript>().SubCountAllEnemies();
                Destroy(gameObject);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.tag == "Fog")
            {
                Debug.Log($"trigger exit fog: {other.name}");
                GetComponent<Renderer>().enabled = true;
            }
        }
    }

}
