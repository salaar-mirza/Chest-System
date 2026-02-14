# Chest System

A professional, modular Chest System for Unity built with **Service Locator**, **MVC**, **Command**, and **Observer** patterns. This project demonstrates a scalable architecture where Game Logic is completely decoupled from the UI.

## 📸 Screenshots

<div align="center">
  <!-- Replace these paths with your actual screenshot filenames -->
  <img src="GamePlay/ScreenshotCS1.png" width="19%" alt="Screenshot 1" />
  <img src="GamePlay/ScreenshotCS2.png" width="19%" alt="Screenshot 2" />
  <img src="GamePlay/ScreenshotCS3.png" width="19%" alt="Screenshot 3" />
  <img src="GamePlay/ScreenshotCS4.png" width="19%" alt="Screenshot 4" />
  <img src="GamePlay/ScreenshotCS5.png" width="19%" alt="Screenshot 5" />
</div>

## 🎥 Gameplay Demo

<!-- Click the image below to watch the video -->
<div align="center">
   <a href="https://www.youtube.com/watch?v=rIiTpgUkeIk">
     <img src="https://img.youtube.com/vi/rIiTpgUkeIk/maxresdefault.jpg" width="50%" alt="Gameplay Video" />
   </a>
 </div>

## 🏗️ Architecture (UML)
  <img src="Assets/Documentation/ChestSystemDiagram.png" alt="UML Diagram" />


The system is built on a **Service Locator** architecture (`GameService`) that manages distinct services for Logic, UI, Audio, Currency, and Events.

<!-- Ensure you export your .puml file to a .png and place it here -->

### Key Patterns Used:
*   **Service Locator:** Centralized access point (`GameService`) for `ChestService`, `UIService`, `SoundService`, etc.
*   **MVC (Model-View-Controller):**
    *   **Model:** `ChestScriptableObject` (Data)
    *   **View:** `ChestSlotView` (UI)
    *   **Controller:** `ChestSlotController` (Logic)
*   **Command Pattern:** Encapsulated `InstantUnlockCommand` to support **Undo** functionality.
*   **Observer Pattern:** `EventService` allows decoupled communication between Logic and UI.
*   **Update Manager:** Single update loop in `ChestService` managing all chest timers for performance.

## 🛠️ Tech Stack
*   **Engine:** Unity 2022.3 LTS
*   **Language:** C#
*   **UI:** Unity UI (uGUI) & TextMeshPro
