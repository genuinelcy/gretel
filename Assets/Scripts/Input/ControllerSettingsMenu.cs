using UnityEngine;

namespace RogueAction2D.Inputs
{
    public sealed class ControllerSettingsMenu : MonoBehaviour
    {
        private static ControllerSettingsMenu _instance;

        private InputBindingManager _bindingManager;
        private Texture2D _whiteTexture;
        private GUIStyle _titleStyle;
        private GUIStyle _subtitleStyle;
        private GUIStyle _rowStyle;
        private GUIStyle _selectedRowStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _tinyStyle;
        private int _selectedRow;
        private float _nextVerticalRepeatAt;
        private float _nextHorizontalRepeatAt;
        private ControllerAction? _capturingAction;
        private int _captureStartedFrame = -1;

        public static void EnsureExists()
        {
            if (_instance != null)
            {
                return;
            }

            GameObject root = new("ControllerSettingsMenu");
            root.AddComponent<ControllerSettingsMenu>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
            hideFlags = HideFlags.DontSave;
        }

        private void Update()
        {
            if (_bindingManager == null)
            {
                _bindingManager = InputBindingManager.Instance;
            }

            if (_bindingManager == null || !_bindingManager.IsMenuOpen)
            {
                _capturingAction = null;
                return;
            }

            if (_capturingAction.HasValue)
            {
                HandleCaptureInput();
                return;
            }

            HandleMenuNavigation();
        }

        private void OnGUI()
        {
            if (_bindingManager == null)
            {
                _bindingManager = InputBindingManager.Instance;
            }

            if (_bindingManager == null || !_bindingManager.IsMenuOpen)
            {
                return;
            }

            EnsureStyles();

            GUI.depth = -500;
            GUI.color = new Color(0f, 0f, 0f, 0.68f);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), _whiteTexture);
            GUI.color = Color.white;

            Rect panel = new(Screen.width * 0.5f - 250f, Screen.height * 0.5f - 208f, 500f, 416f);
            DrawPanel(panel, new Color(0.06f, 0.07f, 0.1f, 0.96f), new Color(0.55f, 0.16f, 0.18f, 0.96f));

            GUILayout.BeginArea(new Rect(panel.x + 20f, panel.y + 18f, panel.width - 40f, panel.height - 36f));
            GUILayout.Label("Controller Settings", _titleStyle);
            GUILayout.Label("ESC or Start to close", _subtitleStyle);
            GUILayout.Space(14f);

            DrawBindingRow(0, ControllerAction.Jump, "Jump");
            DrawBindingRow(1, ControllerAction.Parry, "Parry / Guard");
            DrawBindingRow(2, ControllerAction.Dash, "Dash");
            DrawBindingRow(3, ControllerAction.Attack, "Attack");
            DrawBindingRow(4, ControllerAction.Arrow, "Arrow");
            DrawBindingRow(5, ControllerAction.ChargedAttack, "Charged Thrust");
            DrawDeadzoneRow(6);
            DrawActionRow(7, "Reset Defaults");
            DrawActionRow(8, "Resume");

            GUILayout.Space(14f);
            if (_capturingAction.HasValue)
            {
                GUILayout.Label($"Press a controller button for {GetActionName(_capturingAction.Value)}...", _bodyStyle);
            }
            else
            {
                GUILayout.Label("Use D-pad / Left Stick to move, A to select, Left/Right to adjust deadzone.", _bodyStyle);
            }

