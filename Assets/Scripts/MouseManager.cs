using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace workshopTD
{
    public enum MouseState
    {
        Idle,
        HoldSpell
    }

    public class MouseManager : MonoBehaviour
    {
        private MouseState mouseState;
        public SpellData holdSpell { get; private set; }
        private InputAction clickAction;

        private void Start()
        {
            clickAction = InputSystem.actions.FindAction("Click");
        }

        private void Update()
        {
            switch (mouseState)
            {
                case MouseState.Idle:
                    break;
                case MouseState.HoldSpell:
                    if (clickAction.WasPressedThisFrame())
                    {
                        if (IsHoveringUI())
                            break;
                        Debug.Log("Clicked with spell");
                        mouseState = MouseState.Idle;
                    }
                    break;
            }
        }

        public void SetHoldSpell(SpellData spell)
        {
            holdSpell = spell;
            mouseState = MouseState.HoldSpell;
        }

        private bool IsHoveringUI()
        {
            EventSystem current = EventSystem.current;
            if (current == null)
                return false;

            PointerEventData pointerEventData = new(current);
            pointerEventData.position = Pointer.current.position.ReadValue();
            List<RaycastResult> hits = new();
            current.RaycastAll(pointerEventData, hits);

            if (hits.Count > 0)
            {
                return true;
            }

            return false;
        }
    }
}