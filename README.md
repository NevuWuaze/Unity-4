# Rewrite Gamble - Vertical Slice

A narrative RPG vertical slice featuring an Undertale-inspired battle system with a Live2D VTuber antagonist in a casino setting.

## 🎮 Project Overview

**Rewrite Gamble** is a pixel art narrative RPG where battles mix rhythm, choices, and psychological warfare. This vertical slice demonstrates the core battle mechanics with Evelyn, the charismatic casino owner and main antagonist.

### Key Features Implemented

- **🧠 Mental Health Combat System**: Instead of traditional HP, both player and boss use "Mental Health" bars
- **🎰 Casino-Themed Battle Interface**: Battle menu disguised as gambling options (Play, Fold, Double Down, Luck)
- **🎭 Live2D Integration**: Dynamic VTuber expressions that change based on battle state
- **🎵 Music Synchronization**: Beat-based attack patterns and rhythm mechanics
- **📊 Three-Phase Boss Battle**: Progressive difficulty with changing behaviors
- **🎯 Multiple Endings**: Player choices lead to different narrative outcomes

## 🛠️ Technical Requirements

### Software Needed
- **Unity 2021.3+** (LTS recommended)
- **Live2D Cubism SDK for Unity** (Latest version)
- **Visual Studio** or **Visual Studio Code** with C# support

### Assets Needed
- **Live2D Model**: Evelyn character model (Cubism format)
- **Pixel Art Sprites**: Dice, cards, UI elements
- **Audio Files**: Battle music, sound effects
- **Particle Effects**: Smoke, glow, impact effects

## 📁 Project Structure

```
RewriteGamble_VerticalSlice/
├── Assets/
│   ├── Scripts/           # Core game scripts
│   │   ├── BattleManager.cs      # Main battle logic
│   │   ├── EvelynBoss.cs         # Boss behavior and attacks
│   │   ├── MusicSync.cs          # Beat synchronization
│   │   ├── BattleUI.cs           # Casino-themed UI
│   │   └── Live2DManager.cs      # Live2D integration
│   ├── Prefabs/          # Reusable game objects
│   │   ├── DiceProjectile.prefab
│   │   └── CardProjectile.prefab
│   ├── UI/               # UI elements
│   │   └── BattleCanvas.prefab
│   ├── Scenes/           # Unity scenes
│   │   └── BattleScene.unity
│   ├── Live2D/           # Live2D model files
│   ├── Sprites/          # Pixel art assets
│   └── Audio/            # Music and SFX
└── README.md
```

## 🚀 Setup Instructions

### 1. Unity Project Setup
1. Open Unity Hub
2. Click "Add" and select the `RewriteGamble_VerticalSlice` folder
3. Wait for Unity to import all assets

