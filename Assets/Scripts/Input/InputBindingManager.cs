using System;
using System.IO;
using UnityEngine;

namespace RogueAction2D.Inputs
{
    public sealed class InputBindingManager : MonoBehaviour
    {
        [Serializable]
        public sealed class BindingData
        {
            public int jumpButton = 0;
            public int parryButton = 1;
            public int dashButton = 4;
            public int attackButton = 2;
            public int arrowButton = 3;
            public int chargedAttackButton = 5;
            public float moveDeadzone = 0.18f;

            public void ResetToDefaults()
            {
                jumpButton = 0;
                parryButton = 1;
                dashButton = 4;
                attackButton = 2;
                arrowButton = 3;
                chargedAttackButton = 5;
                moveDeadzone = 0.18f;
            }
        }

        private static InputBindingManager _instance;

        [SerializeField] private string bindingsFileName = "controller_bindings.json";
        [SerializeField] private BindingData bindingData = new();

        public static InputBindingManager Instance => _instance;
        public static bool HasInstance => _instance != null;
        public bool IsMenuOpen { get; private set; }
        public float MoveDeadzone => Mathf.Clamp(bindingData != null ? bindingData.moveDeadzone : 0.18f, 0.05f, 0.75f);
        public string SavePath => Path.Combine(Application.persistentDataPath, bindingsFileName);

        public event Action<bool> MenuVisibilityChanged;
        public event Action BindingsChanged;