            GUILayout.Space(8f);
            GUILayout.Label("Keyboard remains active: Space jump, F parry, Left Shift dash, J attack, K arrow, L charged thrust.", _tinyStyle);
            GUILayout.EndArea();
        }

        private void HandleCaptureInput()
        {
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.JoystickButton6))
            {
                _capturingAction = null;
                return;
            }

            if (Time.frameCount <= _captureStartedFrame)
            {
                return;
            }

            if (_bindingManager != null && _bindingManager.TryReadAnyJoystickButtonDown(out KeyCode keyCode))
            {
                _bindingManager.SetBinding(_capturingAction.Value, keyCode);
                _capturingAction = null;
            }
        }

        private void HandleMenuNavigation()
        {
            float vertical = _bindingManager.ReadMenuVerticalAxisRaw();
            float horizontal = _bindingManager.ReadMenuHorizontalAxisRaw();

            if ((Input.GetKeyDown(KeyCode.UpArrow) || vertical > 0.55f) && Time.unscaledTime >= _nextVerticalRepeatAt)
            {
                _selectedRow = Mathf.Max(0, _selectedRow - 1);
                _nextVerticalRepeatAt = Time.unscaledTime + 0.18f;
            }
            else if ((Input.GetKeyDown(KeyCode.DownArrow) || vertical < -0.55f) && Time.unscaledTime >= _nextVerticalRepeatAt)
            {
                _selectedRow = Mathf.Min(8, _selectedRow + 1);
                _nextVerticalRepeatAt = Time.unscaledTime + 0.18f;
            }

            if (_selectedRow == 6 && Time.unscaledTime >= _nextHorizontalRepeatAt)
            {
                if (Input.GetKeyDown(KeyCode.LeftArrow) || horizontal < -0.55f)
                {
                    _bindingManager.SetMoveDeadzone(_bindingManager.MoveDeadzone - 0.02f);
                    _nextHorizontalRepeatAt = Time.unscaledTime + 0.1f;
                }
                else if (Input.GetKeyDown(KeyCode.RightArrow) || horizontal > 0.55f)
                {
                    _bindingManager.SetMoveDeadzone(_bindingManager.MoveDeadzone + 0.02f);
                    _nextHorizontalRepeatAt = Time.unscaledTime + 0.1f;
                }
            }

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.JoystickButton0))
            {
                ActivateSelectedRow();
            }
        }

        private void ActivateSelectedRow()
        {
            switch (_selectedRow)
            {
                case 0:
                    BeginCapture(ControllerAction.Jump);
                    break;
                case 1:
                    BeginCapture(ControllerAction.Parry);
                    break;
                case 2:
                    BeginCapture(ControllerAction.Dash);
                    break;
                case 3:
                    BeginCapture(ControllerAction.Attack);
                    break;
                case 4:
                    BeginCapture(ControllerAction.Arrow);
                    break;
                case 5:
                    BeginCapture(ControllerAction.ChargedAttack);
                    break;
                case 7:
                    _bindingManager.ResetToDefaults();
                    break;
                case 8:
                    _bindingManager.SetMenuOpen(false);
                    break;
            }
        }

        private void BeginCapture(ControllerAction action)
        {
            _capturingAction = action;
            _captureStartedFrame = Time.frameCount;
        }

        private void DrawBindingRow(int rowIndex, ControllerAction action, string label)
        {
            string text = $"{label,-10} {_bindingManager.GetActionLabel(action)}";
            Rect rect = GUILayoutUtility.GetRect(0f, 34f, GUILayout.ExpandWidth(true));
            if (GUI.Button(rect, text, rowIndex == _selectedRow ? _selectedRowStyle : _rowStyle))
            {
                _selectedRow = rowIndex;
                BeginCapture(action);
            }
        }

        private void DrawDeadzoneRow(int rowIndex)
        {
            string text = $"Move Deadzone   {_bindingManager.MoveDeadzone:0.00}";
            Rect rect = GUILayoutUtility.GetRect(0f, 34f, GUILayout.ExpandWidth(true));
            if (GUI.Button(rect, text, rowIndex == _selectedRow ? _selectedRowStyle : _rowStyle))
            {
                _selectedRow = rowIndex;
            }
        }

        private void DrawActionRow(int rowIndex, string label)
        {
            Rect rect = GUILayoutUtility.GetRect(0f, 34f, GUILayout.ExpandWidth(true));
            if (GUI.Button(rect, label, rowIndex == _selectedRow ? _selectedRowStyle : _rowStyle))
            {
                _selectedRow = rowIndex;
                ActivateSelectedRow();
            }
        }

        private static string GetActionName(ControllerAction action)
        {
            return action switch
            {
                ControllerAction.Jump => "Jump",
                ControllerAction.Parry => "Parry / Guard",
                ControllerAction.Dash => "Dash",
                ControllerAction.Attack => "Attack",
                ControllerAction.Arrow => "Arrow",
                ControllerAction.ChargedAttack => "Charged Thrust",
                _ => action.ToString()
            };
        }

        private void EnsureStyles()
        {
            if (_titleStyle != null)
            {
                return;
            }

            _whiteTexture = Texture2D.whiteTexture;

            _titleStyle = new GUIStyle(GUI.skin.label);
            _titleStyle.fontSize = 24;
            _titleStyle.fontStyle = FontStyle.Bold;
            _titleStyle.normal.textColor = new Color(0.96f, 0.93f, 0.9f, 1f);

            _subtitleStyle = new GUIStyle(GUI.skin.label);
            _subtitleStyle.fontSize = 12;
            _subtitleStyle.fontStyle = FontStyle.Bold;
            _subtitleStyle.normal.textColor = new Color(0.72f, 0.78f, 0.86f, 0.95f);

            _bodyStyle = new GUIStyle(GUI.skin.label);
            _bodyStyle.fontSize = 13;
            _bodyStyle.wordWrap = true;
            _bodyStyle.normal.textColor = new Color(0.86f, 0.9f, 0.94f, 1f);

            _tinyStyle = new GUIStyle(GUI.skin.label);
            _tinyStyle.fontSize = 11;
            _tinyStyle.wordWrap = true;
            _tinyStyle.normal.textColor = new Color(0.65f, 0.72f, 0.8f, 1f);

            _rowStyle = new GUIStyle(GUI.skin.button);
            _rowStyle.alignment = TextAnchor.MiddleLeft;
            _rowStyle.fontSize = 14;
            _rowStyle.fontStyle = FontStyle.Bold;
            _rowStyle.padding = new RectOffset(14, 14, 8, 8);
            _rowStyle.normal.textColor = new Color(0.9f, 0.92f, 0.95f, 1f);

            _selectedRowStyle = new GUIStyle(_rowStyle);
            _selectedRowStyle.normal.textColor = new Color(0.08f, 0.08f, 0.08f, 1f);
            _selectedRowStyle.normal.background = _whiteTexture;
            _selectedRowStyle.hover.background = _whiteTexture;
            _selectedRowStyle.active.background = _whiteTexture;
        }

        private void DrawPanel(Rect rect, Color fill, Color border)
        {
            GUI.color = fill;
            GUI.DrawTexture(rect, _whiteTexture);

            GUI.color = border;
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, 3f), _whiteTexture);
            GUI.DrawTexture(new Rect(rect.x, rect.yMax - 3f, rect.width, 3f), _whiteTexture);
            GUI.DrawTexture(new Rect(rect.x, rect.y, 3f, rect.height), _whiteTexture);
            GUI.DrawTexture(new Rect(rect.xMax - 3f, rect.y, 3f, rect.height), _whiteTexture);
            GUI.color = Color.white;
        }
    }
}
