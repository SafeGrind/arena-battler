# Arena Battler

A turn-based 1v1 arena game for Windows, written in C# with WPF. Pick a fighter (or design your own), then take turns against an AI opponent choosing to **attack**, **block**, or spend stamina on a **special ability**. First to 0 HP loses.

Made for the Programming III course at John Abbott College (Fall 2025), in a team of two with Jinseo Woo. I designed the game and wrote most of the code.

![Screen flow](docs/screen-design.png)

## Why I made it

The course project asked for an object-oriented application built around classes, inheritance and interfaces. I chose a turn-based battler because combat systems map naturally onto OOP: every fighter shares the same stats and actions, but each one has a different special ability. It also let me practise game design: balancing stats, costs and risk so that every choice in a turn matters.

## Who it's for

Players who like quick, tactical turn-based fights, the kind of combat found in RPGs, condensed into a few minutes. For other students, it's a compact example of using interfaces and inheritance to keep game logic extensible.

## How it plays

- **Five fighters**, each with a unique ability that costs stamina:

  | Fighter | Ability | Effect | Cost |
  |---|---|---|---|
  | Warrior | Berserk | Doubles attack but drops defense to 0 for the rest of the fight | 3 |
  | Mage | Magic Missiles | Attacks twice in one turn | 4 |
  | Archer | Piercing Shot | Hits for full attack, ignoring the enemy's defense | 4 |
  | Saint | Healing Hand | Restores 20 HP | 5 |
  | Tank | Shield Bash | Deals damage equal to 2× defense | 3 |

- **Each turn** you choose one action. Attacking deals `attack − enemy defense` (minimum 1), with a chance to **crit for double damage**. Blocking halves the next hit you take. Attacking and blocking both build **stamina** (max 6), which abilities spend.
- **AI opponent**: picks a random action each turn, but never tries an ability it can't afford.
- **Character creator**: design your own fighter by choosing a name, attack, defense, crit chance and ability, within a **50-point stat budget** so custom fighters stay balanced. Input is validated with clear rules on screen.
- **Persistent roster and record**: custom fighters are saved to a file, can be deleted, and your wins and losses are shown on the main menu.

## Design

![UML diagram](docs/uml-diagram.png)

- **`Character`**: stats, HP, stamina and core actions (attack, block, take damage), with validation in every property setter.
- **`AiCharacter`** inherits from `Character` and adds the AI's decision making.
- **`IAbility`**: every special ability implements one interface (`Name`, `Description`, `StaminaCost`, `Use`). Adding a new ability means adding one class, without touching the battle code.
- **`CharacterStorage`** loads and saves the roster from `Characters.txt`.
- **`Player`** (static) holds the selected fighter and the win/loss record across windows.

## Tech

C# · .NET 8 · WPF (XAML) · OOP (inheritance, interfaces, encapsulation) · file I/O

## Running it

Requires Windows and the .NET 8 SDK.

1. Open `Project/Project.sln` in Visual Studio 2022 and press **F5**, or
2. From the `Project` folder run `dotnet run`.

Go to **Characters** to pick a fighter first, then press **Play**.

## What I'd improve next

- Show which action the AI chose each turn, and display ability costs on the buttons.
- Resolve both players' actions at the same time instead of player-first, so blocking is a real read on the opponent.
- Keep the five original fighters from being deleted.
- Switch screens inside one window instead of opening new windows.
- Give the AI a smarter strategy, e.g. blocking when low on HP or saving stamina for its ability.
