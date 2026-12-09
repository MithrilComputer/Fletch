# Fletch

<p align="center">
  <img src="Docs/Images/NoBorderAndDropShadow400.png" width="350" alt="Fletch Logo">
</p>

<p align="center">
  A simple yet flexible 2D game engine written in C#.
</p>

![C#](https://img.shields.io/badge/Language-C%23-68217A?style=for-the-badge)
![2D](https://img.shields.io/badge/Engine-2D-0078D7?style=for-the-badge)
![License](https://img.shields.io/github/license/MithrilComputer/Fletch?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-Active_Development-orange?style=for-the-badge)
![Last Commit](https://img.shields.io/github/last-commit/MithrilComputer/Fletch?style=for-the-badge&cacheSeconds=3600)
![Development Time](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fwaka.mithrildesign.net%2Fapi%2Fcompat%2Fshields%2Fv1%2FDrew%2Finterval%3Aany%2Fproject%3AFletch&query=%24.message&label=Development%20Time&color=2F855A&style=for-the-badge&cacheSeconds=3600)

Fletch is a lightweight, purely 2D game engine written in C# (Open Prototype).
The main goal of Fletch is to provide a very simple and understandable engine for beginners, and flexible enough for advanced developers.

The development style at the current stage is very much like a code first Unity2D. I designed it this way so that new devs using Fletch can get started relatively quickly and easily. 
But Keep in mind going forward that the engine is a open prototype, dont expect everything to work or be tested extesively. 
Version 0.2.0 will bring far more stability once its reached as the next milestone update. See the [Development Roadmap](ROADMAP.md) for more info.

The 2D part is the main focus of Fletch, by focusing purely on 2D, the engine can operate in a very simple and understandable way compared to unity's 3D to 2D workflow.
This means no quaternions, weird raycasting, separate components for 3D and 2D, etc. This point was the main inspiration for the creation of Fletch as I found it very frustrating to work with Unity2D.

## Inspiration
In a way, Fletch is inspired by my younger self's goals. I used to make a lot of games with Scratch. 
I loved how bare bones it was, having to learn how trigonometry worked for force calculations, for example. 
I could learn at my own pace and see my progress in real time, but eventually, I wanted more tools to create things.

That led me to learn Unity, which I found quite overwhelming for a long time. Unity has a massive number of features, many of which Id consider unnecessary for basic games, especially in 2D.

Fletch is a compromise between these two experiences. My goal is to provide simplicity and control. You'll need to build your own game specific systems, but Fletch gives you the building blocks to do so

I want people to be able to pick up Fletch, understand how it works, and get started quickly without sacrificing control over what they're building.

In short, the philosophy behind Fletch is simplicity over ease of use.

Also yes, I will be making a GUI for it, later. I know code first things can be scary.

## Showcase

<p align="center">
  <img src="Docs/Images/FletchGameExample1.png" height="250" alt="Example Game">
  <img src="Docs/Images/ParticleSimArt.png" height="250" alt="Particle Simulation">
</p>

<p align="center">
  <i>Example game and simple particle simulation created with Fletch.</i>
</p>

## Features
- Component based Scene Object architecture
- Scene management
- Hierarchical 2D transformations
- Clean separation of Screen and World space Objects
- Resolution independent rendering
- 2D physics, collision detection and physics interpolation
- Spatial audio
- Keyboard, mouse and gamepad input (Multiple gamepads supported)
- Built in Dependency Injection 
- Fixed and variable timestep updates
- Backed-independent engine abstractions

## Design Philosophy
- **Flexibility with Simplicity**: Fletch is designed from the ground up for the best possible mix of flexibility and simplicity that I can achieve, with a simple primary way, and one or more alternative methods that provide more control over the specifics.
- **Modularity**:  Engine systems have clearly defined responsibilities.
- **Backend independence**:  The engine should always be dependent only on its own types, and default .Net types. This means no external dependencies for any of the core systems. This is complimented by flexible layers for ease of backend development and integration.
- **Performance**: This is is a lighter goal but one that will be followed to the best of my ability. The engine should be as fast as possible, but not at the cost of simplicity or flexibility for the development experince.

## Current Primary Backends
- Rendering: MonoGame (Plans to swap to SDL3)
- Platform: MonoGame 
- Physics: Box2D
- Audio: OpenAL, OpenAL Soft, and OpenAL Soft's EFX extension
- Input: SDL2 Through MonoGame

## Getting Started
New to Fletch? Start here [Introduction](Docs/GettingStarted/Introduction.md) to learn about the engine and its core concepts.

A Fletch Application is started through the FletchApplication entry point. This is where the engine is initialized, and the main game loop is started.

    FletchOptions options = new FletchOptions
    {
        Width = 1920,
        Height = 1080,
        Title = "My Game",
        VSync = true,
        FixedUpdatesPerSecond = 60
    };

    FletchApplication.Run<MyGame>(options);

Game developers can also register their own services during application startup using the built in dependency injection container.

## Development Status
Fletch is currently under active development. Its API and internal architecture are subject to change.

Screen space rendering, UI components and expanded developer documentation are currently planned or in development for version 0.2.0.

The Fletch.Sandbox project serves as a rough practical demonstration of the engine's existing capabilities, more will be added as development progresses.

<br>

## AI Disclosure 
Fletch is a human developed, and AI assisted project. AI is primarily use for troubleshooting, generating XML documentation, and discussing ideas.
Around 98% of the codebase is written by me, including some AI suggested changes. While 70% of the XML documentation was generated by AI, I review these before committing them to the codebase.
All AI Code used is personally reviewed, learned, understood, and adapted by yours truly. The AI written code has a comment added nearby to disclose the usage of it. I strongly discourage Vibe Coding, and believe all developers should understand the code they make and take responsibility for it.
AI usage will remain limited to where it has actual benefits to development without costing code quality, maintainability, and understanding.			
