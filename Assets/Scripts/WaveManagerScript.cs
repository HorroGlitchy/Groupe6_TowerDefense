//Code made by VEROT Loïc

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

namespace workshopTD
{
    public class WaveManagerScript : MonoBehaviour
    {
        private SplineContainer currentSpline;
        [SerializeField] private Wave[] waves;
        [SerializeField] private SplineContainer[] splines;

        private int randomSpline;
        private static int totalEnemiesOnScene;

        private static bool allEnemiesHaveSpawned = false;

        [Serializable]
        public struct Wave
        {
            public GameObject[] Enemy;
            public float waitTilNextEnemy;
            public float waitTilNextWave;
        }

        private void Start()
        {
            randomSpline = UnityEngine.Random.Range(0, splines.Length);
            currentSpline = splines[randomSpline];
            //Starting spawning the waves
            StartCoroutine(WaveSpawnSystem());
        }

        private IEnumerator WaveSpawnSystem()
        {
            for (int i = 0; i < waves.Length; i++)
            {
                Wave wave = waves[i];

                randomSpline = UnityEngine.Random.Range(0, splines.Length);
                currentSpline = splines[randomSpline];

                Vector3 splinePosition = currentSpline.EvaluatePosition(0);
                Vector3 tangent = currentSpline.EvaluateTangent(0);

                yield return StartCoroutine(WaitNextEnemy(wave, splinePosition, tangent));

                if (i < waves.Length - 1)
                    yield return new WaitForSeconds(wave.waitTilNextWave);
            }

            allEnemiesHaveSpawned = true;
        }

        private IEnumerator WaitNextEnemy(Wave wave, Vector3 splinePosition, Vector3 tangent)
        {
            foreach (GameObject enemy in wave.Enemy)
            {
                GameObject spawnedEnemy = Instantiate(enemy, splinePosition, Quaternion.LookRotation(tangent));
                AddCountAllEnemies();

                //Use Debug.Break(); when want to stop the game and see what happens at the frame.
                //Click the pause button again in the editor to go to the next statement, if another Debug.Break(); is used.

                SplineAnimate enemyAnimation = spawnedEnemy.GetComponentInChildren<SplineAnimate>();

                if (enemyAnimation != null)
                {
                    enemyAnimation.Container = currentSpline;
                }

                yield return new WaitForSeconds(wave.waitTilNextEnemy);
            }
        }

        void AddCountAllEnemies()
        {
            totalEnemiesOnScene += 1;
            //Debug.Log(totalEnemiesOnScene);
        }

        public void SubCountAllEnemies()
        {
            totalEnemiesOnScene -= 1;
            //Debug.Log(totalEnemiesOnScene);

            if (allEnemiesHaveSpawned && totalEnemiesOnScene == 0)
            {
                FindAnyObjectByType<UiManagerScript>().ShowWin();
            }
        }
    }
}

