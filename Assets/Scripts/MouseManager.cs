using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.VFX;

namespace workshopTD
{
    public enum MouseState
    {
        Idle,
        HoldingSpell,
        Dispelling
    }

    public class MouseManager : MonoBehaviour
    {
        #region serialized
        [Header("SerializedFields")]
        [SerializeField, FormerlySerializedAs("circlePrefab")] private GameObject feedbackPrefab;
        #endregion

        #region logic
        private GameObject target;
        private GameObject currentSpell;
        private SpellData currentData;

        private MouseState mouseState;
        [SerializeField] private InputActionReference confirmAction;
        [SerializeField] private InputActionReference cancelAction;
        private const float spellOffset = 0.5f;

        private bool validPosition;
        #endregion

        #region feedback
        [Header("Feedback")]
        [SerializeField] private Material circleMat;
        [SerializeField] private Material boxMat;
        [SerializeField, ColorUsage(hdr: true, showAlpha: true)] private Color invalidPosColor;
        private GameObject feedbackInstance;
        private Renderer feedbackRenderer;

        private const float pointOffset = 0.5f;
        private const float dispelScale = 5f;
        #endregion

        #region VFX
        [Header("Reveal")]
        [SerializeField] private GameObject revealPrefab;
        [SerializeField] private float revealDelay = 1f;
        [SerializeField] private int revealCost = 20;
        private GameObject revealGO;
        private VisualEffect revealVFX;
        private WaitForSeconds revealWFS;
        #endregion

        #region Gizmos
        Ray gizmoRay;
        private Vector3 rayPoint;
        private bool rayHasHit;
        private const float rayLength = 20f;
        #endregion

        private void Start()
        {
            if (confirmAction == null)
            {
                throw new NullReferenceException("Click action cannot be null");
            }

            if (cancelAction == null)
            {
                throw new NullReferenceException("Cancel action cannot be null");
            }

            if (feedbackPrefab != null)
            {
                feedbackInstance = Instantiate(feedbackPrefab);
                feedbackInstance.SetActive(false);
                feedbackRenderer = feedbackInstance.GetComponent<Renderer>();
            }
            if (revealPrefab != null)
            {
                revealGO = Instantiate(revealPrefab);
                revealVFX = revealGO.GetComponent<VisualEffect>();
                revealWFS = new WaitForSeconds(revealDelay);
            }
        }

        private void Update()
        {
            if (cancelAction.action.WasPerformedThisFrame())
            {
                ResetMouse();
                return;
            }
            bool clicked = confirmAction.action.WasPressedThisFrame();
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
                        CheckSpellPos();
                        UpdateFeedback();
                        if (clicked && validPosition)
                        {
                            CastSpell(rayPoint);
                            ClearSpell();
                        }
                    }
                    break;

                case MouseState.Dispelling:
                    if (IsHoveringUI())
                        return;

