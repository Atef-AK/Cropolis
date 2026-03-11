// Cropolis | UILanguage.cs | Blockchain-term remapping dictionary
// Players never see blockchain jargon — everything is remapped.
// RULE: "Wallet"→"Vault" | "NFT"→"Unique Item" | "Tx"→"Transfer"
// See CROPOLIS.md §CODING CONSTRAINTS rule 6.

using System.Collections.Generic;

namespace Cropolis.Core
{
    /// <summary>
    /// Blockchain-to-player language dictionary.
    /// All UI text must pass through this to hide blockchain jargon.
    /// Usage: UILanguage.Get("wallet") → "Vault"
    /// </summary>
    public static class UILanguage
    {
        // ── Term Mapping ────────────────────────────────────
        // Keys are lowercase blockchain terms.
        // Values are player-friendly replacements.

        private static readonly Dictionary<string, string> _terms = new()
        {
            { "wallet",         "Vault" },
            { "nft",            "Unique Item" },
            { "transaction",    "Transfer" },
            { "tx",             "Transfer" },
            { "blockchain",     "Secure Ledger" },
            { "on-chain",       "Secured" },
            { "off-chain",      "Local" },
            { "mint",           "Create" },
            { "burn",           "Consume" },
            { "stake",          "Lock In" },
            { "unstake",        "Withdraw" },
            { "gas fee",        "Processing Fee" },
            { "smart contract", "Game System" },
            { "token",          "Coin" },
            { "fungible",       "Stackable" },
            { "non-fungible",   "Unique" },
            { "airdrop",        "Bonus Drop" },
            { "whitelist",      "Early Access" },
            { "dex",            "Exchange" },
            { "liquidity",      "Market Supply" },
            { "oracle",         "Price Feed" },
            { "zklogin",        "Secure Sign-In" },
        };

        /// <summary>
        /// Get the player-friendly term for a blockchain concept.
        /// Returns the original term if no mapping exists.
        /// </summary>
        /// <param name="blockchainTerm">The blockchain term (case-insensitive).</param>
        /// <returns>Player-friendly equivalent.</returns>
        public static string Get(string blockchainTerm)
        {
            return _terms.TryGetValue(blockchainTerm.ToLowerInvariant(), out string friendly)
                ? friendly
                : blockchainTerm;
        }

        /// <summary>
        /// Replace all known blockchain terms in a string with player-friendly versions.
        /// Useful for sanitizing text from backend before showing to players.
        /// </summary>
        /// <param name="text">Raw text potentially containing blockchain terms.</param>
        /// <returns>Sanitized text with player-friendly language.</returns>
        public static string Sanitize(string text)
        {
            string result = text;
            foreach (var kvp in _terms)
            {
                // Case-insensitive replacement
                result = System.Text.RegularExpressions.Regex.Replace(
                    result,
                    System.Text.RegularExpressions.Regex.Escape(kvp.Key),
                    kvp.Value,
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase
                );
            }
            return result;
        }
    }
}
