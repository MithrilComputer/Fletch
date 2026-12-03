# Architecture Overview

Fletch is a modular, component based game engine with scene subsystem management, backend abstractions, and dependency injection.

This is a lot to take in so here is the breakdown.

These systems can be divided into three primary architectural categories: Core Systems, Backends, and the Runtime. 
Systems are also organized by their functional responsibility, such as rendering, physics, audio, and input. 
Shared foundation types, asset management, and application hosting support these categories.

## Core Systems
The core systems define the functionality and behavior of Fletch independently of the external libraries used to implement it. 
`Fletch.Engine` provides the foundations of game development within Fletch, including scenes, scene objects, components, transformations, and subsystem management. 
Functionality specific to rendering, physics, audio, and input is organized into separate projects.

| Project | Responsibility |
| --- | --- |
| `Fletch.Engine` | Scenes, object hierarchies, components, scripting, and subsystem management. |
| `Fletch.Rendering` | Cameras, rendering components, rendering systems, and rendering abstractions. |
| `Fletch.Physics` | Rigid bodies, colliders, physics simulation management, and collision handling. |
| `Fletch.Audio` | Audio components, sound playback, listener management, and audio abstractions. |
| `Fletch.Input` | Backend-independent input interfaces and services. |

These projects define both engine level behavior and the contracts that define how the backends should work.

### Shared Foundation

`Fletch.Core` provides common types used throughout the engine, including mathematical types, colors, timing information, lifecycle interfaces, logging interfaces, and engine configuration.

Unlike the functional systems, this project is not responsible for executing game behavior. It provides shared building blocks and has no project or package references of its own.

## Backends

Backends are concrete implementations of the functionality defined by the engine's abstractions. 
They are responsible for interacting with the engine's external libraries.

For example, the physics systems talks to `IPhysicsBackend` rather then calling Box2D directly. 
The Box2D implementation has the job of translating the requested engine operations into Box2D operations.

The current backend implementations are:

| Functional Area | Implementation |
| --- | --- |
| Rendering | `Fletch.Rendering.MonoGame` |
| Physics | `Fletch.Physics.Box2D` |
| Audio | `Fletch.Audio.Silk.NET.OpenAL` |
| Input | `Fletch.Input.MonoGame` |
| Platform Hosting | `Fletch.Platform.MonoGame` |

The backend implementation depends of the engine defined contracts, rather then the core system depending on a particular backend implementation.

```mermaid
flowchart TD
    P[PhysicsSystem] --> I[IPhysicsBackend]
    B[Box2DPhysicsBackend] -. implements .-> I
    B --> L[Box2D]
```
This is intended to allow alternative backend implementations to be introduced while minimizing changes to game code and core systems. 
Backend composition currently takes place at application startup. backends are not dynamically switched during execution.

## Runtime and Application Hosting

The runtime is responsible for coordinating the execution of the engine. It brings together systems that would otherwise operate independently.

Application hosting is closely related to the runtime, but serves a different purpose. 
Hosting provides the application entry point, platform integration, service configuration, and the context through which a game accesses engine services.

| Project | Responsibility |
| --- | --- |
| `Fletch.Application` | Public application entry point and platform launcher selection. |
| `Fletch.Hosting` | Game interfaces, game context, and application-facing services. |
| `Fletch.Platform` | Platform context, window, path, and application lifetime abstractions. |
| `Fletch.Platform.MonoGame` | Concrete platform host, game loop, and default service configuration. |
| `Fletch.Runtime` | Runtime execution, scene composition, and coordination between functional systems. |

Applications are started through `FletchApplication.Run<TGame>()`. 
The selected platform launcher configures the required services and starts the platform host. The host then initializes the runtime and drives its various Update methods.

The runtime forwards these operations to the active scene, which in turn executes its registered subsystems.

The runtime also contains functionality that spans multiple areas, such as the `PhysicsInterpolator` for example. 
The `PhysicsInterpolator` uses the physics simulation poses to prepare interpolated rendering poses. 
It resides in the runtime rather then the rendering or physics project, allowing for those functional projects to remain independent of one another.

## Scene and Component Architecture

