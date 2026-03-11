// Cropolis | CropolisSceneManager.cs | Async scene loading wrapper
// Wraps Unity's SceneManager with loading screen support.
// DECISION: Async + event-driven so UI can show progress bar.

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Cropolis.Core
{
    /// <summary>
    /// Async scene loader with progress callback.
    /// Usage: CropolisSceneManager.Instance.LoadScene("FarmScene", OnProgress);
    /// </summary>
    public class CropolisSceneManager : MonoBehaviour
    {
        // ── Singleton ───────────────────────────────────────
        private static CropolisSceneManager _instance;

        /// <summary>Global access to the scene manager.</summary>
        public static CropolisSceneManager Instance => _instance;

        // ── Events ──────────────────────────────────────────

        /// <summary>Fired during load. Param: progress 0.0–1.0.</summary>
        public static event Action<float> OnLoadProgress;

        /// <summary>Fired when a scene finishes loading. Param: scene name.</summary>
        public static event Action<string> OnSceneLoaded;

        // ── State ───────────────────────────────────────────
        private bool _isLoading;

        /// <summary>True while a scene is being loaded.</summary>
        public bool IsLoading => _isLoading;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
        }

        /// <summary>
        /// Load a scene asynchronously by name.
        /// Shows loading screen progress via OnLoadProgress event.
        /// </summary>
        /// <param name="sceneName">Name of the scene to load (must be in Build Settings).</param>
        /// <param name="onProgress">Optional per-frame progress callback (0.0–1.0).</param>
        public void LoadScene(string sceneName, Action<float> onProgress = null)
        {
            if (_isLoading)
            {
                Debug.LogWarning($"[Cropolis] Already loading a scene. Ignoring request for: {sceneName}");
                return;
            }

            StartCoroutine(LoadSceneAsync(sceneName, onProgress));
        }

        private IEnumerator LoadSceneAsync(string sceneName, Action<float> onProgress)
        {
            _isLoading = true;

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            op.allowSceneActivation = false;

            // Unity reports up to 0.9 while loading; 0.9→1.0 is activation
            while (op.progress < 0.9f)
            {
                float progress = Mathf.Clamp01(op.progress / 0.9f);
                onProgress?.Invoke(progress);
                OnLoadProgress?.Invoke(progress);
                yield return null;
            }

            // Loading complete — activate
            onProgress?.Invoke(1f);
            OnLoadProgress?.Invoke(1f);
            op.allowSceneActivation = true;

            _isLoading = false;

            Debug.Log($"[Cropolis] Scene loaded: {sceneName}");
            OnSceneLoaded?.Invoke(sceneName);
        }

        private void OnDestroy()
        {
            if (_instance == this)
                _instance = null;
        }
    }
}
