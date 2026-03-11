# CROPOLIS — Agentic Development Context v3.0
# Game: Blockchain Farming + City Building + Stake-to-Win Contests
# Agent: Claude Opus 4.6 Thinking Mode via Antigravity IDE
# Last Updated: [UPDATE THIS AFTER EVERY SESSION]
══════════════════════════════════════════════════════════════
GAME IDENTITY
══════════════════════════════════════════════════════════════
Title: Cropolis
Genre: Multiplayer Farming + City Building + Blockchain NFT
Engine: Unity 3D 2022.3 LTS (C#)
Blockchain: Sui Network (Move language)
Networking: Photon PUN2
Backend: PlayFab (Microsoft Azure) — server-authoritative
Platform: Android (primary) / iOS (secondary)
Wallet Auth: zkLogin — Google/Apple sign-in → auto Sui wallet
Target FPS: 60 FPS on Snapdragon 665+ / 30 FPS on SD450
══════════════════════════════════════════════════════════════
HYBRID ARCHITECTURE (critical — never put daily actions on-chain)
══════════════════════════════════════════════════════════════
OFF-CHAIN (PlayFab): All gameplay — farm, build, feed, craft
ON-CHAIN (Sui): NFT ownership, $POLIS transfers, contest
 pool stakes, prize distribution, staking
SETTLEMENT TRIGGER: Player requests withdrawal / NFT trade /
 contest entry or payout / season end
══════════════════════════════════════════════════════════════
TOKEN ECONOMY
══════════════════════════════════════════════════════════════
SEEDS (Off-Chain Coin)
 Lives: PlayFab server (never on blockchain)
 Supply: Unlimited (server-issued on gameplay actions)
 Earned: All farming, animals, city income, quests, login
 Spent: Seeds, energy, crafting, speed-ups, basic builds
 Converts: Dynamic rate → $POLIS for premium actions
 Min withdrawal: 50,000 SEEDS per $POLIS transaction
 $POLIS (On-Chain Governance Token)
 Symbol: $POLIS | Emoji: 🏛 | Module: polis_token.move
 Type: Sui Coin<POLIS> (fungible)
 Supply: 1,000,000,000 FIXED — TreasuryCap locked forever
 Decimals: 9
 DEX: Cetus Protocol (Sui ecosystem)
 Oracle: Pyth Network (live price for exchange rate calc)
 Earned: Contest Top 10, staking rewards, season rankings
 Spent: All premium → split (burn/liquidity/treasury)
DYNAMIC EXCHANGE RATE FORMULA:
 SEEDS_per_POLIS = 10000
 × (SEEDS_circulating / SEEDS_target)
 × (POLIS_target_price / POLIS_market_price)
FEE SPLITS (by transaction type):
 Asset Upgrade: 70% burn / 15% liq / 15% treasury
 NFT Primary Sale: 40% burn / 30% liq / 20% tsy / 10% creator
 NFT Secondary Sale: 30% burn / 20% liq / 10% tsy / 40% royalty
 Contest Pool Fee (5%): 60% burn / 20% liq / 20% treasury
 Breeding: 60% burn / 20% liq / 20% treasury
 SEEDS Conversion Fee: 50% burn / 30% liq / 20% treasury
 Mystery Box: 50% burn / 25% liq / 25% treasury
══════════════════════════════════════════════════════════════
CONTEST SYSTEM
══════════════════════════════════════════════════════════════
Entry Requirements:
 - Account Level 5+
 - Contest License NFT (expires after 4 uses)
 - $POLIS stake locked for 7-day contest duration
Pool Tiers:
 Seedling: Solo, 10 $POLIS, 50 player min
 Grower: Solo, 50 $POLIS, 100 player min
 Champion: Solo, 150 $POLIS, 200 player min
 Harvester: Squad×10, 200 $POLIS/player, 20 squads
 Empire: Squad×20, 500 $POLIS/player, 10 squads
Payout: Top 10 only. Ranks 11+ lose full stake.
 Rank 1:35% / Rank2:20% / Rank3:12% / Rank4:8%
 Rank 5:6% / Rank6:4% / Rank7-8:3% / Rank9-10:2%
Contest Modes (by season):
 Summer: Blight Survival (panic farming, rot mechanic)
 Fall: City-State Export (squad manifest race)
 Winter: Golden Seed Lottery (1% Divine Crop chance)
══════════════════════════════════════════════════════════════
ASSET ECONOMY
══════════════════════════════════════════════════════════════
All assets have Level 1-10. Upgrades cost $POLIS (or SEEDS
converted at live rate). All upgrade $POLIS is burned (split).
LAND NFTs: 7 types, L1-10, $5-2000 $POLIS/upgrade range
ENERGY: Wood Burner→Oil→Solar→Hydro→Power Plant→Fusion Core
FACTORIES: Mill, Bakery, Restaurant, Forge, Factory, Winery, Lab
MINES: Stone, Iron, Lumber, Oil, Gold, Crystal, Coal, Uranium
LABORERS: NFTs with XP, skills, aging (1500h retirement)
 Breed cost: 50 $POLIS. Skills inherited 50% chance.
ANIMALS: Chicken/Cow/Sheep/Bees/Bison/Dragon + cross-breeds
 Breed cost: 15-500 $POLIS. Rare variants: 2-10% chance.
══════════════════════════════════════════════════════════════
SMART CONTRACT MODULES (/Cropolis/contracts/sources/)
══════════════════════════════════════════════════════════════
polis_token.move — $POLIS Coin<POLIS> 1B fixed
seeds_exchange.move — Dynamic rate + atomic mint/burn
treasury.move — Fee collection + withdrawal auth
land_nft.move — Land parcel Dynamic Objects
building_nft.move — Upgradeable building NFTs
crop_object.move — CropPlot 6-stage Dynamic Objects
laborer_nft.move — Skill NFTs with XP + breeding
animal_nft.move — Breedable animal NFTs
contest_pool.move — Stake, lock, score, distribute
contest_license_nft.move — Entry credential (4-use limit)
kiosk_market.move — NFT marketplace (Sui Kiosk)
staking_vault.move — Stake $POLIS → earn SEEDS
season_rewards.move — Weekly/season prize distribution
══════════════════════════════════════════════════════════════
UNITY ASSET PATHS (all relative to /Cropolis/Assets/)
══════════════════════════════════════════════════════════════
ThirdParty/SurvivalEngine/ — Survival Engine Online
ThirdParty/CityBuilderKit/ — Classic City Builder Kit
ThirdParty/Photon/ — Photon PUN2
ThirdParty/PlayFab/ — PlayFab SDK
ThirdParty/SuiSDK/ — Sui Unity SDK
ThirdParty/DOTween/ — DOTween Pro
ThirdParty/NiceVibrations/ — Nice Vibrations
ThirdParty/InventoryPro/ — Inventory Pro
ThirdParty/WeatherMaker/ — Weather Maker
ThirdParty/Beautify/ — Beautify Post Processing
Art/Polygon/Farm/ — POLYGON Farm Pack
Art/Polygon/Town/ — POLYGON Town Pack
Art/Polygon/Nature/ — POLYGON Nature Pack
Art/Polygon/Fantasy/ — POLYGON Fantasy Pack
Art/Polygon/Starter/ — POLYGON Starter (FREE)
Art/Characters/Modular/ — Modular Fantasy Heroes
UI/MobileKit/ — Mobile Game UI Kit Fantasy
══════════════════════════════════════════════════════════════
CODING CONSTRAINTS (agent must always follow)
══════════════════════════════════════════════════════════════
1. NEVER modify files inside ThirdParty/ or Art/ folders
 Extend via inheritance or composition only
2. New scripts → correct Assets/ subfolder by system
3. Every public method → XML doc comment + plain-English above
4. File header: // Cropolis | [Script].cs | [description]
5. Token UI display: SEEDS as "🌾 [amount]" | $POLIS as "🏛 [amount]"
6. Blockchain language hidden from players:
 "Wallet"→"Vault" | "NFT"→"Unique Item" | "Tx"→"Transfer"
7. Server time (PlayFab) always used for timestamps — never device
8. Every mission ends with MISSION_REPORT.md
══════════════════════════════════════════════════════════════
CURRENT DEVELOPMENT STATE (UPDATE AFTER EVERY MISSION)
══════════════════════════════════════════════════════════════
Current Phase: Phase 0 — Project Setup
Last Mission: Mission 0.2 — Asset Import (Conflict-Safe Sequence)
Next Mission: Mission 0.3 — PlayFab + Sui SDK Integration
Open Issues: Developer must follow IMPORT_LOG.md in Unity Editor (4 rounds)
Last Updated: 2026-03-11
Phase Checklist:
 [/] Phase 0 — Unity setup + all assets imported + Git
 [ ] Phase 1 — Farming (crops + animals + seasons)
 [ ] Phase 2 — City building (grid + chains + population)
 [ ] Phase 3 — Multiplayer (Photon visits + alliances)
 [ ] Phase 4 — Blockchain (tokens + NFTs + zkLogin)
 [ ] Phase 5 — Contest system (all 3 modes + pool contract)
 [ ] Phase 6 — Economy (energy + IAP + exchange rate)
 [ ] Phase 7 — UI/UX (all 8 screens + marketplace)
 [ ] Phase 8 — Launch (optimization + audit + Play Store)
Deployed Contracts (fill after each deployment):
 $POLIS package ID: [fill]
 seeds_exchange package ID: [fill]
 treasury address: [fill]
 contest_pool package ID: [fill]
 kiosk_market package ID: [fill]
 Current network: devnet
