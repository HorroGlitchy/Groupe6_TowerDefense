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
        public static CurrencyManagerScript Instance;

        private void Awake()
        {
            Instance = this;
        }
        private void Start()
        {
            UpdateCurrencyUI();
        }

        public void AddGold(int goldDropped)
        {
            goldAmount += goldDropped;
            UpdateCurrencyUI();
        }

        public void TakeGold(int goldCost)
        {
            goldAmount -= goldCost;
            if (goldAmount <= 0)
            {
                goldAmount = 0;
            }
            UpdateCurrencyUI();
        }

        public bool TryTakeRune(Runes rune, int runeCost)
        {
            if (runeCost <= 0)
                return true;


            switch (rune)
            {
                case Runes.FireRune:
                    if (fireRuneAmount < runeCost)
                        return false;

                    fireRuneAmount -= runeCost;
                    break;

                case Runes.IceRune:
                    if (iceRuneAmount < runeCost)
                        return false;

                    iceRuneAmount -= runeCost;
                    break;

                case Runes.ThunderRune:
                    if (thunderRuneAmount < runeCost)
                        return false;

                    thunderRuneAmount -= runeCost;
                    break;

                default:
                    return false;
            }

            UpdateCurrencyUI();
            return true;
        }

        void UpdateCurrencyUI()
        {
            goldAmountText.text = goldAmount.ToString();
            fireRuneAmountText.text = fireRuneAmount.ToString();
            iceRuneAmountText.text = iceRuneAmount.ToString();
            thunderRuneAmountText.text = thunderRuneAmount.ToString();
        }

        public void CHEAT_LotsOfGold(int amount)
        {
            goldAmount = amount;
            UpdateCurrencyUI();
        }

        public void CHEAT_LotsOfRunes(int amount)
        {
            fireRuneAmount = amount;
            iceRuneAmount = amount;
            thunderRuneAmount = amount;
            UpdateCurrencyUI();
        }
    }
}