### 2. Live2D Cubism SDK Installation
1. Download Live2D Cubism SDK from [Live2D Website](https://www.live2d.com/en/download/cubism-sdk/)
2. Import the Unity package into your project:
   - Go to `Assets > Import Package > Custom Package`
   - Select the downloaded Cubism SDK .unitypackage file
   - Click "Import"

### 3. Asset Integration
1. **Live2D Model Setup**:
   - Place Evelyn's Live2D model files in `Assets/Live2D/`
   - Create a prefab for the Live2D model
   - Assign it to the `EvelynBoss` GameObject in the scene

2. **Sprites Setup**:
   - Add dice and card sprites to `Assets/Sprites/`
   - Update the projectile prefabs with actual sprite references

3. **Audio Setup**:
   - Add battle music to `Assets/Audio/`
   - Configure the `MusicSync` component with your audio files

### 4. Scene Configuration
1. Open `Assets/Scenes/BattleScene.unity`
2. Set up the following GameObjects:
   - **BattleManager**: Main battle controller
   - **EvelynBoss**: Boss character with Live2D model
   - **MusicSync**: Audio and beat synchronization
   - **BattleCanvas**: UI canvas with casino interface

## 🎮 How to Play

### Battle Mechanics
- **Mental Health**: Both you and Evelyn start with 80 Mental Health points
- **Victory Condition**: Reduce Evelyn's Mental Health to 0 before yours reaches 0
- **Player Actions**:
  - **♠ Play**: Basic attack (15 damage)
  - **♥ Fold**: Defense stance (reduces incoming damage)
  - **♦ Double Down**: Risky attack (25 damage, but you become vulnerable)
  - **♣ Luck**: Random healing (dice roll determines heal amount)

### Boss Phases
1. **Phase 1 (80-60 Mental Health)**: Elegant, controlled attacks
2. **Phase 2 (60-30 Mental Health)**: More complex patterns, anxious behavior
3. **Phase 3 (30-0 Mental Health)**: Chaotic attacks, desperate expressions

### Evelyn's Expressions
- **Calm**: Confident and in control
- **Anxious**: Nervous and uncertain
- **Desperate**: Angry and losing control
- **Broken**: Defeated and emotionally shattered

## 🎯 Battle Strategy Tips

1. **Pattern Recognition**: Learn Evelyn's attack patterns in each phase
2. **Risk Management**: Use Double Down strategically when you have health to spare
3. **Defensive Play**: Fold when you need to recover or predict heavy attacks
4. **Luck Timing**: Save Luck for when you really need healing
5. **Mental Warfare**: Your attacks don't just deal damage - they break Evelyn's composure

## 🔧 Customization

### Adding New Attacks
1. Open `EvelynBoss.cs`
2. Add new attack methods following the existing pattern
3. Add attack names to the appropriate phase list in `InitializeAttackPatterns()`

### Modifying Battle Balance
- **Health Values**: Adjust `maxMentalHealth` in `BattleManager.cs`
- **Damage Values**: Modify damage numbers in attack methods
- **Phase Thresholds**: Change values in `CheckPhaseTransition()`

### Live2D Integration
- **New Expressions**: Add to `ExpressionState` enum in `EvelynBoss.cs`
- **Expression Parameters**: Modify `SetCalmExpression()`, `SetAnxiousExpression()`, etc.
- **Special Animations**: Add new methods in `TriggerSpecialAnimation()`

## 🎵 Music Integration

### Beat Synchronization
- Set your music's BPM in `MusicSync.cs`
- Use `OnBeat`, `OnHalfBeat`, `OnQuarterBeat` events for timing
- Create rhythm-based attack patterns with `SynchronizedAttack()`

### Audio Setup
1. Add your battle music to an AudioSource component
2. Assign it to the `MusicSync` GameObject
3. Configure beat timing based on your music's BPM

## 🐛 Troubleshooting

### Common Issues
1. **Live2D Model Not Loading**: Ensure Cubism SDK is properly imported
2. **Attacks Not Working**: Check that projectile prefabs have proper colliders
3. **UI Not Showing**: Verify Canvas setup and EventSystem presence
4. **Music Not Syncing**: Adjust BPM value in MusicSync.cs

### Performance Tips
- Optimize Live2D model parameters for better performance
- Use object pooling for projectiles
- Consider LOD for complex particle effects

## 📈 Next Steps for Full Game

### Phase 2 Features
- Multiple boss fights with different antagonists
- Expanded narrative with branching storylines
- More complex rhythm mechanics
- Additional casino mini-games

### Technical Improvements
- Save/load system for player progress
- Achievement system
- Controller support
- Localization support

## 🤝 Contributing

This vertical slice demonstrates the core mechanics of Rewrite Gamble. To contribute:

1. Fork the project
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📄 License

This project is created for demonstration purposes. Please respect the intellectual property of all assets used.

## 🎨 Credits

- **Game Design**: Based on the Rewrite Gamble concept by the original creator
- **Technical Implementation**: Unity development with Live2D integration
- **Assets**: Placeholder assets - replace with your own pixel art and Live2D models

---

**Ready to experience the psychological warfare of Rewrite Gamble? Open the project in Unity and dive into the casino of broken minds!**

🎰 *Welcome to The Plot House... let's see how long your sanity lasts.* 🎰
# Unity-4
