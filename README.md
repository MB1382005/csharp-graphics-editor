# 🎨 C# Graphics Editor

An interactive 2D graphics application built with C# WinForms as a university Computer Graphics course project.

## 📖 About

This app allows users to draw and manipulate 2D shapes — lines, circles, and Bézier curves — with real-time geometric transformations (translation, rotation, scaling). It also includes a car animation driven by physics curves.

## 🛠️ Tech Stack

- **Language:** C#
- **Framework:** .NET (WinForms)
- **Rendering:** GDI+ with double-buffering
- **IDE:** Visual Studio

## ✨ Features

- **Drawing Tools:** Freehand lines, circles, Bézier curves
- **Transformations:** Translation, rotation, scaling applied to any shape
- **Layered Rendering:** Ordered draw list to control shape stacking
- **Car Animation:** Physics-based car object moving along a curve
- **Scrollable Canvas:** Horizontal scrolling support
- **Help Overlay:** In-app keyboard shortcut guide
- **Shape Management:** Add, select, and transform individual shapes

## 🗂️ Classes

| File | Description |
|------|-------------|
| `Form1.cs` | Main application window and input handling |
| `Line.cs` | Line shape with transformation support |
| `circle.cs` | Circle shape with transformation support |
| `curve.cs` | Bézier curve implementation |
| `Car.cs` | Animated car object |
| `Tran.cs` | 2D affine transformation matrix |
| `TransCurve.cs` | Transformation logic for curves |

## 🚀 Getting Started

### Prerequisites
- Windows OS
- Visual Studio with .NET Framework 4.7.2+

### Build & Run
1. Clone the repository
   ```bash
   git clone https://github.com/MB1382005/csharp-graphics-editor.git
   ```
2. Open in Visual Studio
3. Press **F5** to build and run

## 🎓 Course

University Computer Graphics Course — C# Project
