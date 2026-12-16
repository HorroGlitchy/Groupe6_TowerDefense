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
        [Range(100, 200)]
        [SerializeField] private int goldDropMin;
        [Range(400, 500)]
        [SerializeField] private int goldDropMax;
        [SerializeField] private int damage;
        [SerializeField] private CurrencyManagerScript currencyManager;
        private int goldDropFinal;

        [Header("Enemy Life")]
        [SerializeField] private Slider lifebar;
        [SerializeField] private int life;
        public int Life => life;

        private bool isInFog = false;
        public bool IsInFog => isInFog;

        private SplineAnimate splineAnimate;
        [SerializeField] private float baseSpeed;
        private float speed;
        [HideInInspector] public UnityEvent<GameObject> onDeath;

        #region LifeFateLogic
        private int fatedDamage;
        private bool fatedToDie = false;
        public bool FatedToDie => fatedToDie;
        #endregion

        private void Awake()
        {
            splineAnimate = GetComponentInChildren<SplineAnimate>();
            speed = baseSpeed;
            splineAnimate.MaxSpeed = speed;
        }

        protected virtual void Start()
        {
            bool isInFog = FogManager.ContainsPoint(transform.position);
            splineAnimate.Play();
            currencyManager = GameObject.Find("CurrencyManager").GetComponent<CurrencyManagerScript>();
            lifebar.maxValue = life;
            lifebar.value = life;
            if (isInFog)
            {
                ToggleRender(show: false);
            }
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
            if (fatedToDie)
                return;
            if (other.gameObject.CompareTag("Fountain"))
            {
                Debug.Log("enemy hit the base");
                BaseFountainScript.Instance.TakeDamageFromEnemy(damage);
                FindAnyObjectByType<WaveManagerScript>().SubCountAllEnemies();
                onDeath.Invoke(gameObject);
                Destroy(gameObject);
                return;
            }
        }

        public void SetIsInFog(bool value)
        {
            isInFog = value;
        }

        public void SlowDown(float amount)
        {
            speed = baseSpeed * amount;
            float prevProgress = splineAnimate.NormalizedTime;
            splineAnimate.MaxSpeed = speed;
            splineAnimate.NormalizedTime = prevProgress;
        }

        public void NormalSpeed()
        {
            speed = baseSpeed;
            float prevProgress = splineAnimate.NormalizedTime;
            splineAnimate.MaxSpeed = speed;
            splineAnimate.NormalizedTime = prevProgress;
        }

        public void AddFatedDamage(int fateDamage)
        {
            fatedDamage += fateDamage;
            if (fatedDamage >= life)
                fatedToDie = true;
        }

        public void RemoveFatedDamage(int fateDamage)
        {
            fatedDamage -= fateDamage;
        }

        public void ToggleRender(bool show)
        {
            SkinnedMeshRenderer[] enemySkinRenderers = transform.GetComponentsInChildren<SkinnedMeshRenderer>();
            for (int i = 0; i < enemySkinRenderers.Length; i++)
            {
                enemySkinRenderers[i].enabled = show;
            }
            Canvas canva = transform.GetComponentInChildren<Canvas>(includeInactive: true);
            if (canva != null)
            {
                canva.gameObject.SetActive(show);
            }
        }

    }

}