                    CheckDispelPos();
                    UpdateFeedback();
                    if (clicked && validPosition)
                    {
                        DispelFog();
                        ResetMouse();
                    }
                    break;
            }
        }

        private void ResetMouse()
        {
            mouseState = MouseState.Idle;
            SetMouseVisibile(true);
            UpdateFeedback();
        }

        #region Spells
        public void SetHoldSpell(GameObject spell)
        {
            if (spell == null)
            {
                return;
            }

            if (spell.TryGetComponent<BaseSpell>(out BaseSpell component))
            {
                if (TryAffordSpell(component))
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
        }

        private bool TryAffordSpell(BaseSpell spell)
        {
            bool canAfford = false;
            SpellCost spellCost = spell.SpellData.Cost;
            BaseFountainScript fountain = BaseFountainScript.Instance;
            if (fountain.manaStock >= spellCost.ManaCost && CurrencyManagerScript.Instance.TryTakeRune(spellCost.RuneType, spellCost.RuneCost))
            {
                canAfford = true;
                fountain.manaStock -= spellCost.ManaCost;
                fountain.UpdateManaBar();

            }

            return canAfford;
        }

        private void CastSpell(Vector3 rayPoint)
        {
            GameObject clone = Instantiate(currentSpell);
            clone.transform.position = rayPoint + (Vector3.up * spellOffset);
        }
        public void ClearSpell()
        {
            currentSpell = null;
            currentData = null;
            ResetMouse();
        }
        #endregion

        #region Dispel
        public void StartDispelling()
        {
            BaseFountainScript fountain = BaseFountainScript.Instance;
            if (fountain.manaStock >= revealCost)
            {
                fountain.manaStock -= revealCost;
                fountain.UpdateManaBar();
                feedbackInstance.transform.localScale = Vector3.one * dispelScale;
                feedbackRenderer.material = circleMat;
                mouseState = MouseState.Dispelling;
            }
        }
        private void DispelFog()
        {
            mouseState = MouseState.Idle;
            if (target.TryGetComponent<FogZone>(out FogZone comp))
            {
                Transform zone = comp.GetFogAreaTransform();
                if (zone != null)
                {
                    revealGO.transform.position = zone.position;
                    DisplayRevealVFX();
                }
                StartCoroutine(DispelCR(comp));
            }
            ResetMouse();
        }

        private void DisplayRevealVFX()
        {
            if (!revealVFX.enabled)
            {
                revealVFX.enabled = true;
            }
            else
            {
                revealVFX.Play();
            }
        }

        private IEnumerator DispelCR(FogZone component)
        {
            yield return revealWFS;
            component.LiftFogArea();

        }
        #endregion

        #region helpers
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
            int count = 0;
            foreach (RaycastResult item in hits)
            {
                if (item.gameObject.layer == LayerMask.NameToLayer("UI"))
                {
                    count++;
                }
            }

            if (count > 0)
            {
                return true;
            }

            return false;
        }

        private Ray MakePointerRay()
        {
            Ray ray = Camera.main.ScreenPointToRay(Pointer.current.position.ReadValue());
            gizmoRay = ray;
            return ray;
        }
        #endregion

        #region checkLogic
        private bool TryGetRaycastHit(Ray ray, int mask, out RaycastHit hitInfo)
        {
            hitInfo = new RaycastHit();
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, mask))
            {
                rayHasHit = true;
                rayPoint = hit.point;
                hitInfo = hit;
                return true;
            }
            else
            {
                rayHasHit = false;
                return false;
            }
        }

        private void CheckSpellPos()
        {
            Ray ray = MakePointerRay();
            int mask = LayerMask.GetMask("Default", "Ground", "Path"); ;
            if (TryGetRaycastHit(ray, mask, out RaycastHit hit))
            {
                bool hitPointsUp = Vector3.Dot(hit.normal, Vector3.up) > 0.8f;
                validPosition = hitPointsUp;
            }

        }

        private void CheckDispelPos()
        {
            Ray ray = MakePointerRay();
            int mask = LayerMask.GetMask("Default", "Ignore Raycast", "Ground", "Path");
            TryGetRaycastHit(ray, mask, out RaycastHit _);

            if (FogManager.IntersectRay(ray, out FogZone zone))
            {
                target = zone.transform.gameObject;
                validPosition = true;
            }
            else
            {
                target = null;
                validPosition = false;
            }
        }
        #endregion

        #region feedback
        private void UpdateFeedback()
        {
            switch (mouseState)
            {
                case MouseState.Idle:
                    feedbackInstance.SetActive(false);
                    feedbackRenderer.material.SetColor("_Color", Color.white);
                    break;

                case MouseState.HoldingSpell:
                    bool rayMissedOrNoSpell = !(rayHasHit && currentSpell != null);
                    if (rayMissedOrNoSpell)
                    {
                        feedbackInstance.SetActive(false);
                        return;
                    }

                    feedbackInstance.SetActive(true);
                    feedbackInstance.transform.localScale = currentData.Size;
                    Color feedbackColor;
                    if (validPosition)
                    {
                        feedbackColor = currentData.Color;
                    }
                    else
                    {
                        feedbackColor = invalidPosColor;
                    }
                    feedbackRenderer.material.SetColor("_Color", feedbackColor);
                    break;

                case MouseState.Dispelling:
                    feedbackInstance.SetActive(rayHasHit);
                    break;
            }

            Vector3 feedbackPos = rayPoint + (Vector3.up * pointOffset);
            feedbackInstance.transform.position = feedbackPos;
        }

        private void OnDrawGizmos()
        {
            if (mouseState == MouseState.Idle)
                return;

            Vector3 rayOrigin = gizmoRay.origin, rayDirection = gizmoRay.direction * rayLength;
            Gizmos.DrawRay(rayOrigin, rayDirection);
            if (rayHasHit)
            {
                Gizmos.DrawWireSphere(rayPoint, 1f);
            }
        }
    }
    #endregion
}
