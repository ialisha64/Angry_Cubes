# 🎮 Angry Cubes - AR Game

An immersive **Augmented Reality mobile game** built with Unity, featuring interactive 3D gameplay, real-world plane detection, and intuitive touch controls.

![Unity](https://img.shields.io/badge/Unity-2021+-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-239120?logo=c-sharp&logoColor=white)
![AR Foundation](https://img.shields.io/badge/AR%20Foundation-Enabled-blue)
![Platform](https://img.shields.io/badge/Platform-iOS%20%7C%20Android-lightgrey)

## 🌟 Features

- **Augmented Reality Gameplay**: Real-world plane detection and AR object placement
- **3D Object Interactions**: Dynamic physics-based interactions with wooden blocks, planks, and structures
- **Custom Physics Engine**: Realistic collision detection and gravity simulation
- **Particle Effects**: Enhanced visual feedback with particle systems
- **Intuitive Touch Controls**: Simple and responsive user interface
- **Cross-Platform**: Supports both iOS and Android devices

## 🎯 About the Game

Angry Cubes is an AR experience that brings physics-based gameplay into your real environment. Place and interact with 3D objects, build structures, and watch them respond to realistic physics in your actual surroundings.

### Key Technologies

- **Unity Engine**: Game development framework
- **C#**: Primary programming language
- **AR Foundation**: Cross-platform AR functionality
- **Universal Render Pipeline (URP)**: Advanced rendering
- **ARMagicBar**: Enhanced AR UI controls

## 🛠️ Tech Stack

| Component | Technology |
|-----------|-----------|
| **Game Engine** | Unity 2021+ |
| **Language** | C# |
| **AR Framework** | AR Foundation |
| **Rendering** | Universal Render Pipeline |
| **Physics** | Unity Physics Engine |
| **Platform** | iOS & Android |

## 📱 System Requirements

### iOS
- iOS 11.0 or later
- ARKit compatible device (iPhone 6S or newer)

### Android
- Android 7.0 (API level 24) or higher
- ARCore compatible device

## 🚀 Getting Started

### Prerequisites

- Unity 2021.3 LTS or later
- Visual Studio or Visual Studio Code
- Xcode (for iOS builds)
- Android SDK (for Android builds)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/ialisha64/Angry_Cubes.git
   cd Angry_Cubes
   ```

2. **Open in Unity**
   - Launch Unity Hub
   - Click "Open" and select the cloned project folder
   - Wait for Unity to import all assets

3. **Configure Build Settings**
   - Go to `File > Build Settings`
   - Select your target platform (iOS or Android)
   - Click "Switch Platform"

4. **Build and Run**
   - For iOS: Connect your device and click "Build and Run"
   - For Android: Enable USB debugging and click "Build and Run"

## 📂 Project Structure

```
Angry_Cubes/
├── Assets/
│   ├── 3D Objects/          # Game objects and prefabs
│   ├── ARMagicBar/          # AR UI components
│   ├── Scripts/             # C# game scripts
│   ├── Materials/           # Textures and materials
│   ├── Scenes/              # Unity scenes
│   └── Settings/            # Project settings
├── Packages/                # Unity packages
├── ProjectSettings/         # Unity project configuration
└── README.md
```

## 🎮 How to Play

1. **Launch the app** on your AR-compatible device
2. **Point your camera** at a flat surface (floor, table, etc.)
3. **Wait for plane detection** - the app will highlight detected surfaces
4. **Tap to place objects** from the AR Magic Bar
5. **Interact** with placed objects using touch gestures
6. **Build and experiment** with physics-based structures

## 🔧 Development

### Key Scripts

- **AR Placement**: Handles object placement in AR space
- **Physics Controller**: Manages realistic physics interactions
- **Touch Handler**: Processes user touch input
- **Object Manager**: Spawns and manages 3D objects

### Adding New Objects

1. Create a new 3D model or prefab
2. Add it to the `3D Objects` folder
3. Configure physics components (Rigidbody, Collider)
4. Register in the ARMagicBar spawn system

## 📊 Performance Optimization

- **Occlusion Culling**: Enabled for better performance
- **LOD System**: Multiple detail levels for objects
- **Texture Compression**: Optimized asset sizes
- **Physics Optimization**: Efficient collision detection

## 🐛 Known Issues

- AR tracking may be affected in low-light conditions
- Complex structures may impact performance on older devices
- Some Android devices may have ARCore compatibility issues

## 🚧 Future Enhancements

- [ ] Multiplayer AR experience
- [ ] More object types and materials
- [ ] Save/load game states
- [ ] Achievement system
- [ ] Sound effects and background music
- [ ] Tutorial mode for new users

## 👤 Author

**Alisha Hassan**
- GitHub: [@ialisha64](https://github.com/ialisha64)
- LinkedIn: [linkedin.com/in/alisha-hassan-650782356](https://www.linkedin.com/in/alisha-hassan-650782356)
- Email: alishahassan512@gmail.com

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- Unity Technologies for the AR Foundation framework
- ARMagicBar for UI components
- DevDunk Studio for shadow receiver assets

---

**⭐ If you found this project interesting, please give it a star!**

Made with ❤️ and Unity
