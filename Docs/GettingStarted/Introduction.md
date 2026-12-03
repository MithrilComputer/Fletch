# Introduction

## What is Fletch?
Fletch is a lightweight, 2D game engine written in C#. 
It is designed to provide a simple and understandable development experience for beginners, while still being flexible enough for advanced developers.

Unlike other engines such as Unity, Unreal, and Godot, Fletch is focused exclusively for 2D game development. This allows for its systems, components, and math to remain relatively simple and understandable.
This keeps out unrelated complexities such as quaternions, 3D raycasting, and separate components for 3D and 2D as a bi-product.

Developers who have used Unity's component based system should find Fletch's concepts to be quite familiar.

## Development Workflow
Fletch is currently has a code first development workflow. GameObjects, SceneObjects, Components, Scenes, and settings are all created and configured through C#.

A graphical editor is planned for the future. However current development efforts are focused on the underlying core systems.

## Core Concepts
Before getting started, it's helpful to understand a few fundamental concepts that is used throughout Fletch.

- **Scenes**: Manage collections of SceneObjects and their associated systems.
- **SceneObjects**: Similar to Unity, every game object in Fletch is a SceneObject. SceneObjects can have Components attached to them to provide functionality.
- **GameObjects**: GameObjects are a type of SceneObject that represent objects in the game world, specifically they represent world space objects.
- **UIObjects**: UIObjects are a type of SceneObject that represent objects in the user interface, specifically they represent screen space objects.
- **Components**: Components are attached to SceneObjects, They provide functionality to the Object. Components can be added, removed, and configured at runtime.
- **Transformations**: Define the position, rotation, and scale of SceneObjects. Transformations are hierarchical, meaning that child objects inherit the transformations of their parent objects.

These concepts will be covered in greater detail in the fundamentals section of the documentation.

## Design Goals
Fletch is designed with the following goals in mind:

- **Simplicity**: Common tasks should be straightforward and easy to understand and implement.
- **Flexibility**: Developers should have access to greater control when needed.
- **Modularity**: Engine systems should have clearly defined responsibilities and be easy to extend or replace.
- **Backend Independence**: The game code and core engine systems should remain independent of underlying backend implementations.

Performance is also an important consideration, provided that improvements do not compromise simplicity or flexibility.

## Prerequisites
To get started with Fletch, you should have a basic understanding of these.
- C# programming
- Classes
- OOP
- Creating and running .NET projects

Previous experience with game development is not required.

## Development status
Fletch is currently under active development. Its API and internal architecture are subject to change.

## Next Steps
Continue to the Installation Guide to set up your development environment and begin using Fletch.
