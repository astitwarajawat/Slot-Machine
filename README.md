# Slot Machine

A classic 3-reel slot machine made in Unity, using the art from the assignment pack.

**Play it in the browser:** https://astitwarajawat.github.io/Slot-Machine/Build/WebGL/

![Design reference](Assets/Art/Reference/design-reference.gif)

---

## Game Overview

You start with **1000 coins**. Pick a bet, pull the lever (or press SPIN / Space) and the three reels spin
and stop one by one, left to right. If all three symbols on the red payline match, you win
your bet multiplied by that symbol's payout.

### Screens

- **Home screen** – the machine plays demo spins by itself (lever pulls, reels spin and land).
  From here you can press **PLAY**, open **SETTINGS** or read the **RULES**.
- **Game screen** – coins, bet (with ◀ ▶ arrows), last win, SPIN, RULES and a **HOME** button
  to go back to the menu.
- **Settings** – Music and SFX volume in 10% steps. Saved between sessions.
- **Rules** – every symbol with its payout. It's generated from the symbol data, so it always matches the real numbers.

### Controls

| Action | How |
|---|---|
| Spin | SPIN button, click the lever, or **Space** |
| Change bet | ◀ ▶ arrows (10, 20, 50, 100, 200, 500) |
| Back to menu | HOME button (locked while reels or free spins are running) |

### Paytable

| Symbol | Type | 3 on the payline pays |
|---|---|---|
| 7 | **Wild**, counts as Cherry, Bell or BAR | 50× bet |
| BAR | Regular | 13× bet |
| Bell | Regular | 7× bet |
| Cherry | Regular | 3× bet |
| Star | **Bonus** | 20× bet **+ 5 free spins** |

---

## How to Run the WebGL Build

The build is in [`Build/WebGL`](Build/WebGL).

**Option 1 – Online (easiest)**
Open https://astitwarajawat.github.io/Slot-Machine/Build/WebGL/

**Option 2 – Locally**
Browsers block Unity WebGL builds opened straight from disk (`file://`), so it has to be served
by a small local web server:

```bash
git clone https://github.com/astitwarajawat/Slot-Machine.git
cd Slot-Machine/Build/WebGL
python -m http.server 8000
```

Then open http://localhost:8000 in the browser.

**Option 3 – From the Unity project**
Open the project in **Unity 6000.6.12f1**, open `Assets/Scenes/SlotMachine.unity` and press Play.

> Browsers don't allow sound until you click the page, so the music starts after the first click.

---

## Bonus Features

- **Wild symbol (7)** – substitutes for any regular symbol, so `Bell 7 Bell` pays as three Bells.
  Three 7s is the top prize.
- **Free Spins (Star)** – three Stars pay 20× and give **5 free spins**. Free spins play
  automatically and **every win during them is doubled**. Wild does not count as a Star, so the
  feature stays rare (about 1 in 1000 spins).
- **Lever** – pulls down on every spin and can be clicked to spin.
- **Home screen demo** – the machine spins by itself on the menu, like an arcade attract mode.
- **Win highlight** – the winning symbols pulse and the win amount pops in.
- **Out of coins** – if you can't afford any bet, a popup offers free coins so the game never dead-ends.
- **Sound** – lever pull, spinning loop, reel stop clunk, win / bonus / no-win sounds, click sounds
  and background music, with separate Music and SFX volume.

---

## My Thought Process / Approach

### 1. Keep the game rules separate from the visuals

I split the code into plain C# classes for the rules and MonoBehaviours for what you see:

| Class | Job |
|---|---|
| `SymbolData` (ScriptableObject) | Sprite, type, weight and payout of one symbol. Tuned in the Inspector. |
| `WeightedSymbolPicker` | Picks a random symbol using the weights. |
| `IRandomProvider` / `SystemRandomProvider` | The random number source, behind an interface so it can be swapped. |
| `WinEvaluator` | Checks the payline and works out the payout. |
| `Wallet` | The coin balance. |
| `SlotMachineController` | Runs a spin from start to finish and fires events. |
| `Reel`, `SymbolView` | Reel animation and each symbol cell. |
| `SlotHUD`, `LeverView`, `RulesView`, `ScreenManager`, `AttractMode`, ... | UI, only listening to events. |
| `SlotAudio`, `VolumeSettings` | Sound effects and volume. |

The controller never touches the UI directly. It raises events like `SpinStarted`, `SpinCompleted` and
`BetChanged`, and the UI, lever and audio scripts listen to them. Adding sound or the lever later
didn't need any change to the game logic.

### 2. The result is decided before the reels stop

Like a real slot machine, the result is rolled with the RNG **when the spin starts**. The reels
only show it. Each reel picks its symbol on its own, so every outcome is independent.

### 3. Fair, unpredictable RNG

- I used a private `System.Random` instead of `UnityEngine.Random`, because Unity's one is shared by
  every script and anything else calling it would change the results.
- It's seeded from a `Guid`, so two games started at the same moment don't get the same results.
- Symbols are picked by **weight**. Each symbol gets a range of numbers as big as its weight, so rare
  symbols (like the 7) come up less often.

### 4. Balancing the payouts

I picked the weights and payouts so the game returns about **96% of bets over time**, which is
normal for slot machines.

| Symbol | Chance per reel |
|---|---|
| Cherry | 36% |
| Bell | 26% |
| BAR | 18% |
| 7 (Wild) | 10% |
| Star (Bonus) | 10% |

- About **1 in 6** spins wins something.
- Base game RTP ≈ 93%, plus the free spins feature ≈ **96% total**.

### 5. Smooth reel animation

Each reel is a short strip of symbol cells inside a mask. While spinning:

- The strip moves down. When a cell scrolls out at the bottom, it's moved back to the top with a
  new symbol, so a few images look like an endless reel.
- **Speed up → spin → slow down → bounce.** To stop on the chosen symbol, the reel works out how
  many more cells it will move and puts the target into the queue at the right place, so it lands
  exactly on the payline.
- The slow-down uses an ease-out curve. Its length is worked out so it starts at the same speed
  the reel was spinning at, which means there's no visible jerk when it starts stopping.
- A small bounce at the end makes it feel mechanical.
- Reels stop one by one, left to right.

### 6. Home screen and settings

The home screen uses the same machine as the game. Only the right-hand panel changes (menu or game HUD),
and the reels run demo spins that don't take a bet. Leaving the game is blocked while reels or free
spins are running, so a payout can't be skipped.

---

## Project Structure

```
Assets/
├── Animations/          PopIn.anim (win text and popup pop-in)
├── Art/
│   ├── Backgrounds/     Background gradient
│   ├── Machine/         Machine layers (cabinet, window backing, lever up/down)
│   ├── Reference/       Design reference gif
│   └── Symbols/         Cherry, Bell, BAR, 7, Star
├── Prefabs/             SymbolCell, PaytableRow
├── Scenes/              SlotMachine.unity
├── ScriptableObjects/
│   └── Symbols/         One SymbolData asset per symbol (weight, payout, type)
├── Scripts/
│   ├── Audio/           SlotAudio, VolumeSettings
│   ├── Core/            Controller, RNG, WinEvaluator, Wallet, SpinOutcome
│   ├── Data/            SymbolData
│   ├── Reels/           Reel, SymbolView
│   └── UI/              HUD, lever, popups, rules, screens, attract mode
├── Sounds/              Music and sound effects
└── UI/                  Buttons, popup and panel sprites
Build/
└── WebGL/               Playable WebGL build
```

## Built With

- Unity 6000.6.12f1 (2D URP)
- uGUI + TextMesh Pro
- Input System (Space to spin)
