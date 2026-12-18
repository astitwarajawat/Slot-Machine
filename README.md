# Slot Machine

A 3-reel slot machine made in Unity 6 for the slot game assignment.

**Play:** https://astitwarajawat.github.io/Slot-Machine/Build/WebGL/

## Game Overview

You start with 1000 coins. Pick a bet, hit SPIN (or pull the lever / press Space) and the reels stop one by one.
Match all 3 symbols on the payline to win.

| Symbol | 3 in a row pays |
|---|---|
| 7 (Wild) | 50x bet |
| BAR | 13x bet |
| Bell | 7x bet |
| Cherry | 3x bet |
| Star (Bonus) | 20x bet + 5 free spins |

There's a home screen with Play, Settings (music / SFX volume) and Rules, and a Home button in-game.

## Running the WebGL Build

- Online: open the link above.
- Locally: the build is in `Build/WebGL`. It needs a local server, so run `python -m http.server` inside that folder and open `http://localhost:8000`.
- In Unity: open `Assets/Scenes/SlotMachine.unity` and press Play (Unity 6000.6.12f1).

## Bonus Features

- **Wild 7** counts as any normal symbol.
- **3 Stars** give 5 free spins where every win is doubled.
- Lever animation, winning symbols pulse, demo spins on the home screen.
- Out of coins popup to refill and keep playing.
- Sound effects and background music with volume settings.

## Approach

- I kept the game logic (RNG, win check, wallet) in plain C# classes and the visuals in MonoBehaviours.
  The controller only fires events, and the UI, lever and audio listen to them.
- The result is picked when the spin starts, then the reels animate to it, same as a real slot machine.
- Symbols are ScriptableObjects with a weight and payout, so I could balance it from the Inspector.
  I tuned it to around 96% return, with a win about every 6 spins.
- For the reels I recycle a few symbol cells inside a mask so it looks endless, and ease them out
  into the target symbol with a small bounce at the end.

## Folders

`Assets/Scripts`, `Assets/Prefabs`, `Assets/Animations`, `Assets/UI`, `Assets/Sounds`, `Assets/Art`, `Assets/ScriptableObjects`, `Build/WebGL`
