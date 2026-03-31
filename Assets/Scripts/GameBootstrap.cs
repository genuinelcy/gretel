using UnityEngine;
using RogueAction2D.Combat;
using RogueAction2D.Player;
using RogueAction2D.Save;
using RogueAction2D.Inputs;

namespace RogueAction2D
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private int targetFrameRate = 120;
        [SerializeField] private bool ensurePrototypeHelpers = true;
        [SerializeField] private bool preserveAuthoredSceneLayout = true;

        private void Awake()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = targetFrameRate;
            HitStopController.EnsureExists();
            PlayerRespawnPresentation.EnsureExists();
            SaveGameService.EnsureExists();
            InputBindingManager.EnsureExists();
            ControllerSettingsMenu.EnsureExists();

            if (ensurePrototypeHelpers)
            {
                string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
                bool keepLayout = PrototypeSceneRuntime.ShouldPreserveAuthoredSceneLayout(sceneName) || preserveAuthoredSceneLayout;
                if (keepLayout)
                {
                    PrototypeSceneRuntime.EnsureRuntimeOnlySetup();
                }
                else
                {
                    PrototypeSceneRuntime.EnsureSetup();
                }
            }
        }
    }
}
