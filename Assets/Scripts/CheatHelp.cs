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
        private Color baseColor;
        private Color correctCodeColor = Color.green;
        private Color wrongCodeColor = Color.darkRed;

        private void Start()
        {
            baseColor = codeInput.colors.normalColor;
            codeInput.onSubmit.AddListener(SubmitCode);
            codeInput.onDeselect.AddListener(LostSelection);
            openCheat.action.performed += OpenCheats;
        }


        private void OpenCheats(InputAction.CallbackContext ctx)
        {
            HandleCamera(freeze: true);
            codeInput.gameObject.SetActive(true);
            codeInput.interactable = true;
            codeInput.Select();
            EventSystem.current.SetSelectedGameObject(codeInput.gameObject);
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
                LostSelection(code);
                return;
            }

            ActivateCheat((Cheats)pos);
            codeInput.ReleaseSelection();
            HandleCamera(freeze: false);
        }
        private void LostSelection(string arg)
        {
            Debug.Log(arg);
            codeInput.interactable = false;
            codeInput.ReleaseSelection();
            HandleCamera(freeze: false);
        }

        private void ActivateCheat(Cheats pos)
        {
            string message = "";
            switch (pos)
            {
                case Cheats.Gold:
                    message = "+ XXXX Gold";
                    break;
                case Cheats.Rune:
                    message = "+ XXXX Rune";
                    break;
                case Cheats.Mana:
                    message = "+ XXXX Mana";
                    break;
                case Cheats.Life:
                    message = "+ XXXX Life";
                    break;
            }
            DisplaySucess(message);
        }

        private void DisplaySucess(string message)
        {
            DisplayMessage(message);
            ChangeColors(correctCodeColor);
        }

        private void DisplayMessage(string message)
        {
            codeInput.interactable = false;
            codeInput.text = message;
        }
        private void ChangeColors(Color color)
        {
            ColorBlock colors = codeInput.colors;
            colors.normalColor = color;
            codeInput.colors = colors;
        }

        private void DisplayWrongCode()
        {
            DisplayMessage("Wrong");
            ChangeColors(wrongCodeColor);
        }
    }
}