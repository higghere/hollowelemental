# Hollow Knight-style Metroidvania Game

A Unity-based metroidvania game inspired by Hollow Knight, designed for mobile (Play Store) deployment.

## 🎮 Game Features

- **Metroidvania Gameplay**: Interconnected world with ability-gated progression
- **Hollow Knight-inspired Mechanics**:
  - Precise platforming with wall jumping and dashing
  - Melee combat system
  - Progressive ability unlocking
  - Save/load system with progress tracking
- **Mobile-Optimized**: Touch controls with virtual joystick
- **Cross-Platform**: Works on both mobile and desktop

## 🚀 Getting Started

### Prerequisites
- Unity 2022.3 LTS or newer
- Android Build Support module (for Play Store deployment)
- Xcode (for iOS builds, optional)

### Unity Setup

1. **Create New Project**:
   - Open Unity Hub
   - Click "New project"
   - Select "2D Template"
   - Name: `HollowKnightGame`
   - Location: This folder

2. **Import Scripts**:
   - Copy all `.cs` files to `Assets/Scripts/` folder
   - Main scripts:
     - `PlayerController.cs` - Character movement and abilities
     - `GameManager.cs` - Save system and progression
     - `MobileControlsFixed.cs` - Touch controls for mobile

3. **Set up Layers**:
   - Create layer "Ground" (Layer 8)
   - Create layer "Enemy" (Layer 9)

## 📱 Mobile Deployment Setup

### Android Build Configuration

1. **Player Settings**:
   - Go to Edit → Project Settings → Player
   - Set Company Name and Product Name
   - Set Bundle Identifier (e.g., `com.yourname.hollowknightgame`)
   - Set Version and Version Code

2. **Android Settings**:
   - Target API Level: 33 (Android 13) or latest
   - Minimum API Level: 24 (Android 7.0)
   - Scripting Backend: IL2CPP
   - Target Architectures: ARM64

3. **Build Settings**:
   - Go to File → Build Settings
   - Select Android platform
   - Click "Switch Platform"
   - Add current scene to build

### Play Store Preparation

1. **App Icons**: Create icons in multiple sizes (48x48 to 512x512)
2. **Screenshots**: Take screenshots in various device resolutions
3. **Store Listing**: Prepare description, keywords, and promotional materials
4. **APK Signing**: Set up keystore for release builds

## 🎯 Core Systems

### Player Controller
```csharp
// Basic movement
[Header("Movement")]
public float moveSpeed = 8f;
public float jumpForce = 16f;
public float dashForce = 20f;

// Unlockable abilities
public bool canDoubleJump = false;
public bool canWallJump = false;
public bool canDash = false;
```

### Game Manager
```csharp
// Progression tracking
public void UnlockAbility(string abilityName)
public void CollectItem(string itemId)
public void VisitRoom(string roomId)
public void SaveGame()
public void LoadGame()
```

### Mobile Controls
```csharp
// Touch input access
public static float GetHorizontalInput()
public static bool GetJumpInput()
public static bool GetAttackInput()
public static bool GetDashInput()
```

## 🏗️ Development Roadmap

### Phase 1: Core Mechanics ✅
- [x] Player movement and physics
- [x] Basic combat system
- [x] Save/load functionality
- [x] Mobile touch controls

### Phase 2: World Building
- [ ] Tilemap-based level design
- [ ] Room transition system
- [ ] Interconnected world layout
- [ ] Ability-gated progression paths

### Phase 3: Content Creation
- [ ] Enemy AI and variety
- [ ] Boss battles
- [ ] Art and animations
- [ ] Sound effects and music

### Phase 4: Polish & Release
- [ ] UI/UX optimization
- [ ] Performance optimization for mobile
- [ ] Play Store submission
- [ ] Marketing materials

## 🎨 Art Requirements

### Sprites Needed
- Player character (idle, walk, jump, attack, dash)
- Environment tiles (ground, walls, platforms)
- Enemy sprites with animations
- UI elements (buttons, health bar, map)

### Recommended Resolutions
- Player sprite: 64x64 pixels
- Tile sprites: 32x32 pixels
- UI elements: Various sizes for mobile

## ⚙️ Controls

### Desktop
- **Arrow Keys / WASD**: Move
- **Space / W**: Jump
- **Mouse Click / X**: Attack
- **Shift / E**: Dash
- **F5**: Quick Save
- **F9**: Quick Load

### Mobile
- **Virtual Joystick**: Move
- **Jump Button**: Jump
- **Attack Button**: Attack
- **Dash Button**: Dash

## 🛠️ Technical Details

### Performance Optimization
- Use object pooling for bullets and effects
- Optimize sprite atlases
- Implement culling for off-screen objects
- Use Unity's 2D tilemap system for levels

### Mobile-Specific Features
- Auto-save on app pause/background
- Touch-friendly UI scaling
- Performance profiling for smooth 60fps
- Battery optimization

## 📝 Development Notes

### Key Unity Components Used
- **Rigidbody2D**: Physics simulation
- **Tilemap & TilemapRenderer**: Level geometry
- **Animator**: Character animations
- **Canvas**: UI and mobile controls
- **SceneManager**: Level transitions

### Metroidvania Design Principles
1. **Interconnected World**: Areas connect logically
2. **Ability Gating**: New abilities unlock previously inaccessible areas
3. **Progressive Difficulty**: Enemies and challenges scale with player progression
4. **Backtracking Incentive**: Reason to revisit old areas with new abilities

## 🤝 Contributing

1. Follow Unity naming conventions
2. Comment complex mechanics
3. Test on both mobile and desktop
4. Optimize for mobile performance

## 📄 License

This project is for educational purposes. Hollow Knight is a trademark of Team Cherry.

## 🔗 Resources

- [Unity 2D Documentation](https://docs.unity3d.com/Manual/Unity2D.html)
- [Android Developer Console](https://play.google.com/console)
- [Unity Mobile Optimization](https://docs.unity3d.com/Manual/MobileOptimisation.html)
