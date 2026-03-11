// Cropolis | CropolisEventBus.cs | Static event bus for decoupled messaging
// Systems communicate through events instead of direct references.
// DECISION: Static Action-based bus — zero allocation, no interface overhead.
// Good enough until we need prioritized/queued events (Phase 3+).

using System;
using UnityEngine;

namespace Cropolis.Core
{
    /// <summary>
    /// Lightweight static event bus for cross-system communication.
    /// Subscribe in OnEnable, unsubscribe in OnDisable to prevent leaks.
    /// </summary>
    public static class CropolisEventBus
    {
        // ── Token Events ────────────────────────────────────

        /// <summary>Fired when the player's SEEDS balance changes. Param: new balance.</summary>
        public static event Action<long> OnSeedsBalanceChanged;

        /// <summary>Fired when the player's $POLIS balance changes. Param: new balance.</summary>
        public static event Action<double> OnPolisBalanceChanged;

        // ── Farming Events ──────────────────────────────────

        /// <summary>Fired when a crop is planted. Param: plot ID.</summary>
        public static event Action<string> OnCropPlanted;

        /// <summary>Fired when a crop is harvested. Param: plot ID.</summary>
        public static event Action<string> OnCropHarvested;

        // ── City Events ─────────────────────────────────────

        /// <summary>Fired when a building is placed. Param: building ID.</summary>
        public static event Action<string> OnBuildingPlaced;

        /// <summary>Fired when a building is upgraded. Param: building ID.</summary>
        public static event Action<string> OnBuildingUpgraded;

        // ── Contest Events ──────────────────────────────────

        /// <summary>Fired when the player joins a contest. Param: contest ID.</summary>
        public static event Action<string> OnContestJoined;

        /// <summary>Fired when a contest ends. Param: contest ID.</summary>
        public static event Action<string> OnContestEnded;

        // ── Raise Helpers ───────────────────────────────────
        // Null-conditional (?.) prevents errors if nobody is listening.

        /// <summary>Raise SEEDS balance changed event.</summary>
        public static void RaiseSeedsBalanceChanged(long newBalance) =>
            OnSeedsBalanceChanged?.Invoke(newBalance);

        /// <summary>Raise $POLIS balance changed event.</summary>
        public static void RaisePolisBalanceChanged(double newBalance) =>
            OnPolisBalanceChanged?.Invoke(newBalance);

        /// <summary>Raise crop planted event.</summary>
        public static void RaiseCropPlanted(string plotId) =>
            OnCropPlanted?.Invoke(plotId);

        /// <summary>Raise crop harvested event.</summary>
        public static void RaiseCropHarvested(string plotId) =>
            OnCropHarvested?.Invoke(plotId);

        /// <summary>Raise building placed event.</summary>
        public static void RaiseBuildingPlaced(string buildingId) =>
            OnBuildingPlaced?.Invoke(buildingId);

        /// <summary>Raise building upgraded event.</summary>
        public static void RaiseBuildingUpgraded(string buildingId) =>
            OnBuildingUpgraded?.Invoke(buildingId);

        /// <summary>Raise contest joined event.</summary>
        public static void RaiseContestJoined(string contestId) =>
            OnContestJoined?.Invoke(contestId);

        /// <summary>Raise contest ended event.</summary>
        public static void RaiseContestEnded(string contestId) =>
            OnContestEnded?.Invoke(contestId);
    }
}
