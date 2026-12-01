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
        [SerializeField] private SpellData holdSpell;

        private MouseState mouseState;
        private InputAction clickAction;

        #region Gizmos
        Ray gizmoRay;
        private Vector3 gizmoPoint;
        private bool rayHasHit;
        private const float rayLength = 20f;
        #endregion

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
                    if (!IsHoveringUI())
                    {
                        UpdateGizmoPoint();
                        if (clickAction.WasPressedThisFrame())
                        {
                            Debug.Log("Clicked with spell");
                            mouseState = MouseState.Idle;
                        }
                    }
                    break;
            }
        }

        public void SetHoldSpell(SpellData spell)
        {
            holdSpell = spell;
            mouseState = MouseState.HoldSpell;
        }

        //shout outs unity forums
        //Inpsiration: rtilton1
        //Webpage: https://discussions.unity.com/t/how-to-raycast-onto-a-unity-canvas-ui-image/782699/3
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
        private void UpdateGizmoPoint()
        {
            Ray ray = Camera.main.ScreenPointToRay(Pointer.current.position.ReadValue());
            gizmoRay = ray;
            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {

                gizmoPoint = hit.point;
                rayHasHit = true;
            }
            else
            {
                rayHasHit = false;
            }
        }

        private void OnDrawGizmos()
        {
            switch (mouseState)
            {
                case MouseState.HoldSpell:
                    Vector3 rayOrigin = gizmoRay.origin, rayDirection = gizmoRay.direction * rayLength;
                    Gizmos.DrawRay(rayOrigin, rayDirection);
                    if (rayHasHit)
                    {
                        Gizmos.DrawWireSphere(gizmoPoint, 1f);
                    }
                    break;
            }
        }
    }
}