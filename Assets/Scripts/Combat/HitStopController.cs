using System.Collections;
using UnityEngine;

namespace RogueAction2D.Combat
{
    public sealed class HitStopController : MonoBehaviour
    {
        private static HitStopController _instance;
        private Coroutine _routine;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public static void EnsureExists()
        {
            if (_instance != null)
            {
                return;
            }

            GameObject root = new("HitStopController");
            root.AddComponent<HitStopController>();
        }

        public static void Trigger(float timeScale, float duration)
        {
            EnsureExists();
            _instance.PlayHitStop(timeScale, duration);
        }

        private void PlayHitStop(float timeScale, float duration)
        {
            if (_routine != null)
            {
                StopCoroutine(_routine);
                Time.timeScale = 1f;
                Time.fixedDeltaTime = 0.02f;
            }

            _routine = StartCoroutine(HitStopRoutine(timeScale, duration));
        }

        private IEnumerator HitStopRoutine(float timeScale, float duration)
        {
            Time.timeScale = Mathf.Clamp(timeScale, 0.01f, 1f);
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
            yield return new WaitForSecondsRealtime(duration);
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f;
            _routine = null;
        }
    }
}
