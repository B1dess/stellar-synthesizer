using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using IdleMerge.Core;
using IdleMerge.Systems;

namespace IdleMerge.UI
{
    /// <summary>
    /// In-game debug console. Toggle with BackQuote (`) key.
    /// Self-contained: creates its own Canvas at runtime.
    /// </summary>
    public class DebugConsole : MonoBehaviour
    {
        private const int MaxLines = 80;
        private const KeyCode ToggleKey = KeyCode.BackQuote;

        private GameObject _panel;
        private GameObject _canvasGO;
        private TMP_Text _logText;
        private TMP_InputField _inputField;
        private readonly List<string> _lines = new();
        private readonly List<string> _commandHistory = new();
        private int _historyIndex = -1;

        // FPS
        private bool _showFps;
        private GameObject _fpsGO;
        private TMP_Text _fpsText;
        private float _fpsTimer;
        private int _fpsFrameCount;

        private bool IsOpen => _panel != null && _panel.activeSelf;

        private void Awake()
        {
            CreateUI();
            _panel.SetActive(false);
            _lines.Add("<color=#aaffaa>Debug Console. Type 'help' for commands.</color>");
        }

        private void OnEnable()
        {
            Application.logMessageReceived += OnLogMessage;
        }

        private void OnDisable()
        {
            Application.logMessageReceived -= OnLogMessage;
        }

        private void Update()
        {
            if (Input.GetKeyDown(ToggleKey))
                Toggle();

            if (IsOpen)
                HandleInput();

            if (_showFps)
                UpdateFps();
        }

        // ── Toggle ────────────────────────────────────────────────────────────

        private void Toggle()
        {
            _panel.SetActive(!_panel.activeSelf);
            if (IsOpen)
            {
                RefreshLog();
                _inputField.ActivateInputField();
                _inputField.Select();
            }
        }

        // ── Input handling ────────────────────────────────────────────────────

        private void HandleInput()
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                string cmd = _inputField.text.Trim();
                if (!string.IsNullOrEmpty(cmd))
                {
                    _commandHistory.Add(cmd);
                    _historyIndex = _commandHistory.Count;
                    ExecuteCommand(cmd);
                }
                _inputField.text = "";
                _inputField.ActivateInputField();
            }

