using RogueAction2D.Combat;
using RogueAction2D.Progression;
using RogueAction2D.Prototype;
using UnityEditor;
using UnityEngine;

namespace RogueAction2D.EditorTools
{
    public sealed class RogueMapEditorWindow : EditorWindow
    {
        private Vector2 _scrollPosition;
        private Vector3 _placementPosition = new(0f, 0f, 0f);
        private Vector2 _platformSize = new(4f, 0.7f);
        private Vector2 _wallSize = new(1f, 6f);
        private Vector2 _triggerSize = new(3.5f, 2.5f);
        private Vector2 _gateSize = new(1.2f, 3.6f);
        private bool _forestWallMode;

        private string _platformName = "Platform";
        private string _wallName = "Wall";
        private string _gateName = "Stage Gate";
        private string _goalObjectName = "Stage Goal";
        private string _goalId = "goal_custom";
        private string _goalLabel = "Reach the marked place";
        private string _goalMessage = "A new path opens.";
        private string _goalBanner = "A threshold stirs.";
        private float _goalBannerDuration = 2.8f;
        private float _goalFadeAlpha = 0.28f;

        private string _storyObjectName = "Story Beat";
        private string _storyBeatId = "story_custom";
        private string _requiredGoalId = string.Empty;
        private string _requiredStoryBeatId = string.Empty;
        private string _storyHudMessage = "Something has changed in the woods.";
        private float _storyHudDuration = 3.2f;
        private string _storyBanner = "A whisper in the trees.";
        private float _storyBannerDuration = 2.8f;
        private float _storyFadeAlpha = 0.28f;
        private bool _storyPersistInSave = true;
        private bool _storyOneShot = true;

        private PlayerAbility _shrineAbility = PlayerAbility.DoubleJump;
        private string _shrineLabel = "Second Step Relic";
        private string _shrineMessage = "A hidden power answers Gretel.";

        private string _encounterId = "encounter_custom";
        private string _encounterLabel = "Clear the path";
        private string _encounterStartMessage = "Enemies sensed you.";
        private string _encounterClearMessage = "The way ahead opens.";

        [MenuItem("Tools/RogueAction2D/Map Editor")]
        private static void Open()
        {
            RogueMapEditorWindow window = GetWindow<RogueMapEditorWindow>("Rogue Map Editor");
            window.minSize = new Vector2(420f, 520f);
            window.Show();
        }

        private void OnGUI()
        {
            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);

            DrawHeader();
            EditorGUILayout.Space(6f);
            DrawSceneActions();
            EditorGUILayout.Space(8f);
            DrawPlacementTools();
            EditorGUILayout.Space(8f);
            DrawTriggerTools();
            EditorGUILayout.Space(8f);
            DrawForestTools();
            EditorGUILayout.Space(8f);
            DrawSelectionHelp();

            EditorGUILayout.EndScrollView();
        }

        private void DrawHeader()
        {
            EditorGUILayout.LabelField("RogueAction2D Map Editor", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "현재 씬에서 플레이어, 플랫폼, 벽, 게이트, 스토리 비트, 전투 트리거를 직접 배치할 수 있습니다. 선택한 적과 게이트를 기준으로 전투 구간도 바로 만들 수 있습니다.",
                MessageType.Info);
        }

        private void DrawSceneActions()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Scene Actions", EditorStyles.boldLabel);

            if (GUILayout.Button("Create Combat Sandbox Scene"))
            {
                CreateCombatTestMenu.GenerateCombatSandboxScene();
            }

            if (GUILayout.Button("Create Forest Intro Scene"))
            {
                CreateCombatTestMenu.GenerateForestIntroScene();
            }

            if (GUILayout.Button("Ensure Bootstrap"))
            {
                Selection.activeGameObject = RogueMapEditorUtility.EnsureBootstrap();
            }

