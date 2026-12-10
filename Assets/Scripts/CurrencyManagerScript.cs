//Code made by VEROT Loïc

using TMPro;
using UnityEngine;


namespace workshopTD
{
    public class CurrencyManagerScript : MonoBehaviour
    {
        [Header("Gold")]
        [SerializeField] public int goldAmount = 250;
        [SerializeField] private TMP_Text goldAmountText;

        [Header("Rune")]
        [SerializeField] public int runeAmount = 3;
        [SerializeField] private TMP_Text runeAmountText;

        //[Header("Mana")]
        //[SerializeField] public int manaAmount = 200;
        //[SerializeField] private TMP_Text manaAmountText;



        private void Start()
        {
            UpgradeCurrencyUI();
        }

        public void AddGold(int goldDropped)
        {
            goldAmount += goldDropped;
            UpgradeCurrencyUI();
        }

        public void TakeGold(int goldCost)
        {
            goldAmount -= goldCost;
            print(goldAmount);
            if (goldAmount <= 0)
            {
                goldAmount = 0;
            }
            UpgradeCurrencyUI();
        }

        void UpgradeCurrencyUI()
        {
            goldAmountText.text = goldAmount.ToString();
            runeAmountText.text = runeAmount.ToString();
            //manaAmountText.text = manaAmount.ToString();
        }
    }
}