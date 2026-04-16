using UnityEngine;
using UnityEngine.UI;
using TMPro;
using IdleMerge.Core;
using IdleMerge.Localization;

namespace IdleMerge.UI
{
    /// <summary>
    /// Attach this to any active GameObject in the scene (e.g. UIManager).
    /// It creates its own overlay popup at runtime — no scene panel needed.
    /// </summary>
    public class OfflineProgressPopup : MonoBehaviour
    {
        private GameObject _popup;
        private TMP_Text _messageText;

        public void Show(OfflinePayload payload)
        {
            if (payload == null || payload.PointsEarned <= 0) return;

            if (_popup == null)
                CreatePopup();

            var loc = LocalizationManager.Instance;
            double totalSeconds = payload.HoursAway * 3600.0;
            int h = (int)(totalSeconds / 3600);
            int m = (int)(totalSeconds % 3600 / 60);
            int s = (int)(totalSeconds % 60);
            string timeStr = h > 0
                ? loc.GetFormat("time_hms", h, m, s)
                : loc.GetFormat("time_ms", m, s);

            _messageText.text = loc.GetFormat("offline_message", timeStr,
                NumberFormatter.Format(payload.PointsEarned));

            _popup.SetActive(true);
        }

        public void Hide()
        {
            if (_popup != null)
                _popup.SetActive(false);
        }

        private void CreatePopup()
        {
            // Create a dedicated overlay canvas
            var canvasGO = new GameObject("OfflinePopupCanvas");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();

            // Background overlay (semi-transparent)
            _popup = new GameObject("OfflinePopupPanel");
            _popup.transform.SetParent(canvasGO.transform, false);
            var popupRect = _popup.AddComponent<RectTransform>();
            popupRect.anchorMin = Vector2.zero;
            popupRect.anchorMax = Vector2.one;
            popupRect.sizeDelta = Vector2.zero;

            var overlay = _popup.AddComponent<Image>();
            overlay.color = new Color(0f, 0f, 0f, 0.6f);

            // Center box
            var box = new GameObject("Box");
            box.transform.SetParent(_popup.transform, false);
            var boxRect = box.AddComponent<RectTransform>();
            boxRect.anchorMin = new Vector2(0.5f, 0.5f);
            boxRect.anchorMax = new Vector2(0.5f, 0.5f);
            boxRect.sizeDelta = new Vector2(420, 220);
            var boxImg = box.AddComponent<Image>();
            boxImg.color = new Color(0.15f, 0.15f, 0.2f, 1f);

            // Message text
            var textGO = new GameObject("Message");
            textGO.transform.SetParent(box.transform, false);
            var textRect = textGO.AddComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0.1f, 0.35f);
            textRect.anchorMax = new Vector2(0.9f, 0.9f);
            textRect.sizeDelta = Vector2.zero;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            _messageText = textGO.AddComponent<TextMeshProUGUI>();
            _messageText.fontSize = 22;
            _messageText.alignment = TextAlignmentOptions.Center;
            _messageText.color = Color.white;

            // Close button
            var btnGO = new GameObject("CloseButton");
            btnGO.transform.SetParent(box.transform, false);
            var btnRect = btnGO.AddComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.25f, 0.05f);
            btnRect.anchorMax = new Vector2(0.75f, 0.3f);
            btnRect.sizeDelta = Vector2.zero;
            btnRect.offsetMin = Vector2.zero;
            btnRect.offsetMax = Vector2.zero;
            var btnImg = btnGO.AddComponent<Image>();
            btnImg.color = new Color(0.3f, 0.3f, 0.4f, 1f);
            var btn = btnGO.AddComponent<Button>();
            btn.onClick.AddListener(Hide);

            var btnTextGO = new GameObject("Text");
            btnTextGO.transform.SetParent(btnGO.transform, false);
            var btnTextRect = btnTextGO.AddComponent<RectTransform>();
            btnTextRect.anchorMin = Vector2.zero;
            btnTextRect.anchorMax = Vector2.one;
            btnTextRect.sizeDelta = Vector2.zero;
            var btnText = btnTextGO.AddComponent<TextMeshProUGUI>();
            btnText.text = LocalizationManager.Instance.Get("btn_ok");
            btnText.fontSize = 20;
            btnText.alignment = TextAlignmentOptions.Center;
            btnText.color = Color.white;

            _popup.SetActive(false);
        }
    }
}
