using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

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
        [SerializeField, FormerlySerializedAs("circlePrefab")] private GameObject feedbackPrefab;
        #endregion

        #region logic
        private GameObject currentSpell;
        private SpellData currentData;

        private MouseState mouseState;
        private InputAction clickAction;
        private const float spellOffset = 0.5f;
        #endregion

        #region feedback
        [Header("Feedback")]
        [SerializeField] private Material circleMat;
        [SerializeField] private Material boxMat;
        private GameObject feedbackInstance;
        private Renderer feedbackRenderer;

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
            if (feedbackPrefab != null)
            {
                feedbackInstance = Instantiate(feedbackPrefab);
                feedbackInstance.SetActive(false);
                feedbackRenderer = feedbackInstance.GetComponent<Renderer>();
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
                        if (clickAction.WasPressedThisFrame() && validPosition)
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
            if (spell == null)
            {
                return;
            }

            if (spell.TryGetComponent<BaseSpell>(out BaseSpell component))
            {
                currentSpell = spell;
                currentData = currentSpell.GetComponent<BaseSpell>().SpellData;
                mouseState = MouseState.HoldingSpell;

                switch (currentData.Shape)
                {
                    case SpellShape.Circle:
                        if (circleMat != null)
                            feedbackRenderer.material = circleMat;
                        break;
                    case SpellShape.Box:
                        if (boxMat != null)
                            feedbackRenderer.material = boxMat;
                        break;
                }

                SetMouseVisibile(false);
            }
        }

        private void CastSpell(Vector3 rayPoint)
        {
            GameObject clone = Instantiate(currentSpell);
            clone.transform.position = rayPoint + (Vector3.up * spellOffset);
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

            int mask = LayerMask.GetMask("Default");
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, mask))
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
                feedbackInstance.SetActive(false);
                return;
            }

            feedbackInstance.SetActive(true);

            feedbackInstance.transform.localScale = currentData.Size;
            Vector3 feedbackPos = rayPoint + (Vector3.up * pointOffset);
            feedbackInstance.transform.position = feedbackPos;
            int val = validPosition ? 1 : 0;
            feedbackRenderer.material.SetInt("_ValidPos", val);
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