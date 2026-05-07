# Quiz Master - 2D Casual Trivia Game

A technical showcase of a modular, data-driven 2D trivia game built with **Unity Engine**. This project focuses on clean code principles, efficient UI management, and optimized asset handling.

## 1. Technical Overview
* **Genre:** 2D Casual / Trivia Game.
* **Tech Stack:**
    * **Engine:** Unity 2021.3 (LTS).
    * **Scripting:** C#.
    * **UI System:** Unity UI (uGUI) with **TextMeshPro** for crisp, scalable typography.
* **Art Style:** Custom **Pixel Art** featuring a high-contrast **Neon Aesthetic**.
* **Software Architecture:**
    * **Data-Driven Design:** Leverages **ScriptableObjects** to decouple question data from game logic, allowing for easy content expansion without code modification.
    * **Modular Architecture:** Responsibilities are divided into specialized classes (e.g., `Timer`, `ScoreKeeper`, `Quiz`), ensuring a decoupled and maintainable codebase.

---

## 2. Technical Implementation

### 2.1. ScriptableObjects & Data Management
* **Implementation:** Developed the `QuestionSO` class inheriting from `ScriptableObject` to store question text, an array of answers, and the correct answer index.
* **Outcome:** Enables Game Designers to create hundreds of questions as independent assets within the Inspector. This eliminates hard-coded data, optimizes memory usage, and provides an intuitive workflow for content management.

### 2.2. UI State Management & Workflow
* **Implementation:** Utilizes a centralized `GameManager` to coordinate state transitions between the active gameplay (`QuizCanvas`) and the results screen (`WinScreen`) via `SetActive()` methods.
* **Outcome:** Establishes a robust Game Loop. Centralized state management prevents UI conflicts and ensures a seamless user experience from start to finish.

### 2.3. Scripting Lifecycle & Logic Timing
* **Implementation:** * Uses `Awake()` for **Dependency Injection** (e.g., `FindAnyObjectByType<ScoreKeeper>()`), ensuring all references are initialized before logic execution.
    * Utilizes `Update()` in `Timer.cs` to calculate `fillFraction` based on `Time.deltaTime`.
* **Outcome:** Ensures frame-rate independent timing accuracy. This results in smooth, visually consistent progress bar animations regardless of hardware performance.

### 2.4. Resource Optimization with Prefabs
* **Implementation:** Encapsulated answer buttons into an `AnswerButton` Prefab, pre-configured with UI Image, Button, and TextMeshPro components.
* **Outcome:** Guarantees visual and functional consistency across the application. Global style updates (e.g., changing the Neon color palette) can be executed instantly by modifying a single Prefab asset.

### 2.5. Encapsulation & Scoring Logic
* **Implementation:** The `ScoreKeeper` class encapsulates `correctAnswers` and `questionsSeen` variables, exposing only public methods for updates and score calculations.
* **Outcome:** Protects data integrity by preventing external classes from directly modifying the score, ensuring accurate player performance tracking.

---

## 3. Optimization & Source Control

### 3.1. UI & Graphics Optimization
* **Pixel Art Tiling:** Applied **Sprite Slicing (9-Slice)** to Neon borders and panels. This maintains the integrity of rounded corners and glow effects when scaling UI elements without texture distortion.
* **TextMeshPro (SDF):** Employed **Signed Distance Field (SDF)** fonts to ensure text remains sharp at any resolution while minimizing the draw call overhead typically associated with standard dynamic fonts.

### 3.2. Source Control (Git)
* **Version Control:** Managed the project via **Git** with clear, descriptive commit messages and a **Feature Branching** workflow for new mechanics.
* **Unity YAML Merge:** Configured `.gitignore` and Editor settings to properly handle Unity's binary files, significantly reducing merge conflicts in Scene and Prefab files.

---

## 💡 Highlight Feature: Smart Timer System
> "The project features an intelligent, dual-state Timer (Answering vs. Showing Answer) directly integrated with the UI Fill Amount. This provides players with clear, high-contrast visual feedback on their remaining time."