            if (Input.GetKeyDown(KeyCode.UpArrow) && _commandHistory.Count > 0)
            {
                _historyIndex = Mathf.Max(0, _historyIndex - 1);
                _inputField.text = _commandHistory[_historyIndex];
                _inputField.caretPosition = _inputField.text.Length;
            }
            if (Input.GetKeyDown(KeyCode.DownArrow) && _commandHistory.Count > 0)
            {
                _historyIndex = Mathf.Min(_commandHistory.Count, _historyIndex + 1);
                _inputField.text = _historyIndex < _commandHistory.Count
                    ? _commandHistory[_historyIndex]
                    : "";
                _inputField.caretPosition = _inputField.text.Length;
            }
        }

        // ── Commands ──────────────────────────────────────────────────────────

        private void ExecuteCommand(string raw)
        {
            Log($"<color=#88ccff>> {raw}</color>");

            string[] parts = raw.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return;

            string cmd = parts[0].ToLower();

            switch (cmd)
            {
                case "help":
                    Log("<color=#aaffaa>Commands:</color>");
                    Log("  help              - show this list");
                    Log("  addpoints <n>     - add points");
                    Log("  setpoints <n>     - set points");
                    Log("  prestige          - force prestige");
                    Log("  unlock all        - unlock all generators");
                    Log("  save              - force save");
                    Log("  reset             - reset all progress");
                    Log("  clear             - clear console");
                    Log("  fps               - toggle FPS counter");
                    break;

                case "addpoints":
                    if (parts.Length >= 2 && double.TryParse(parts[1], out double addAmt))
                    {
                        PointsManager.Instance?.AddPoints(addAmt);
                        Log($"Added {addAmt} points.");
                    }
                    else Log("<color=red>Usage: addpoints <amount></color>");
                    break;

                case "setpoints":
                    if (parts.Length >= 2 && double.TryParse(parts[1], out double setAmt))
                    {
                        PointsManager.Instance?.SetPoints(setAmt);
                        Log($"Set points to {setAmt}.");
                    }
                    else Log("<color=red>Usage: setpoints <amount></color>");
                    break;

                case "prestige":
                    if (PrestigeSystem.Instance != null)
                    {
                        PrestigeSystem.Instance.ForcePrestige();
                        Log("Prestige forced.");
                    }
                    else Log("<color=red>PrestigeSystem not found.</color>");
                    break;

                case "unlock":
                    if (parts.Length >= 2 && parts[1].ToLower() == "all")
                    {
                        if (GeneratorSystem.Instance != null)
                        {
                            foreach (var cfg in GeneratorSystem.Instance.Configs)
                                GeneratorSystem.Instance.CanUnlock(cfg, double.MaxValue);
                            Log("All generators unlocked.");
                        }
                    }
                    else Log("<color=red>Usage: unlock all</color>");
                    break;

                case "save":
                    GameManager.Instance?.Save();
                    Log("Game saved.");
                    break;

                case "reset":
                    GameManager.Instance?.ResetAllProgress();
                    Log("All progress reset.");
                    break;

                case "clear":
                    _lines.Clear();
                    RefreshLog();
                    break;

                case "fps":
                    _showFps = !_showFps;
                    if (_fpsGO != null) _fpsGO.SetActive(_showFps);
                    Log($"FPS counter {(_showFps ? "ON" : "OFF")}.");
                    break;

                default:
                    Log($"<color=red>Unknown command: {cmd}. Type 'help' for list.</color>");
                    break;
            }
        }

        // ── Logging ───────────────────────────────────────────────────────────

        private void OnLogMessage(string message, string stackTrace, LogType type)
        {
            string color = type switch
            {
                LogType.Error or LogType.Exception => "#ff6666",
                LogType.Warning => "#ffcc44",
                _ => "#cccccc"
            };
            Log($"<color={color}>{message}</color>");
        }

        private void Log(string text)
        {
            _lines.Add(text);
            while (_lines.Count > MaxLines)
                _lines.RemoveAt(0);

            if (IsOpen)
                RefreshLog();
        }

        private void RefreshLog()
        {
            if (_logText == null) return;
            _logText.text = string.Join("\n", _lines);
        }

        // ── FPS ───────────────────────────────────────────────────────────────

        private void UpdateFps()
        {
            _fpsFrameCount++;
            _fpsTimer += Time.unscaledDeltaTime;
            if (_fpsTimer >= 0.5f)
            {
                float fps = _fpsFrameCount / _fpsTimer;
                if (_fpsText != null) _fpsText.text = $"FPS: {fps:F0}";
                _fpsTimer = 0f;
                _fpsFrameCount = 0;
            }
        }

        // ── UI Creation ───────────────────────────────────────────────────────

        private void CreateUI()
        {
            // Canvas (always active — only panel toggles)
            _canvasGO = new GameObject("DebugConsoleCanvas");
            _canvasGO.transform.SetParent(transform);
            var canvas = _canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            var scaler = _canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            _canvasGO.AddComponent<GraphicRaycaster>();

            // Panel (this toggles on/off)
            _panel = MakeRect("Panel", _canvasGO.transform,
                Vector2.zero, new Vector2(0.5f, 1f), Vector2.zero, Vector2.zero);
            var panelImg = _panel.AddComponent<Image>();
            panelImg.color = new Color(0.05f, 0.05f, 0.1f, 0.92f);
            _panel.AddComponent<VerticalLayoutGroup>();
            var panelLayout = _panel.GetComponent<VerticalLayoutGroup>();
            panelLayout.padding = new RectOffset(6, 6, 6, 6);
            panelLayout.spacing = 4;
            panelLayout.childForceExpandWidth = true;
            panelLayout.childForceExpandHeight = false;
            panelLayout.childControlWidth = true;
            panelLayout.childControlHeight = true;

            // Log area
            var logArea = MakeRect("LogArea", _panel.transform,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var logAreaLE = logArea.AddComponent<LayoutElement>();
            logAreaLE.flexibleHeight = 1;

            // Log text — anchored to fill logArea, aligned to bottom
            var logTextGO = MakeRect("LogText", logArea.transform,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            logTextGO.AddComponent<CanvasRenderer>();
            _logText = logTextGO.AddComponent<TextMeshProUGUI>();
            _logText.fontSize = 13;
            _logText.color = Color.white;
            _logText.alignment = TextAlignmentOptions.BottomLeft;
            _logText.enableWordWrapping = true;
            _logText.richText = true;
            _logText.overflowMode = TextOverflowModes.Truncate;

            // Input row
            var inputRow = MakeRect("InputRow", _panel.transform,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var inputRowLE = inputRow.AddComponent<LayoutElement>();
            inputRowLE.minHeight = 32;
            inputRowLE.preferredHeight = 32;
            inputRowLE.flexibleHeight = 0;
            var inputBGImg = inputRow.AddComponent<Image>();
            inputBGImg.color = new Color(0.15f, 0.15f, 0.2f, 1f);

            // Text area (required by TMP_InputField)
            var textArea = MakeRect("TextArea", inputRow.transform,
                Vector2.zero, Vector2.one, new Vector2(8, 2), new Vector2(-8, -2));
            textArea.AddComponent<RectMask2D>();

            // Input text
            var inputTextGO = MakeRect("Text", textArea.transform,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            inputTextGO.AddComponent<CanvasRenderer>();
            var inputText = inputTextGO.AddComponent<TextMeshProUGUI>();
            inputText.fontSize = 14;
            inputText.color = Color.white;
            inputText.alignment = TextAlignmentOptions.MidlineLeft;

            // Placeholder
            var placeholderGO = MakeRect("Placeholder", textArea.transform,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            placeholderGO.AddComponent<CanvasRenderer>();
            var placeholder = placeholderGO.AddComponent<TextMeshProUGUI>();
            placeholder.fontSize = 14;
            placeholder.color = new Color(1, 1, 1, 0.3f);
            placeholder.alignment = TextAlignmentOptions.MidlineLeft;
            placeholder.text = "Enter command...";
            placeholder.fontStyle = FontStyles.Italic;

            // TMP_InputField
            _inputField = inputRow.AddComponent<TMP_InputField>();
            _inputField.textViewport = textArea.GetComponent<RectTransform>();
            _inputField.textComponent = inputText;
            _inputField.placeholder = placeholder;
            _inputField.fontAsset = inputText.font;
            _inputField.pointSize = 14;
            _inputField.lineType = TMP_InputField.LineType.SingleLine;

            // FPS counter (on canvas, independent of panel)
            _fpsGO = MakeRect("FPS", _canvasGO.transform,
                Vector2.one, Vector2.one, Vector2.zero, Vector2.zero);
            var fpsRect = _fpsGO.GetComponent<RectTransform>();
            fpsRect.pivot = new Vector2(1, 1);
            fpsRect.sizeDelta = new Vector2(120, 30);
            fpsRect.anchoredPosition = new Vector2(-10, -10);
            _fpsGO.AddComponent<CanvasRenderer>();
            _fpsText = _fpsGO.AddComponent<TextMeshProUGUI>();
            _fpsText.fontSize = 18;
            _fpsText.color = Color.green;
            _fpsText.alignment = TextAlignmentOptions.TopRight;
            _fpsText.text = "FPS: --";
            _fpsGO.SetActive(false);
        }

        private static GameObject MakeRect(string name, Transform parent,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            return go;
        }
    }
}
