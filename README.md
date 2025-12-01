# Lawn Care Simulator

A scientifically accurate, 3D lawn care simulation game built in Unity. This project features realistic grass growth modeling, soil chemistry simulation, and a unique "Time-Lapse" mechanic that allows players to visualize long-term effects of their care.

## 🌿 Project Overview

**Lawn Care Simulator** aims to provide a relaxing yet educational experience where players manage lawns using real-world turfgrass science.

### Key Features
*   **Scientific Growth Model:** Grass growth is simulated based on temperature, water, light, nutrients (N-P-K), and soil health.
*   **Hybrid Time-Lapse System:** Visualize weeks of growth in seconds. Combines real-time fast-forwarding with background keyframe simulation for smooth long-duration time-lapses.
*   **Dynamic Environment:** Real-time weather systems, sun position, and seasonal changes affecting plant life.
*   **Detailed Customization:** Manage different grass species (Kentucky Bluegrass, Bermuda, etc.) and battle weeds like Crabgrass.

## 📁 Project Structure

*   **`LawnCareSimulator/`**: The main Unity project folder.
    *   `Assets/_Project/Scripts/`: Core source code.
        *   `Core/`: Game loop, Time system, Save system.
        *   `Simulation/`: Biological simulation (Growth, Soil, Weather).
        *   `Rendering/`: Custom GPU instanced grass rendering.
        *   `UI/`: Game HUD and interfaces.
*   **`docs/`** (or root markdown files): Technical design documents and planning resources.

## 🚀 Getting Started

1.  **Prerequisites:** Unity 2022.3 LTS or later.
2.  **Installation:**
    *   Clone this repository.
    *   Open `LawnCareSimulator` folder in Unity Hub.
3.  **Controls:**
    *   Standard WASD / Mouse navigation (prototype).
    *   UI buttons for tools and time-lapse control.

## 🛠️ Technical Details

*   **Engine:** Unity (Universal Render Pipeline)
*   **Architecture:** ECS-lite system structure.
*   **Performance:** optimized with GPU Instancing for grass blades and multithreaded simulation loops.

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
