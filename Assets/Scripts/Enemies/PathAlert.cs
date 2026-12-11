using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace workshopTD
{
    public class PathAlert : MonoBehaviour
    {
        [SerializeField] private Image alert;
        [SerializeField] private AlertGradient gradient;
        [SerializeField] private float alertLoopDuration = 1.0f;

        private int enemyCount = 0;
        private float currentTime = 0f;
        private bool loopIn = true;
        private Coroutine alertCR;

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<EnemyScript>(out EnemyScript enemy))
            {
                enemyCount++;
                enemy.onDeath.AddListener(EnemyDeath);
                CheckAlert();
            }
        }

        private void EnemyDeath(GameObject arg)
        {
            enemyCount--;
            CheckAlert();
        }

        private void CheckAlert()
        {
            if (alert == null)
            {
                return;
            }

            if (enemyCount > 0)
            {
                if (alertCR == null)
                {
                    alertCR = StartCoroutine(AlertRoutine());
                }
            }
            else
            {
                StopCoroutine(alertCR);
                alertCR = null;
                alert.color = Color.white;
            }
        }

        private IEnumerator AlertRoutine()
        {
            Color alertColor = new Color();
            while (true)
            {
                if (loopIn)
                {
                    currentTime += Time.deltaTime;
                    if (currentTime > alertLoopDuration)
                        loopIn = !loopIn;
                }
                else
                {
                    currentTime -= Time.deltaTime;
                    if (currentTime < 0f)
                        loopIn = !loopIn;
                }
                Mathf.Clamp01(currentTime);

                alertColor = gradient.Value.Evaluate(currentTime);
                alert.color = alertColor;
                yield return null;
            }
        }
    }
}