Scenes form the primary unit of game organization and scene level execution in Fletch. 
A scene contains SceneObjects and owns a `SubSystemManager` responsible for managing its subsystems.

There are two types of Scene Objects:

- **GameObject:** Represents an object in world space and uses a `Transform`.
- **UIObject:** Represents an object in screen space and uses a `RectTransform`.

Both derive from `SceneObject` and hold their own collections of compatible components. 
Components provide the data and behavior associated with an object, while subsystems manage functionality across multiple objects within a scene.

```mermaid
flowchart TD
    S[Scene] --> O[Scene Objects]
    S --> M[SubSystemManager]
    O --> G[GameObject]
    O --> U[UIObject]
    G --> T[Transform]
    G --> C[GameObject Components]
    U --> R[RectTransform]
    U --> UC[UI Components]
    M --> SS[Scene Subsystems]
```

Fletch uses an object and component architecture rather than an entity component system ECS architecture (Oh sooo slow, said everyone on Reddit). 
Components are directly attached to the GameObjects and SceneObjects. Subsystems process the components relevant to their responsibilities.

### Subsystem Management
When a scene is created through the scene factory, its default subsystems are created and attached to the scene. 
Each subsystem can register callbacks for the changes to particular component types.

For example, the world rendering system registers for changes to sprite and world text rendering components. 
When one of these components is added or removed, the scene notifies the rendering system, allowing it to maintain its own collection of relevant components without searching every object each frame.

Subsystems participate in execution by implementing lifecycle interfaces such as `IUpdateable`, `IFixedUpdateable`, and `IRenderable`.
The subsystem manager executes them according to their registered execution phase and order.

Although subsystems are associated with individual scenes, they may depend on shared application level services, such as the backend implementations.
Not all engine functionality is owned by a scene. Input, for example, is updated by the runtime before the active scene's variable update.

## Dependency Injection

Fletch provides dependency injection to supply systems, components, and application services with their required dependencies.

The default service configuration is assembled by the platform bootstrapper. 
This is where concrete backend implementation are associated with their abstractions and where runtime, factories, and shared services are registered.

Subsystem and component factories use the service provider to construct the instances with the dependencies they require. 
Game developers may also register their own services when starting a Fletch application.

This allows for a system to depend on a contact, such as `IPhysicsBackend` without being responsible for selecting or constructing its implementation.

## Asset and Resource Management

Asset loading and backend resource creation are separate responsibilities.

`Fletch.Assets` contains asset providers and decoding functionality for textures, fonts, and audio. These providers load external assets and return by Fletch's various data formats.

Backend implementations can then use this data to create resources suitable for their underlying libraries. For example, the texture asset provider decodes an image in to `TextureData`,
witch the Monogame texture factory uses to construct a backend texture exposed through `ITexture`.

```mermaid
flowchart LR
    A[Image file] --> P[Texture asset provider]
    P --> D[TextureData]
    D --> F[Backend texture factory]
    F --> T[ITexture]
```

This allows for decoding to remain independent of the rendering backend. 
Resource factories are not allowed to cache the resources they create, this is a job strictly for the backends that are doing the loading.

## How It All Fits Together

The following diagram shows the main execution paths within Fletch. It is a conceptual overview, not quite a complete project dependency graph just yet.

```mermaid
flowchart TD
    G[Game application] --> A[FletchApplication]
    A --> H[Platform host and bootstrapper]
    H --> R[Runtime]
    H -. configures .-> B[Backend implementations]
    R --> S[Active scene]
    R --> I[Input backend]
    S --> O[Scene objects and components]
    S --> M[SubSystemManager]
    M --> C[Functional subsystems]
    C --> K[Backend abstractions]
    B -. implements .-> K
    B --> L[External libraries]
    B --> P[Asset provider contracts]
    AP[Asset providers] -. implements .-> P
```


The central idea behind this architecture is that game objects describe what exists in a scene, 
core systems define how engine functionality is managed, 
backends perform implementation specific operations, and the runtime coordinates execution.

The shared foundation, dependency injection, and asset management support these responsibilities without requiring every functional system to know about the others.
