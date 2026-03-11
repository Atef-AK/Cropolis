// Cropolis | GameManager.cs | Singleton bootstrap entry point
// This is the root MonoBehaviour that initializes all game systems.
// Persists across scenes via DontDestroyOnLoad.
// DECISION: Singleton pattern chosen for simplicity — beginner-friendly,
// and sufficient for a single-game-instance mobile title.

using UnityEngine;

namespace Cropolis.Core
{
    /// <summary>
    /// Root game manager — bootstraps all subsystems on Awake.
    /// Singleton: lives for the entire application lifetime.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        // ── Singleton ───────────────────────────────────────
        private static GameManager _instance;

        /// <summary>
        /// Global access to the GameManager singleton.
        /// Returns null if not yet initialized (check before use).
        /// </summary>
        public static GameManager Instance => _instance;

        // ── Lifecycle ───────────────────────────────────────

        private void Awake()
        {
            // Enforce single instance across scene loads
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeSystems();
        }

        /// <summary>
        /// Initialize all game subsystems in dependency order.
        /// Called once on first Awake.
        /// </summary>
        private void InitializeSystems()
        {
            // TODO: Phase 1+ — initialize in this order:
            // 1. TokenConstants (static, no init needed)
            // 2. UILanguage (static, no init needed)
            // 3. CropolisEventBus (static, no init needed)
            // 4. PlayFab authentication
            // 5. Scene manager
            // 6. Audio manager
            // 7. Input system

            Debug.Log("[Cropolis] GameManager initialized. Systems ready.");
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
    }
}