        public static void EnsureExists()
        {
            if (_instance != null)
            {
                return;
            }

            GameObject root = new("InputBindingManager");
            root.AddComponent<InputBindingManager>();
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
            bindingData ??= new BindingData();
            LoadIfPresent();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.JoystickButton7))
            {
                SetMenuOpen(!IsMenuOpen);
            }
        }

        private void OnApplicationQuit()
        {
            if (IsMenuOpen)
            {
                Time.timeScale = 1f;
                Time.fixedDeltaTime = 0.02f;
            }
        }

        public void SetMenuOpen(bool value)
        {
            if (IsMenuOpen == value)
            {
                return;
            }

            IsMenuOpen = value;
            Time.timeScale = value ? 0f : 1f;
            Time.fixedDeltaTime = value ? 0f : 0.02f;
            MenuVisibilityChanged?.Invoke(IsMenuOpen);
        }

        public float ReadHorizontalAxis()
        {
            if (IsMenuOpen)
            {
                return 0f;
            }

            float move = Input.GetAxisRaw("Horizontal");
            if (Mathf.Abs(move) < MoveDeadzone)
            {
                move = 0f;
            }

            return Mathf.Clamp(move, -1f, 1f);
        }

        public float ReadMenuVerticalAxisRaw()
        {
            return Mathf.Clamp(Input.GetAxisRaw("Vertical"), -1f, 1f);
        }

        public float ReadMenuHorizontalAxisRaw()
        {
            return Mathf.Clamp(Input.GetAxisRaw("Horizontal"), -1f, 1f);
        }

        public bool WasActionPressedThisFrame(ControllerAction action, KeyCode keyboardFallback)
        {
            if (IsMenuOpen)
            {
                return false;
            }

            return Input.GetKeyDown(keyboardFallback) || Input.GetKeyDown(GetBindingForAction(action));
        }

        public bool IsActionHeld(ControllerAction action, KeyCode keyboardFallback)
        {
            if (IsMenuOpen)
            {
                return false;
            }

            return Input.GetKey(keyboardFallback) || Input.GetKey(GetBindingForAction(action));
        }

        public KeyCode GetBindingForAction(ControllerAction action)
        {
            int buttonIndex = action switch
            {
                ControllerAction.Jump => bindingData.jumpButton,
                ControllerAction.Parry => bindingData.parryButton,
                ControllerAction.Dash => bindingData.dashButton,
                ControllerAction.Attack => bindingData.attackButton,
                ControllerAction.Arrow => bindingData.arrowButton,
                ControllerAction.ChargedAttack => bindingData.chargedAttackButton,
                _ => 0
            };

            buttonIndex = Mathf.Clamp(buttonIndex, 0, 19);
            return (KeyCode)((int)KeyCode.JoystickButton0 + buttonIndex);
        }

        public void SetBinding(ControllerAction action, KeyCode keyCode)
        {
            if (keyCode < KeyCode.JoystickButton0 || keyCode > KeyCode.JoystickButton19)
            {
                return;
            }

            int buttonIndex = (int)keyCode - (int)KeyCode.JoystickButton0;

            switch (action)
            {
                case ControllerAction.Jump:
                    bindingData.jumpButton = buttonIndex;
                    break;
                case ControllerAction.Parry:
                    bindingData.parryButton = buttonIndex;
                    break;
                case ControllerAction.Dash:
                    bindingData.dashButton = buttonIndex;
                    break;
                case ControllerAction.Attack:
                    bindingData.attackButton = buttonIndex;
                    break;
                case ControllerAction.Arrow:
                    bindingData.arrowButton = buttonIndex;
                    break;
                case ControllerAction.ChargedAttack:
                    bindingData.chargedAttackButton = buttonIndex;
                    break;
            }

            SaveNow();
            BindingsChanged?.Invoke();
        }

        public void SetMoveDeadzone(float value)
        {
            float clamped = Mathf.Clamp(value, 0.05f, 0.75f);
            if (Mathf.Approximately(bindingData.moveDeadzone, clamped))
            {
                return;
            }

            bindingData.moveDeadzone = clamped;
            SaveNow();
            BindingsChanged?.Invoke();
        }

        public void ResetToDefaults()
        {
            bindingData.ResetToDefaults();
            SaveNow();
            BindingsChanged?.Invoke();
        }

        public string GetActionLabel(ControllerAction action)
        {
            return GetButtonLabel(GetBindingForAction(action));
        }

        public static string GetButtonLabel(KeyCode keyCode)
        {
            return keyCode switch
            {
                KeyCode.JoystickButton0 => "A / Cross",
                KeyCode.JoystickButton1 => "B / Circle",
                KeyCode.JoystickButton2 => "X / Square",
                KeyCode.JoystickButton3 => "Y / Triangle",
                KeyCode.JoystickButton4 => "LB / L1",
                KeyCode.JoystickButton5 => "RB / R1",
                KeyCode.JoystickButton6 => "Back / Share",
                KeyCode.JoystickButton7 => "Start / Options",
                KeyCode.JoystickButton8 => "L3",
                KeyCode.JoystickButton9 => "R3",
                KeyCode.JoystickButton10 => "Pad 10",
                KeyCode.JoystickButton11 => "Pad 11",
                KeyCode.JoystickButton12 => "Pad 12",
                KeyCode.JoystickButton13 => "Pad 13",
                KeyCode.JoystickButton14 => "Pad 14",
                KeyCode.JoystickButton15 => "Pad 15",
                KeyCode.JoystickButton16 => "Pad 16",
                KeyCode.JoystickButton17 => "Pad 17",
                KeyCode.JoystickButton18 => "Pad 18",
                KeyCode.JoystickButton19 => "Pad 19",
                _ => keyCode.ToString()
            };
        }

        public bool TryReadAnyJoystickButtonDown(out KeyCode keyCode)
        {
            for (int i = 0; i <= 19; i++)
            {
                KeyCode candidate = (KeyCode)((int)KeyCode.JoystickButton0 + i);
                if (Input.GetKeyDown(candidate))
                {
                    keyCode = candidate;
                    return true;
                }
            }

            keyCode = KeyCode.None;
            return false;
        }

        private void SaveNow()
        {
            string json = JsonUtility.ToJson(bindingData, true);
            File.WriteAllText(SavePath, json);
        }

        private void LoadIfPresent()
        {
            if (!File.Exists(SavePath))
            {
                return;
            }

            string json = File.ReadAllText(SavePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return;
            }

            BindingData loaded = JsonUtility.FromJson<BindingData>(json);
            if (loaded == null)
            {
                return;
            }

            bindingData = loaded;
            bool legacyNeedsArrowFix = bindingData.jumpButton == 0 &&
                bindingData.dashButton == 1 &&
                bindingData.attackButton == 2 &&
                bindingData.arrowButton == 0 &&
                bindingData.chargedAttackButton == 0;
            if (legacyNeedsArrowFix)
            {
                bindingData.arrowButton = 3;
                bindingData.chargedAttackButton = 5;
            }

            bool legacyNeedsParryMigration = bindingData.jumpButton == 0 &&
                bindingData.parryButton == 0 &&
                bindingData.dashButton == 1 &&
                bindingData.attackButton == 2 &&
                bindingData.arrowButton == 3 &&
                bindingData.chargedAttackButton == 5;
            if (legacyNeedsParryMigration)
            {
                bindingData.parryButton = 1;
                bindingData.dashButton = 4;
            }

            bindingData.moveDeadzone = Mathf.Clamp(bindingData.moveDeadzone, 0.05f, 0.75f);
        }
    }
}
