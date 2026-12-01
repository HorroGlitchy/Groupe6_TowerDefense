using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace workshopTD
{
    public enum MouseState
    {
        Idle,
        HoldingSpell
    }

    public class MouseManager : MonoBehaviour
    {
        #region serialized
        [Header("SerializedFields")]
        [SerializeField] private GameObject circlePrefab;
        #endregion

        #region logic
        private GameObject currentSpell;
        private SpellData currentData;

        private MouseState mouseState;
        private InputAction clickAction;
        #endregion

        #region feedback
        private GameObject circleInstance;
        private Material CircleMaterial;

        private bool validPosition;
        private const float pointOffset = 0.5f;
        #endregion


        #region Gizmos
        Ray gizmoRay;
        private Vector3 rayPoint;
        private bool rayHasHit;
        private const float rayLength = 20f;
        #endregion

        private void Start()
        {
            clickAction = InputSystem.actions.FindAction("Click");
            if (circlePrefab != null)
            {
                circleInstance = Instantiate(circlePrefab);
                float EulerX = circleInstance.transform.localEulerAngles.x;
                if (EulerX > 90.1f || EulerX < 89.9f)
                    circleInstance.transform.forward = Vector3.down;
                circleInstance.SetActive(false);
                CircleMaterial = circleInstance.GetComponent<Renderer>().material;
            }
        }

        private void Update()
        {
            switch (mouseState)
            {
                case MouseState.Idle:
                    break;
                case MouseState.HoldingSpell:
                    bool hoverUI = IsHoveringUI();
                    if (Cursor.visible != hoverUI)
                    {
                        SetMouseVisibile(hoverUI);
                    }

                    if (!hoverUI)
                    {
                        CheckMouseRay();
                        UpdateFeedback();
                        if (clickAction.WasPressedThisFrame())
                        {
                            CastSpell(rayPoint);
                            ClearState();
                        }
                    }
                    break;
            }
        }

        public void SetHoldSpell(GameObject spell)
        {
            currentSpell = spell;
            currentData = currentSpell.GetComponent<BaseSpell>().SpellData;
            mouseState = MouseState.HoldingSpell;
            SetMouseVisibile(false);
        }

        private void CastSpell(Vector3 rayPoint)
        {

            GameObject clone = Instantiate(currentSpell);
            clone.transform.position = rayPoint;
            Debug.Log("Clicked with spell");
        }

        public void ClearState()
        {
            mouseState = MouseState.Idle;
            SetMouseVisibile(true);
            currentSpell = null;
            currentData = null;
            UpdateFeedback();
        }

        private static void SetMouseVisibile(bool value)
        {
            Cursor.visible = value;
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

        private void CheckMouseRay()
        {
            Ray ray = Camera.main.ScreenPointToRay(Pointer.current.position.ReadValue());
            gizmoRay = ray;

            if (Physics.Raycast(ray, out RaycastHit hit, 100f))
            {
                rayHasHit = true;
                rayPoint = hit.point;
                validPosition = Vector3.Dot(hit.normal, Vector3.up) > 0.8f;
            }
            else
            {
                rayHasHit = false;
            }
        }
        private void UpdateFeedback()
        {
            if (!(currentSpell != null && rayHasHit))
            {
                circleInstance.SetActive(false);
                return;
            }

            circleInstance.SetActive(true);
            circleInstance.transform.localScale = Vector3.one * currentData.Size;
            Vector3 circlePos = rayPoint + (Vector3.up * pointOffset);
            circleInstance.transform.position = circlePos;
            int val = validPosition ? 1 : 0;
            CircleMaterial.SetInt("_ValidPos", val);
        }

        private void OnDrawGizmos()
        {
            switch (mouseState)
            {
                case MouseState.HoldingSpell:
                    Vector3 rayOrigin = gizmoRay.origin, rayDirection = gizmoRay.direction * rayLength;
                    Gizmos.DrawRay(rayOrigin, rayDirection);
                    if (rayHasHit)
                    {
                        Gizmos.DrawWireSphere(rayPoint, 1f);
                    }
                    break;
            }
        }
    }
}