            if (GUILayout.Button("Save Current Scene"))
            {
                RogueMapEditorUtility.SaveActiveSceneWithPrompt();
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawPlacementTools()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Placement", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Use SceneView Pivot"))
            {
                _placementPosition = RogueMapEditorUtility.GetSceneViewPivotOrFallback(_placementPosition);
                _placementPosition.z = 0f;
            }

            if (GUILayout.Button("Use Selection Position") && Selection.activeTransform != null)
            {
                _placementPosition = Selection.activeTransform.position;
                _placementPosition.z = 0f;
            }
            EditorGUILayout.EndHorizontal();

            _placementPosition = EditorGUILayout.Vector3Field("Position", _placementPosition);

            EditorGUILayout.Space(4f);
            EditorGUILayout.LabelField("Actors", EditorStyles.miniBoldLabel);
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Player"))
            {
                Selection.activeGameObject = RogueMapEditorUtility.CreatePlayer(_placementPosition);
            }

            if (GUILayout.Button("Camera"))
            {
                Transform followTarget = RogueMapEditorUtility.FindFollowTargetFromSelectionOrScene();
                Camera camera = RogueMapEditorUtility.CreateCamera(new Vector3(_placementPosition.x, _placementPosition.y, -10f), followTarget);
                Selection.activeGameObject = camera.gameObject;
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Checkpoint"))
            {
                Selection.activeGameObject = RogueMapEditorUtility.CreateCheckpoint(_placementPosition);
            }

            if (GUILayout.Button("Ability Shrine"))
            {
                Selection.activeGameObject = RogueMapEditorUtility.CreateAbilityShrine(_placementPosition, _shrineAbility, _shrineLabel, _shrineMessage);
            }
            EditorGUILayout.EndHorizontal();

            _shrineAbility = (PlayerAbility)EditorGUILayout.EnumPopup("Shrine Ability", _shrineAbility);
            _shrineLabel = EditorGUILayout.TextField("Shrine Label", _shrineLabel);
            _shrineMessage = EditorGUILayout.TextField("Shrine Message", _shrineMessage);

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Enemies", EditorStyles.miniBoldLabel);
            if (GUILayout.Button("Bat"))
            {
                Selection.activeGameObject = RogueMapEditorUtility.CreateBat(_placementPosition);
            }

            if (GUILayout.Button("Clear All Enemies In Scene"))
            {
                int removed = RogueMapEditorUtility.ClearEnemiesInCurrentScene();
                ShowNotification(new GUIContent($"Cleared {removed} enemies"));
            }

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Terrain", EditorStyles.miniBoldLabel);
            _platformName = EditorGUILayout.TextField("Platform Name", _platformName);
            _platformSize = EditorGUILayout.Vector2Field("Platform Size", _platformSize);
            if (GUILayout.Button("Create Platform"))
            {
                Selection.activeGameObject = RogueMapEditorUtility.CreatePlatform(_platformName, _placementPosition, _platformSize);
            }

            _wallName = EditorGUILayout.TextField("Wall Name", _wallName);
            _wallSize = EditorGUILayout.Vector2Field("Wall Size", _wallSize);
            if (GUILayout.Button("Create Wall"))
            {
                Selection.activeGameObject = RogueMapEditorUtility.CreateWall(_wallName, _placementPosition, _wallSize);
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawTriggerTools()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Triggers And Gates", EditorStyles.boldLabel);

            _gateName = EditorGUILayout.TextField("Gate Name", _gateName);
            _gateSize = EditorGUILayout.Vector2Field("Gate Size", _gateSize);
            if (GUILayout.Button("Create Gate"))
            {
                Selection.activeGameObject = RogueMapEditorUtility.CreateGate(_gateName, _placementPosition, _gateSize);
            }

            EditorGUILayout.Space(6f);
            _triggerSize = EditorGUILayout.Vector2Field("Trigger Size", _triggerSize);

            EditorGUILayout.LabelField("Stage Goal", EditorStyles.miniBoldLabel);
            _goalObjectName = EditorGUILayout.TextField("Goal Object Name", _goalObjectName);
            _goalId = EditorGUILayout.TextField("Goal Id", _goalId);
            _goalLabel = EditorGUILayout.TextField("Goal Label", _goalLabel);
            _goalMessage = EditorGUILayout.TextField("Goal Message", _goalMessage);
            _goalBanner = EditorGUILayout.TextField("Goal Banner", _goalBanner);
            _goalBannerDuration = EditorGUILayout.FloatField("Goal Banner Duration", _goalBannerDuration);
            _goalFadeAlpha = EditorGUILayout.Slider("Goal Fade Alpha", _goalFadeAlpha, 0f, 1f);
            if (GUILayout.Button("Create Stage Goal"))
            {
                Selection.activeGameObject = RogueMapEditorUtility.CreateStageGoal(
                    _goalObjectName,
                    _placementPosition,
                    _triggerSize,
                    _goalId,
                    _goalLabel,
                    _goalMessage,
                    _goalBanner,
                    _goalBannerDuration,
                    _goalFadeAlpha);
            }

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Story Beat", EditorStyles.miniBoldLabel);
            _storyObjectName = EditorGUILayout.TextField("Story Object Name", _storyObjectName);
            _storyBeatId = EditorGUILayout.TextField("Story Beat Id", _storyBeatId);
            _requiredGoalId = EditorGUILayout.TextField("Required Goal Id", _requiredGoalId);
            _requiredStoryBeatId = EditorGUILayout.TextField("Required Story Beat Id", _requiredStoryBeatId);
            _storyHudMessage = EditorGUILayout.TextField("HUD Message", _storyHudMessage);
            _storyHudDuration = EditorGUILayout.FloatField("HUD Duration", _storyHudDuration);
            _storyBanner = EditorGUILayout.TextField("Banner Text", _storyBanner);
            _storyBannerDuration = EditorGUILayout.FloatField("Banner Duration", _storyBannerDuration);
            _storyFadeAlpha = EditorGUILayout.Slider("Story Fade Alpha", _storyFadeAlpha, 0f, 1f);
            _storyPersistInSave = EditorGUILayout.Toggle("Persist In Save", _storyPersistInSave);
            _storyOneShot = EditorGUILayout.Toggle("One Shot", _storyOneShot);
            if (GUILayout.Button("Create Story Beat Trigger"))
            {
                Selection.activeGameObject = RogueMapEditorUtility.CreateStoryBeat(
                    _storyObjectName,
                    _placementPosition,
                    _triggerSize,
                    _storyBeatId,
                    _requiredGoalId,
                    _requiredStoryBeatId,
                    _storyHudMessage,
                    _storyHudDuration,
                    _storyBanner,
                    _storyBannerDuration,
                    _storyFadeAlpha,
                    _storyPersistInSave,
                    _storyOneShot);
            }

            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Encounter Trigger", EditorStyles.miniBoldLabel);
            _encounterId = EditorGUILayout.TextField("Encounter Id", _encounterId);
            _encounterLabel = EditorGUILayout.TextField("Objective Label", _encounterLabel);
            _encounterStartMessage = EditorGUILayout.TextField("Start Message", _encounterStartMessage);
            _encounterClearMessage = EditorGUILayout.TextField("Clear Message", _encounterClearMessage);

            if (GUILayout.Button("Create Encounter Trigger From Selection"))
            {
                if (!RogueMapEditorUtility.TryCollectEncounterSelection(out Health[] enemies, out SimpleStageGate primaryGate, out SimpleStageGate secondaryGate))
                {
                    EditorUtility.DisplayDialog(
                        "No Enemies Selected",
                        "선택한 오브젝트에서 Health를 가진 적을 찾지 못했습니다. 적을 먼저 선택한 뒤 다시 시도해 주세요. 게이트를 같이 선택하면 자동으로 연결됩니다.",
                        "OK");
                }
                else
                {
                    Selection.activeGameObject = RogueMapEditorUtility.CreateEncounterTrigger(
                        _placementPosition,
                        _triggerSize,
                        _encounterId,
                        _encounterLabel,
                        _encounterStartMessage,
                        _encounterClearMessage,
                        primaryGate,
                        secondaryGate,
                        enemies);
                }
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawForestTools()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Forest Tools", EditorStyles.boldLabel);

            if (GUILayout.Button("Ensure Forest Backdrop"))
            {
                RogueMapEditorUtility.EnsureForestBackdrop();
            }

            if (GUILayout.Button("Ensure Forest Interactives"))
            {
                RogueMapEditorUtility.EnsureForestInteractives();
            }

            _forestWallMode = EditorGUILayout.Toggle("Treat Selection As Wall", _forestWallMode);
            if (GUILayout.Button("Apply Forest Terrain To Selection"))
            {
                RogueMapEditorUtility.ApplyForestTerrainToSelection(_forestWallMode);
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawSelectionHelp()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Tips", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("- 적 + 게이트를 같이 선택한 뒤 `Create Encounter Trigger From Selection`을 누르면 전투 구간이 바로 만들어집니다.", EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.LabelField("- `Use SceneView Pivot`를 누르면 현재 씬 뷰 중심 위치에 바로 배치합니다.", EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.LabelField("- 숲 씬에서는 배치 후 `Ensure Forest Interactives`와 `Apply Forest Terrain To Selection`을 눌러서 분위기를 맞출 수 있습니다.", EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.EndVertical();
        }
    }
}
