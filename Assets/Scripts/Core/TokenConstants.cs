// Cropolis | TokenConstants.cs | Static token display constants
// Centralizes all token formatting so UI code never hard-codes symbols.
// RULE: SEEDS shown as "🌾 [amount]" | $POLIS shown as "🏛 [amount]"
// See CROPOLIS.md §CODING CONSTRAINTS rule 5.

namespace Cropolis.Core
{
    /// <summary>
    /// Token display constants and formatting utilities.
    /// All UI code must use these — never hard-code token symbols.
    /// </summary>
    public static class TokenConstants
    {
        // ── Token Identifiers ───────────────────────────────

        /// <summary>Off-chain soft currency name.</summary>
        public const string SEEDS_NAME = "SEEDS";

        /// <summary>On-chain governance token name.</summary>
        public const string POLIS_NAME = "$POLIS";

        // ── Display Symbols (per CROPOLIS.md rule 5) ────────

        /// <summary>SEEDS emoji prefix for UI display.</summary>
        public const string SEEDS_EMOJI = "🌾";

        /// <summary>$POLIS emoji prefix for UI display.</summary>
        public const string POLIS_EMOJI = "🏛";

        // ── Supply Constants ────────────────────────────────

        /// <summary>$POLIS fixed supply: 1 billion (raw, without decimals).</summary>
        public const long POLIS_TOTAL_SUPPLY = 1_000_000_000;

        /// <summary>$POLIS decimal places on Sui.</summary>
        public const int POLIS_DECIMALS = 9;

        /// <summary>Minimum SEEDS required per $POLIS withdrawal transaction.</summary>
        public const long SEEDS_MIN_WITHDRAWAL = 50_000;

        // ── Base Exchange Rate ───────────────────────────────

        /// <summary>Base rate before dynamic adjustments: 10,000 SEEDS per $POLIS.</summary>
        public const long BASE_SEEDS_PER_POLIS = 10_000;

        // ── Formatting Helpers ──────────────────────────────

        /// <summary>
        /// Format a SEEDS amount for UI display.
        /// Example: FormatSeeds(12500) → "🌾 12,500"
        /// </summary>
        public static string FormatSeeds(long amount) =>
            $"{SEEDS_EMOJI} {amount:N0}";

        /// <summary>
        /// Format a $POLIS amount for UI display.
        /// Example: FormatPolis(3.5) → "🏛 3.50"
        /// </summary>
        public static string FormatPolis(double amount) =>
            $"{POLIS_EMOJI} {amount:N2}";
    }
}
