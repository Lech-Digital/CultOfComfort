# Emulator playtest: 0.3.0 first session (2026-12-09)

Development build `CultOfComfort-0.3.0-emulator-dev.apk` on AVD coc-play (Pixel-size, 1080x2424) against a local
server (Development, a fresh SQLite file). About 15 minutes of the first session, then dev tools (Fill stores,
Finish now) to reach Hearth 3 and the screenshots.

## Works

- Breather on Night 1: "Wave 3/3 waits for you" and "Catch your breath. Wave 3 waits until you pick a boon." The wave
  stays put until a boon is picked, then comes about 3 s later. Night 3+ (the 5-wave punitive raid) does not wait.
- Both first ghost ✓ taps worked; the "ignored first ✓" did not reproduce.
- Determinism probe: "Deterministic: OK"; every Night and Pilgrims' stage came back VERIFIED by the server.
- The while-away Night (raid deadline passed with the app closed) resolved on return: 1 star, VERIFIED.
- Hearth 2 → 3 costs and timers as in `village-2026.12.08` (10 min, 20 min).
- Off-screen raiders get a red edge arrow with a count. On the Pilgrims' Way the raiders come up a south-west road
  well outside the starting camera; that is the most likely "invisible last raider". Not reproduced as a raider with no
  arrow.

## Problems seen

1. Intro "Skip ›" advances one slide per tap instead of skipping the intro (3 taps).
2. The coach note can overlap the drawer tabs.
3. The ghost ✓ ✗ Turn buttons can sit over the drawer's "Build" handle.
4. The boon notes sit mid-board in the bottom third; a tap meant to aim Hot Stones can pick a boon (and so call the
   next wave early on Nights 1-3). The gap note line is partly covered by the boon cards.
5. The first micro-raid gave 3 stars although 2 raiders reached the Hearth (the stars are about Hearth HP, but it reads
   odd next to "2 reached the Hearth").
6. Pilgrims' stage camera does not follow raiders on the far road; the player has to pan or trust the arrow.
7. The Tension strip read "Calm · Next: Locals" on Night 1 (the roster label, not the next Night's name).
8. Wandering cults were not on the local world map (the local server had no bot camps), so the new labels were only
   checked in EditMode tests, not on device.
