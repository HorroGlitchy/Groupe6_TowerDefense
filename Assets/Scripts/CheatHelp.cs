using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace workshopTD
{
    public class CheatHelp : MonoBehaviour
    {
        private enum Cheats
        {
            Gold,
            Rune,
            Mana,
            Life
        }

        [SerializeField] private InputActionReference openCheat;
        [SerializeField] private TMP_InputField codeInput;
        [SerializeField] private string[] codes;
        [SerializeField] private float displayTime = .6f;
        [SerializeField] private int goldCheatAmount = 1000000;
        [SerializeField] private int runeCheatAmount = 1000;
        [SerializeField] private int lifeCheatAmount = 10000;

        private CurrencyManagerScript currencyManager;
        private BaseFountainScript fountain;
        private Color baseColor;
        private Color correctCodeColor = Color.green;
        private Color wrongCodeColor = Color.darkRed;
        private float elapsedTime;
        private bool isClosing;

        private void Start()
        {
            baseColor = codeInput.textComponent.color;
            codeInput.onSubmit.AddListener(SubmitCode);
            codeInput.onDeselect.AddListener(LostSelection);
            openCheat.action.performed += OpenCheats;
            currencyManager = CurrencyManagerScript.Instance;
            fountain = BaseFountainScript.Instance;
        }

        private void Update()
        {
            if (isClosing)
            {
                elapsedTime += Time.deltaTime;
                if (elapsedTime > displayTime)
                {
                    HandleInputElem(isOpening: false);
                    isClosing = false;
                }
            }
        }

        private void OpenCheats(InputAction.CallbackContext ctx)
        {
            isClosing = false;
            ChangeColors(baseColor);
            HandleCamera(freeze: true);
            HandleInputElem(isOpening: true);
            codeInput.Select();
        }

        private void HandleInputElem(bool isOpening)
        {
            codeInput.gameObject.SetActive(isOpening);
            codeInput.interactable = isOpening;
            codeInput.text = "";
        }

        private void HandleCamera(bool freeze)
        {
            Camera.main.GetComponent<CameraScript>().FreezeCam(freeze);
        }


        private void SubmitCode(string code)
        {
            int pos = -1;
            bool isValid = false;
            for (int i = 0; i < codes.Length; i++)
            {
                if (code == codes[i])
                {
                    isValid = true;
                    pos = i;
                    break;
                }
            }

            if (!isValid)
            {
                DisplayWrong();
                return;
            }

            ActivateCheat((Cheats)pos);
        }
        private void LostSelection(string arg)
        {
            if (isClosing)
                return;

            HandleCamera(freeze: false);
            HandleInputElem(isOpening: false);
            codeInput.ReleaseSelection();
        }

        private void ActivateCheat(Cheats pos)
        {
            string message = "";
            int value = 0;
            switch (pos)
            {
                case Cheats.Gold:
                    value = goldCheatAmount;
                    message = $"{value} Gold";
                    currencyManager.CHEAT_LotsOfGold(value);
                    break;
                case Cheats.Rune:
                    value = runeCheatAmount;
                    message = $"{value} each rune";
                    currencyManager.CHEAT_LotsOfRunes(value);
                    break;
                case Cheats.Mana:
                    message = "Infinite Mana";
                    fountain.CHEAT_InfiniteMana();
                    break;
                case Cheats.Life:
                    value = lifeCheatAmount;
                    message = $"{value} Life";
                    fountain.CHEAT_LotsOfHealth(value);
                    break;
            }
            DisplaySuccess(message);
        }

        private void DisplayMessage(string message)
        {
            isClosing = true;
            elapsedTime = 0f;
            codeInput.interactable = false;
            codeInput.text = message;
            HandleCamera(freeze: false);
        }
        private void DisplaySuccess(string message)
        {
            DisplayMessage(message);
            ChangeColors(correctCodeColor);
        }
        private void DisplayWrong()
        {
            DisplayMessage("Wrong");
            ChangeColors(wrongCodeColor);
        }
        private void ChangeColors(Color color)
        {
            codeInput.textComponent.color = color;
        }

    }
}