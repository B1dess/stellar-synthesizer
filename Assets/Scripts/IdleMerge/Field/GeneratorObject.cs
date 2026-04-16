using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using IdleMerge.Localization;
using IdleMerge.Systems;
using IdleMerge.UI;

namespace IdleMerge.Field
{
    [RequireComponent(typeof(RectTransform))]
    public class GeneratorObject : MonoBehaviour,
        IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text levelText;

        public ActiveGenerator Generator { get; private set; }

        private RectTransform _rectTransform;
        private RectTransform _fieldRect;
        private Vector2 _dragOffset;
        private Vector2 _positionBeforeDrag;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void Initialize(ActiveGenerator generator, RectTransform fieldRect)
        {
            Generator = generator;
            _fieldRect = fieldRect;
            generator.FieldObject = gameObject;
            Refresh();
        }

        public void Refresh()
        {
            if (Generator == null) return;

            if (iconImage != null && Generator.Config.icon != null)
                iconImage.sprite = Generator.Config.icon;

            if (levelText != null) levelText.text = LocalizationManager.Instance.GetFormat("level_prefix", Generator.MergeLevel);
        }

        public void SetAnchoredPosition(Vector2 pos)
        {
            _rectTransform.anchoredPosition = ClampToField(pos);
        }

        public Vector2 GetAnchoredPosition() => _rectTransform.anchoredPosition;
        

        public void OnBeginDrag(PointerEventData eventData)
        {
            _positionBeforeDrag = _rectTransform.anchoredPosition;
            _rectTransform.SetAsLastSibling();

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _fieldRect, eventData.position, eventData.pressEventCamera, out Vector2 local);
            _dragOffset = _rectTransform.anchoredPosition - local;
        }

        public void OnDrag(PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _fieldRect, eventData.position, eventData.pressEventCamera, out Vector2 local);
            _rectTransform.anchoredPosition = ClampToField(local + _dragOffset);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            var target = FindMergeTarget(eventData);
            if (target != null)
            {
                TryMerge(target);
            }
        }
        

        private GeneratorObject FindMergeTarget(PointerEventData eventData)
        {
            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);

            foreach (var r in results)
            {
                var other = r.gameObject.GetComponentInParent<GeneratorObject>();
                if (other != null && other != this)
                    return other;
            }

            return null;
        }

        private void TryMerge(GeneratorObject other)
        {
            var merged = GeneratorSystem.Instance.MergeGenerators(Generator, other.Generator);
            if (merged == null)
            {
                _rectTransform.anchoredPosition = _positionBeforeDrag;
                return;
            }

            Vector2 spawnPos = _rectTransform.anchoredPosition;
            FieldManager.Instance.RemoveObject(this);
            FieldManager.Instance.RemoveObject(other);

            var newObj = FieldManager.Instance.SpawnGenerator(merged, spawnPos);
            if (newObj != null) merged.FieldObject = newObj.gameObject;
        }
        

        private Vector2 ClampToField(Vector2 pos)
        {
            if (_fieldRect == null) return pos;
            Rect rect = _fieldRect.rect;
            Vector2 half = _rectTransform.sizeDelta * 0.5f;
            float x = Mathf.Clamp(pos.x, rect.xMin + half.x, rect.xMax - half.x);
            float y = Mathf.Clamp(pos.y, rect.yMin + half.y, rect.yMax - half.y);
            return new Vector2(x, y);
        }
    }
}