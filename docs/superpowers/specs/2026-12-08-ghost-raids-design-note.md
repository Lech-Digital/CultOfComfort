# Ghost raids: a wandering cult comes calling, once a day

- **Date:** 2026-12-08
- **Status:** Design note, not built (0.3.0 shipped the honest label only: bot cults show as "Wandering cults")
- **From:** the 0.3.0 plan (first-session fixes and ASO), item 2

## Why

The world map is the only place where the game says other cults exist. With no players yet, every cult there is a bot
(ADR 0008), and until 0.3.0 the map called them "Rival cults", which read as other players. They now say what they
are: wandering cults the game runs. That is honest but quiet: a wandering cult only ever takes a share of faith at a
place. A once-a-day "ghost raid" would make them a face at the gate: the Damp Brethren come down the road tonight.

## The idea

- Once a day (from Hearth 2, outside the shield) one wandering cult near the village can send a **ghost raid**: an
  optional Night against that cult's followers, announced like a raid ("The Damp Brethren are coming for your
  towels · 2 h").
- It is a challenge, not a threat: no Tension, no wrecks that stay (fought fresh, like a Pilgrims' stage), no shield
  afterwards. Win it and that cult loses influence at the places it shares with you (it "goes home sulking"); stars pay
  Towels and a little Scrap.
- The raiders are the usual roster in the cult's colour with its banner. The cult's name and colour come from the
  world window the client already has (`WorldCultDto.name`, `colour`, `bot`).
- It is always labelled as a wandering cult. It never pretends to be a player's army.

## How it would fit the code

- **Simulation:** a new trial kind beside the Pilgrims' Way (`BaseState.Trials`): `BeginGhostRaid(cultId)` plans a
  `NightPlan` with a seed from the day and the cult id, fought fresh like a stage, by rules 1 (no boon wait). Replay
  and verification are the same as for a stage: the server replays the input log.
- **Server:** the world tick already knows which bots are near each village. The village needs a server-only command
  (like `WorldUpdate`, no wire form) that offers today's ghost raid with the cult's id and name, and the world needs an
  influence penalty on a win (a `WorldLedger` method, so the bots and the harness share it).
- **Client:** a note on the Tension strip and a card with the cult's name and banner, then the usual Night screen.
- **Determinism:** new plans only; no existing Night changes.

## Effort and why it waits

Roughly two to three days: a new trial kind with tests, a server-only command and a ledger change with tests, the
offer on the world tick, the HUD note and card, and an emulator pass. It touches the server, the save and the world
ledger at once, which is more than a 0.3.0 first-session release should carry. Build it after 0.3.0 has players, when
we can see whether people come back for the Pilgrims' Way (the nearest existing "optional fight" to compare with).

## Open questions

- Does a win cost the cult influence everywhere, or only where you both preach?
- Should a player's cult ever send a ghost raid (from their real layout)? Not before there are players, and it needs
  its own consent and policy check.
