using RogueAction2D.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace RogueAction2D.EditorTools
{
    internal static class PrototypeAnimatorAssetBootstrap
    {
        internal const string AnimationRoot = "Assets/Animation";
        internal const string PlayerRoot = "Assets/Animation/Player";
        internal const string PlayerControllerPath = "Assets/Animation/Player/PrototypePlayer.controller";
        internal const string ReferenceRoot = "Assets/Resources";
        internal const string PlayerReferenceRoot = "Assets/Resources/PlayerReference";
        internal const string PlayerPoseLibraryPath = "Assets/Resources/PlayerReference/PlayerReferencePoseLibrary.asset";
        internal const string DefaultPoseSpritePath = "Assets/Resources/PlayerReference/Char1Pose5.png";

        [InitializeOnLoadMethod]
        private static void EnsureAssetsOnLoad()
        {
            try
            {
                EnsureAssets();
            }
            catch (System.Exception exception)
            {
                Debug.LogError($"Prototype animator bootstrap failed: {exception}");
            }
        }

        [MenuItem("Tools/RogueAction2D/Refresh Prototype Animator Assets")]
        internal static void EnsureAssets()
        {
            try
            {
                EnsureFolder("Assets", "Animation");
                EnsureFolder(AnimationRoot, "Player");
                EnsureFolder("Assets", "Resources");
                EnsureFolder(ReferenceRoot, "PlayerReference");

                EnsurePlayerPoseLibrary();
                EnsurePlayerController();

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
            catch (System.Exception exception)
            {
                Debug.LogError($"EnsureAssets failed: {exception}");
                throw;
            }
        }

        private static void EnsurePlayerPoseLibrary()
        {
            PlayerReferencePoseLibrary library = AssetDatabase.LoadAssetAtPath<PlayerReferencePoseLibrary>(PlayerPoseLibraryPath);
            if (library == null)
            {
                library = ScriptableObject.CreateInstance<PlayerReferencePoseLibrary>();
                AssetDatabase.CreateAsset(library, PlayerPoseLibraryPath);
            }

            Sprite fallbackSprite = AssetDatabase.LoadAssetAtPath<Sprite>(DefaultPoseSpritePath);
            if (fallbackSprite != null)
            {
                library.AssignFallback(
                    fallbackSprite,
                    new Vector3(0f, -0.1f, 0f),
                    new Vector3(0.34f, 0.34f, 1f));
                EditorUtility.SetDirty(library);
            }
        }

        private static void EnsurePlayerController()
        {
            AnimatorController controller = LoadOrCreateController(PlayerControllerPath);
            SyncParameter(controller, "State", AnimatorControllerParameterType.Int);
            SyncParameter(controller, "MoveSpeed", AnimatorControllerParameterType.Float);
            SyncParameter(controller, "VerticalSpeed", AnimatorControllerParameterType.Float);
            SyncParameter(controller, "Grounded", AnimatorControllerParameterType.Bool);
            SyncParameter(controller, "WallSliding", AnimatorControllerParameterType.Bool);
            SyncParameter(controller, "Dashing", AnimatorControllerParameterType.Bool);
            SyncParameter(controller, "Facing", AnimatorControllerParameterType.Float);

            AnimatorStateMachine stateMachine = EnsureBaseStateMachine(controller);
            ResetStates(stateMachine);

            AddPlayerState(stateMachine, "Idle", (int)PlayerAnimationState.Idle, new Vector3(220f, 90f));
            AddPlayerState(stateMachine, "Run", (int)PlayerAnimationState.Run, new Vector3(450f, 90f));
            AddPlayerState(stateMachine, "Jump", (int)PlayerAnimationState.Jump, new Vector3(220f, 220f));
            AddPlayerState(stateMachine, "Fall", (int)PlayerAnimationState.Fall, new Vector3(450f, 220f));
            AddPlayerState(stateMachine, "Dash", (int)PlayerAnimationState.Dash, new Vector3(680f, 90f));
            AddPlayerState(stateMachine, "WallSlide", (int)PlayerAnimationState.WallSlide, new Vector3(680f, 220f));
            AddPlayerState(stateMachine, "Attack", (int)PlayerAnimationState.Attack, new Vector3(220f, 350f));
            AddPlayerState(stateMachine, "Hurt", (int)PlayerAnimationState.Hurt, new Vector3(450f, 350f));
            AddPlayerState(stateMachine, "Dead", (int)PlayerAnimationState.Dead, new Vector3(680f, 350f));
        }

        private static void AddPlayerState(AnimatorStateMachine stateMachine, string clipName, int stateValue, Vector3 position)
        {
            AnimationClip clip = EnsureClip($"{PlayerRoot}/{clipName}.anim");
            ConfigurePlayerClip(clip, (PlayerAnimationState)stateValue);
            AnimatorState state = stateMachine.AddState(clipName, position);
            state.motion = clip;
            if (stateValue == (int)PlayerAnimationState.Idle)
            {
                stateMachine.defaultState = state;
            }

            AddStateTransition(stateMachine, state, stateValue);
        }

        private static AnimatorController LoadOrCreateController(string path)
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            }

            return controller;
        }

        private static AnimatorStateMachine EnsureBaseStateMachine(AnimatorController controller)
        {
            AnimatorControllerLayer[] layers = controller.layers;
            if (layers == null || layers.Length == 0)
            {
                layers = new[]
                {
                    new AnimatorControllerLayer
                    {
                        name = "Base Layer",
                        defaultWeight = 1f,
                        stateMachine = null
                    }
                };
                controller.layers = layers;
            }

            AnimatorControllerLayer baseLayer = layers[0];
            if (baseLayer.stateMachine == null)
            {
                AnimatorStateMachine stateMachine = new AnimatorStateMachine
                {
                    name = $"{controller.name}_StateMachine"
                };
                AssetDatabase.AddObjectToAsset(stateMachine, controller);
                baseLayer.stateMachine = stateMachine;
                layers[0] = baseLayer;
                controller.layers = layers;
                EditorUtility.SetDirty(controller);
                AssetDatabase.ImportAsset(AssetDatabase.GetAssetPath(controller));
            }

            return controller.layers[0].stateMachine;
        }

        private static AnimationClip EnsureClip(string path)
        {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip != null)
            {
                return clip;
            }

            clip = new AnimationClip
            {
                frameRate = 12f,
                name = System.IO.Path.GetFileNameWithoutExtension(path)
            };
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        private static void ConfigurePlayerClip(AnimationClip clip, PlayerAnimationState state)
        {
            if (clip == null)
            {
                return;
            }

            float duration = state switch
            {
                PlayerAnimationState.Run => 0.34f,
                PlayerAnimationState.Jump => 0.22f,
                PlayerAnimationState.Fall => 0.24f,
                PlayerAnimationState.Dash => 0.18f,
                PlayerAnimationState.WallSlide => 0.28f,
                PlayerAnimationState.Attack => 0.18f,
                PlayerAnimationState.Hurt => 0.18f,
                PlayerAnimationState.Dead => 0.26f,
                _ => 0.7f,
            };

            Keyframe[] posY = state switch
            {
                PlayerAnimationState.Run => Curve(0f, 0f, duration * 0.25f, 0.08f, duration * 0.5f, 0f, duration * 0.75f, -0.04f, duration, 0f),
                PlayerAnimationState.Jump => Curve(0f, 0f, duration * 0.35f, 0.1f, duration, 0.02f),
                PlayerAnimationState.Fall => Curve(0f, 0.02f, duration * 0.5f, -0.03f, duration, -0.05f),
                PlayerAnimationState.Dash => Curve(0f, 0f, duration, 0f),
                PlayerAnimationState.WallSlide => Curve(0f, 0f, duration * 0.5f, -0.04f, duration, 0f),
                PlayerAnimationState.Attack => Curve(0f, 0f, duration * 0.35f, 0.03f, duration, 0f),
                PlayerAnimationState.Hurt => Curve(0f, 0f, duration * 0.35f, 0.01f, duration, 0f),
                PlayerAnimationState.Dead => Curve(0f, 0f, duration, -0.06f),
                _ => Curve(0f, 0f, duration * 0.5f, 0.03f, duration, 0f),
            };

            SetCurve(clip, "m_LocalPosition.y", posY);
            RemoveCurve(clip, "m_LocalScale.x");
            RemoveCurve(clip, "m_LocalScale.y");
            ApplyPlayerPoseFrames(clip, state, duration);
            SetLooping(clip, state == PlayerAnimationState.Run || state == PlayerAnimationState.Idle || state == PlayerAnimationState.WallSlide);
            clip.EnsureQuaternionContinuity();
            EditorUtility.SetDirty(clip);
        }

        private static void ApplyPlayerPoseFrames(AnimationClip clip, PlayerAnimationState state, float duration)
        {
            PlayerReferencePoseLibrary library = AssetDatabase.LoadAssetAtPath<PlayerReferencePoseLibrary>(PlayerPoseLibraryPath);
            if (library == null)
            {
                return;
            }

            PlayerReferencePoseLibrary.PoseDefinition pose = library.GetPose(state);
            if (pose.Sprite == null)
            {
                return;
            }

            ObjectReferenceKeyframe[] keys =
            {
                new ObjectReferenceKeyframe { time = 0f, value = pose.Sprite },
                new ObjectReferenceKeyframe { time = Mathf.Max(0.016f, duration), value = pose.Sprite }
            };

            EditorCurveBinding binding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        }

        private static void SetCurve(AnimationClip clip, string propertyName, Keyframe[] keys)
        {
            AnimationCurve curve = new(keys);
            for (int i = 0; i < curve.keys.Length; i++)
            {
                AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.Auto);
                AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.Auto);
            }

            EditorCurveBinding binding = EditorCurveBinding.FloatCurve(string.Empty, typeof(Transform), propertyName);
            AnimationUtility.SetEditorCurve(clip, binding, curve);
        }

        private static void RemoveCurve(AnimationClip clip, string propertyName)
        {
            EditorCurveBinding binding = EditorCurveBinding.FloatCurve(string.Empty, typeof(Transform), propertyName);
            AnimationUtility.SetEditorCurve(clip, binding, null);
        }

        private static Keyframe[] Curve(params float[] values)
        {
            Keyframe[] keys = new Keyframe[values.Length / 2];
            for (int i = 0; i < values.Length; i += 2)
            {
                keys[i / 2] = new Keyframe(values[i], values[i + 1]);
            }

            return keys;
        }

        private static void SetLooping(AnimationClip clip, bool loop)
        {
            SerializedObject serializedObject = new(clip);
            SerializedProperty settings = serializedObject.FindProperty("m_AnimationClipSettings");
            if (settings != null)
            {
                SerializedProperty loopTime = settings.FindPropertyRelative("m_LoopTime");
                if (loopTime != null)
                {
                    loopTime.boolValue = loop;
                }
            }

            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddStateTransition(AnimatorStateMachine stateMachine, AnimatorState targetState, int stateValue)
        {
            AnimatorStateTransition transition = stateMachine.AddAnyStateTransition(targetState);
            transition.hasExitTime = false;
            transition.hasFixedDuration = true;
            transition.duration = 0.02f;
            transition.canTransitionToSelf = false;
            transition.AddCondition(AnimatorConditionMode.Equals, stateValue, "State");
        }

        private static void SyncParameter(AnimatorController controller, string parameterName, AnimatorControllerParameterType type)
        {
            for (int i = 0; i < controller.parameters.Length; i++)
            {
                AnimatorControllerParameter parameter = controller.parameters[i];
                if (parameter.name == parameterName && parameter.type == type)
                {
                    return;
                }
            }

            controller.AddParameter(parameterName, type);
        }

        private static void ResetStates(AnimatorStateMachine stateMachine)
        {
            if (stateMachine == null)
            {
                return;
            }

            AnimatorStateTransition[] anyTransitions = stateMachine.anyStateTransitions;
            if (anyTransitions != null)
            {
                for (int i = anyTransitions.Length - 1; i >= 0; i--)
                {
                    if (anyTransitions[i] != null)
                    {
                        stateMachine.RemoveAnyStateTransition(anyTransitions[i]);
                    }
                }
            }

            ChildAnimatorState[] existingStates = stateMachine.states;
            if (existingStates == null)
            {
                return;
            }

            for (int i = existingStates.Length - 1; i >= 0; i--)
            {
                if (existingStates[i].state != null)
                {
                    stateMachine.RemoveState(existingStates[i].state);
                }
            }
        }

        private static void EnsureFolder(string parent, string child)
        {
            string combined = $"{parent}/{child}";
            if (!AssetDatabase.IsValidFolder(combined))
            {
                AssetDatabase.CreateFolder(parent, child);
            }
        }
    }
}
