using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ExPresSXR.Multiplayer.Input
{
    public class CircleSlider : MonoBehaviour, IBeginDragHandler, IDragHandler, IPointerDownHandler
    {
        [SerializeField]
        [Range(0f, 255)]
        private float _sliderValue = 80;
        public float sliderValue
        {
            get { return _sliderValue; } // Getter
            set
            {
                _sliderValue = value;
                UpdateUI();
            }
        }

        public int maxValue = 255;

        [SerializeField]
        [Range(0f, 100f)]
        private float percentage = 50;

        [SerializeField]
        public float width = 0.1f;

        [SerializeField]
        private GameObject sliderfg;
        [SerializeField]
        private GameObject sliderbg;
        [SerializeField]
        private GameObject sliderSelector;
        [SerializeField]
        private TextMeshProUGUI text;

        [SerializeField]
        private Material materialFgRef;

        [SerializeField]
        private Material materialBgRef;

        public UnityEvent uiUpdated;
        public UnityEvent clicked;


        private float rectHeight;
        private Material materialFg;
        private Material materialBg;


        private void Start()
        {
            sliderSelector.GetComponent<Image>().material = new Material(sliderSelector.GetComponent<Image>().material);
            Unselect();
            RegisterComponents();
            UpdateUI();
        }

        /// <summary>
        /// Unselects the selector
        /// </summary>
        public void Unselect()
        {
            //Make matirial gray
            sliderSelector.GetComponent<Image>().material.color = Color.gray;
        }
        
        /// <summary>
        /// Selects the selector
        /// </summary>
        private void Select()
        {
            clicked.Invoke();
            //Make matirial green
            sliderSelector.GetComponent<Image>().material.color = Color.green;
        }

        public void IncreaseDecreaseValue(float direction)
        {
            if (direction > 0)
            {
                if (_sliderValue < maxValue) ++sliderValue;

            }
            else
            {
                if (_sliderValue > 0) --sliderValue;
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            Select();
            UpdateValue(eventData.position, eventData.enterEventCamera, false);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            Vector2 localClickPosition;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(sliderfg.GetComponent<RectTransform>(),
            eventData.position, eventData.enterEventCamera, out localClickPosition);
            if (!IsInCircle(localClickPosition))
            {
                eventData.pointerDrag = null;
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            UpdateValue(eventData.position, eventData.enterEventCamera, true);
        }

        private void UpdateValue(Vector2 screenClickPosition, Camera camera, Boolean ignoreBounce)
        {
            Vector2 vecStart = new Vector2(0, -rectHeight * 0.5f * (1 - width));
            Vector2 localClickPosition;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(sliderfg.GetComponent<RectTransform>(), screenClickPosition, camera, out localClickPosition);
            if (ignoreBounce || IsInCircle(localClickPosition))
            {
                float myAngle = Vector2.SignedAngle(vecStart, localClickPosition);
                float unSignMyAngle = Mathf.Abs(-(1 + Mathf.Sign(myAngle)) / 2 * 360 + myAngle);
                unSignMyAngle -= 180 - percentage * 1.8f;
                unSignMyAngle *= 100 / percentage;
                if (!ignoreBounce && (unSignMyAngle < 0 || unSignMyAngle > 360)) return;
                if (ignoreBounce) unSignMyAngle = Mathf.Clamp(unSignMyAngle, 0, 360);
                unSignMyAngle /= 3.6f;
                sliderValue = Mathf.Round(unSignMyAngle * maxValue / 100);
            }
        }

        private void UpdateUI()
        {
            float Progress = _sliderValue / maxValue * 100;
            text.SetText(_sliderValue.ToString());

            if (sliderSelector != null)
            {
                float rectHeight = sliderfg.GetComponent<RectTransform>().rect.height;
                Vector2 vec = new Vector2(0, -rectHeight * 0.5f * (1 - width));
                sliderSelector.transform.position = sliderfg.transform.TransformPoint(RotateVector(vec, -1.8f * (100 - percentage) - Progress * percentage * 0.036f));
                if (materialFg != null && materialBg != null)
                {
                    materialFg.SetFloat("_Progress", Progress);
                    materialFg.SetFloat("_Percentage", percentage);
                    materialFg.SetFloat("_Width", width);
                    materialBg.SetFloat("_Percentage", percentage);
                    materialBg.SetFloat("_Width", width);
                }
            }
            uiUpdated.Invoke();
        }

        //Returns if the point is in the cicle
        private Boolean IsInCircle(Vector2 vec)
        {
            return vec.magnitude > rectHeight * 0.5f * (1 - 2 * width);
        }

        private void RegisterComponents()
        {
            if (materialFgRef == null || materialBgRef == null)
                return;

            if (materialFg == null)
            {
                rectHeight = sliderfg.GetComponent<RectTransform>().rect.height;
                materialFg = new Material(materialFgRef);
                sliderfg.GetComponent<Image>().material = materialFg;
            }

            if (materialBg == null)
            {
                materialBg = new Material(materialBgRef);
                sliderbg.GetComponent<Image>().material = materialBg;
            }
        }

        private void OnValidate()
        {
            RegisterComponents();
            UpdateUI();
        }

        public static Vector2 RotateVector(Vector2 vector, float angleDegrees)
        {
            float angleRadians = angleDegrees * Mathf.Deg2Rad;
            float cosTheta = Mathf.Cos(angleRadians);
            float sinTheta = Mathf.Sin(angleRadians);

            return new Vector2(
                cosTheta * vector.x - sinTheta * vector.y,
                sinTheta * vector.x + cosTheta * vector.y
            );
        }
    }
}