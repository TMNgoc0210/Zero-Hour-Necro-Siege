# Zero Hour: Necro Siege

A top-down survival shooter game inspired by Call of Duty Zombies, built with Unity 2D.

![Unity](https://img.shields.io/badge/Unity-2D-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-.NET-purple?logo=csharp)
![Platform](https://img.shields.io/badge/Platform-Windows-blue)

## 🎮 Gameplay

Survive endless waves of zombies! Each wave increases in difficulty with more zombies, higher HP, and faster spawn rates. Earn points by killing zombies to buy weapons, perks, and unlock new areas.

## 🕹️ Controls

| Key | Action |
|-----|--------|
| WASD | Move |
| Left Click | Shoot |
| Right Click | Melee |
| R | Reload |
| Q | Switch Weapon |
| E | Interact |

## ⚔️ Weapons

| Weapon | Type | Damage | Price |
|--------|------|--------|-------|
| Colt M1911 | Semi-Auto | 50 | Starter |
| AK47 | Automatic | 150 | 1,500 |
| DV-860 | Burst (3x) | 125×3 | 1,250 |
| Chauchat LMG | Automatic | 200 | 1,000 |
| Mossberg 590 | Shotgun (5x) | 75×5 | 1,250 |

## 🧪 Perks

| Perk | Cost | Effect |
|------|------|--------|
| Juggernog | 2,500 | +100 Max HP |
| Speed Cola | 3,000 | 2x Reload Speed |
| Double Tap | 2,000 | 2.5x Damage |
| Stamin-Up | 3,000 | +25% Move Speed |

## 🛠️ Tech Stack

- **Engine:** Unity 2D (Universal Render Pipeline)
- **Language:** C#
- **Art:** Aseprite (Pixel Art)
- **Libraries:** DOTween, NavMeshPlus, TextMesh Pro, Cinemachine

## 📁 Project Structure

```
Assets/
├── Scripts/
│   ├── PlayerScripts/    # Player controls, shooting, inventory
│   ├── ZombieScripts/    # AI, wave management, spawning
│   ├── Interactables/    # Doors, weapon buys, perk machines
│   └── ScriptableObjects/# Weapon & perk data
├── Prefabs/              # Game objects
├── Sprites/              # Pixel art assets
└── Scenes/               # Game scenes
```

## 🎯 Features

- Infinite wave survival system
- 5 unique weapons with different mechanics
- 4 perk upgrades
- Auto-healing system
- Dynamic difficulty scaling
- Save/Load high scores

## 📊 Game Balance

**Zombie HP Formula:**
- Wave 1-9: `HP = 150 + (wave - 1) × 100`
- Wave 10+: `HP = 950 × 1.1^(wave - 9)`

**Zombies per Wave:**
- `N = 0.000058w³ + 0.074w² + 0.72w + 6`

## 🚀 Getting Started

1. Clone the repository
2. Open project in Unity 2021.3 LTS or later
3. Open `Assets/Scenes/MainMenu.unity`
4. Press Play

## 📝 License

This project is for educational purposes.

---

*Made with ❤️ and Unity*
