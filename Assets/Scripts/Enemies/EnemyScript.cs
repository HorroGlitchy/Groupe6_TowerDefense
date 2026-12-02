//Code made by VEROT Loïc

using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UI;

namespace workshopTD
{
    public class EnemyScript : MonoBehaviour
    {
        [Header("Enemy Options")]
        [Range(1, 8)]
        [SerializeField] private int goldDropMin;
        [Range(8, 20)]
        [SerializeField] private int goldDropMax;
        //[SerializeField] private GoldManagerScript goldManager;
        private int goldDropFinal;

        [Header("Enemy Life")]
        [SerializeField] private Slider lifebar;
        [Range(0, 100)]
        [SerializeField] private int life;

        private SplineAnimate splineAnimate;

        private void Awake()
        {
            splineAnimate = GetComponentInChildren<SplineAnimate>();
        }

        private void Start()
        {
            splineAnimate.Play();
        }

    }

}
