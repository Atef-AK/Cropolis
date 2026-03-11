// Cropolis | polis_token.move | $POLIS Coin<POLIS> — 1B fixed supply governance token
// On-chain fungible token. TreasuryCap locked after mint.
// See CROPOLIS.md §TOKEN ECONOMY for full spec.

module cropolis::polis_token {
    use sui::coin::{Self, Coin, TreasuryCap};
    use sui::url;

    /// One-Time-Witness for Coin<POLIS> registration
    public struct POLIS_TOKEN has drop {}

    /// Total fixed supply: 1,000,000,000 with 9 decimals
    const TOTAL_SUPPLY: u64 = 1_000_000_000_000_000_000; // 1B * 10^9

    /// Module initializer — called once on publish
    fun init(witness: POLIS_TOKEN, ctx: &mut TxContext) {
        // TODO: Create coin metadata, mint total supply, lock TreasuryCap
        // Implementation in Mission 4.1
    }
}
