# Space Invaders Game – Real-Time Game Architecture Project

A fully functional Space Invaders arcade-style game built in **C#** using the **AZUL framework**, showcasing real-time software architecture, object-oriented design principles, and game loop optimization.

## 🎮 Project Overview

This project was developed as part of a software architecture course, demonstrating the application of industry-standard design patterns and modular system architecture in a real-time game environment. The game combines classic Space Invaders gameplay mechanics with sophisticated underlying systems designed for maintainability, scalability, and performance.

## ✨ Features

### Core Gameplay
- **Alien Grid Movement** – Dynamic movement patterns with collision detection
- **Player Controls** – Responsive input handling for smooth gameplay
- **Missile & Bomb Systems** – Projectile mechanics with collision physics
- **UFO Encounters** – Special enemy types with unique behaviors
- **Shield Erosion** – Progressive damage system for player defense
- **Score Tracking** – Dynamic scoring system with achievements
- **Game States** – Comprehensive state management (menu, playing, game over, etc.)
- **Animation & Sound Effects** – Immersive audio-visual experience
- **Collision Detection** – Robust physics-based collision system

## 🏗️ Architecture & Design Patterns

This project implements 12+ industry-standard design patterns for robust architecture:

| Pattern | Purpose |
|---------|---------|
| **Singleton** | Centralized resource management (Sound, Font, Input managers) |
| **Factory** | Object creation and sprite instantiation |
| **Observer** | Event-driven system for game state changes |
| **State** | Game state transitions and behavior management |
| **Strategy** | Flexible AI and collision handling strategies |
| **Command** | Input buffering and action queuing |
| **Visitor** | Collision detection and resolution logic |
| **Composite** | Game object hierarchies and entity management |
| **Flyweight** | Efficient sprite and animation memory usage |
| **Iterator** | Entity traversal and batch processing |
| **Proxy** | Lazy resource loading and initialization |
| **Null Object** | Default behavior for optional components |
| **Object Pooling** | Performance optimization for frequent allocations |

## 🛠️ Modular Systems

### Core Systems
- **Input Manager** – Centralized input handling and command processing
- **Sprite/Animation System** – Resource management for graphics and animations
- **Collision System** – Detection and resolution with spatial optimization
- **Sound System** – Audio management with pooling and playback control
- **Font System** – Text rendering and UI typography
- **Game Cycling System** – Main game loop and frame management

## 🔧 Technical Stack

- **Language:** C#
- **Framework:** AZUL Game Engine
- **Architecture:** Object-Oriented Design (OOD)
- **Development Approach:** Iterative development with version control (Perforce)
- **Performance Focus:** Real-time optimization and efficient game loops

## 📋 Project Structure

```
SpaceInvaders/
├── SpaceInvaders.sln          # Visual Studio solution file
├── SpaceInvaders/              # Main game source code
├── Final Project - 2025.pdf   # Project specification and requirements
├── Final_Document.pdf          # Comprehensive architecture documentation
├── CleanMe.Bat                 # Build cleanup utility
└── README.md                   # This file
```

## 🚀 Getting Started

### Prerequisites
- Visual Studio 2019 or later
- .NET Framework (as required by AZUL)
- AZUL Framework installed and configured

### Build Instructions

1. **Clone the repository:**
   ```bash
   git clone https://github.com/apurvchokshi/Space_Invaders.git
   cd Space_Invaders
   ```

2. **Open the solution:**
   ```bash
   # Using Visual Studio
   start SpaceInvaders.sln
   
   # Or from command line
   ```

3. **Build the project:**
   - In Visual Studio: `Build > Build Solution` (Ctrl+Shift+B)
   - Or use the batch file for cleanup:
     ```bash
     CleanMe.Bat
     ```

4. **Run the game:**
   - Press `F5` in Visual Studio to run with debugging
   - Or build and run the executable directly

### Controls
- **Arrow Keys** – Move player ship left/right
- **Spacebar** – Fire missiles
- **ESC** – Quit game

## 📚 Documentation

Comprehensive documentation is included in the project:
- **Final Project - 2025.pdf** – Project specifications and gameplay requirements
- **Final_Document.pdf** – Detailed architecture, design patterns, and implementation notes

## 🎓 Learning Outcomes

This project demonstrates proficiency in:
- Real-time game loop design and optimization
- Object-oriented programming principles
- Design pattern implementation and application
- Modular system architecture
- Game physics and collision detection
- Performance optimization techniques
- Version control and collaborative development

## 🔍 Key Highlights

✅ **Production-Quality Code** – Maintainable, scalable, and well-documented  
✅ **Pattern Mastery** – Practical application of 12+ design patterns  
✅ **Performance Optimized** – Object pooling and efficient game loop  
✅ **Modular Architecture** – Independent, testable system components  
✅ **Real-Time Constraints** – Meets strict performance requirements for smooth gameplay  

## 📄 License

This project was created as part of a software architecture course. Please refer to the course guidelines for usage and distribution.

## 👨‍💻 Author

**Apurv Chokshi**  
GitHub: [@apurvchokshi](https://github.com/apurvchokshi)

## 📞 Contact & Support

For questions or more information about this project, feel free to reach out or check the detailed documentation in the repository.

---

**Built with:** C# • AZUL Framework • Software Architecture Principles
