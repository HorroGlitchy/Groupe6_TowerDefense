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
        [SerializeField] public int fireRuneAmount = 3;
        [SerializeField] private TMP_Text fireRuneAmountText;
        [SerializeField] public int iceRuneAmount = 3;
        [SerializeField] private TMP_Text iceRuneAmountText;
        [SerializeField] public int thunderRuneAmount = 3;
        [SerializeField] private TMP_Text thunderRuneAmountText;

        [Header("Mana")]
        [SerializeField] public int manaAmount = 200;
        [SerializeField] private TMP_Text manaAmountText;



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
            if (goldAmount <= 0)
            {
                goldAmount = 0;
            }
            UpgradeCurrencyUI();
        }

        public bool TryTakeRune(Runes rune, int runeCost)
        {
            bool canTake = false;

            switch (rune)
            {
                case Runes.FireRune:
                    if (fireRuneAmount >= 1)
                    {
                        canTake = true;
                        print(runeCost + " rune cost");
                        fireRuneAmount -= runeCost;
                    }
                    break;

                case Runes.IceRune:
                    if (iceRuneAmount >= 1)
                    {
                        canTake = true;
                        iceRuneAmount -= runeCost;
                        print(iceRuneAmount + " ice rune");
                    }
                    break;

                case Runes.ThunderRune:
                    if (thunderRuneAmount >= 1)
                    {
                        canTake = true;
                        thunderRuneAmount -= runeCost;
                        print(thunderRuneAmount + " thunder rune");
                    }
                    break;
            }



            UpgradeCurrencyUI();
            return canTake;
        }

        void UpgradeCurrencyUI()
        {
            goldAmountText.text = goldAmount.ToString();
            fireRuneAmountText.text = fireRuneAmount.ToString();
            iceRuneAmountText.text = iceRuneAmount.ToString();
            thunderRuneAmountText.text = thunderRuneAmount.ToString();
            manaAmountText.text = manaAmount.ToString();
        }
    }
}