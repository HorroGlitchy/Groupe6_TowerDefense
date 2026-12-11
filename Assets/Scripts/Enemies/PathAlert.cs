using UnityEngine;
using UnityEngine.UI;

namespace workshopTD
{
    public class PathAlert : MonoBehaviour
    {
        [SerializeField] private Image alert;
        private int enemyCount = 0;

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
                alert.color = Color.yellow;
            }
            else
            {
                alert.color = Color.white;
            }
        }
    }
}
