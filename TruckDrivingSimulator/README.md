# Ultimate Truck Driving Simulator — Unity 6 (URP)

Starter project with real `WheelCollider` truck physics, cameras, missions, fuel, damage, traffic, weather, audio, and UI. Structured for **Windows** and **WebGL** builds.

## Folder structure
```
TruckDrivingSimulator/
├── Assets/
│   ├── Scenes/          MainMenu, GameScene, Garage
│   ├── Scripts/
│   │   ├── Truck/       TruckController.cs, FuelSystem.cs, TruckDamage.cs
│   │   ├── Camera/      CameraController.cs
│   │   ├── Traffic/     TrafficVehicle.cs, TrafficSpawner.cs
│   │   ├── Missions/    MissionData.cs, MissionManager.cs, MissionCatalog.cs
│   │   ├── Environment/ WeatherController.cs
│   │   ├── Audio/       AudioManager.cs
│   │   ├── UI/          DashboardUI.cs, MainMenuUI.cs
│   │   └── GameManager.cs
│   ├── Models/          Trucks/, Roads/, Buildings/, Environment/
│   ├── Materials/  Textures/  Audio/  Prefabs/  UI/
└── ProjectSettings/
```

## 1. Create the Unity project
1. Install **Unity Hub** and **Unity 6**.
2. New Project → **Universal 3D (URP)** → name `TruckDrivingSimulator`.
3. Copy the `Assets/Scripts` folder into your project's `Assets/` folder.
4. **Edit → Project Settings → Player → Active Input Handling: Both** (or *Input Manager (Old)*) — required because these scripts use `UnityEngine.Input`.

## 2. Build the truck hierarchy
Create an empty GameObject `Truck` at road level:
- Add **Rigidbody** (mass 8000, interpolated, drag 0.05, angular drag 0.3).
- Add a child **TruckBody** cube/mesh + cabin + trailer + cargo box, and a **BoxCollider** on the body.
- Add 4 (or 6/8) child GameObjects for wheels, each with a **WheelCollider**:
  - `Radius = 0.55`, `Suspension Distance = 0.25`, `Suspension Spring = 35000` (target position 0.5, damping 4500), `Forward/Sideways Friction Stiffness = 1.5 / 1.2`.
  - Position front wheels near the cabin axle, rear wheels under the trailer/cargo axle.
- Add `TruckController`, `FuelSystem`, and `TruckDamage` to `Truck`:
  - `driveWheels`: all rear wheels
  - `steerWheels`: front wheels
  - `allWheels`: every wheel
  - `wheelVisuals`: matching wheel mesh Transforms
  - Starting physics values: motor 5000 Nm, brake 8000 Nm, steer 30°, max speed 100 km/h.
- Add `AudioManager` to `Truck` and assign engine loop + horn clips (optional).

## 3. Cameras
- Add `CameraController` to `Truck` (or a Manager object):
  - `truck` = Truck transform
  - `gameCamera` = Main Camera
  - `cabinSeat` = empty Transform placed at driver's eye position inside the cabin.
- Key **C** toggles third-person / first-person.

## 4. Missions, fuel & damage
- Add `MissionManager` and `GameManager` to a `GameManager` GameObject; wire all references.
- Right-click `MissionManager` → **Load Default Missions** (from `MissionCatalog.cs`), or fill the array manually.
- Create an empty GameObject for the delivery zone and assign it to `MissionManager.destinationPoint`.
- Add a trigger collider tagged `FuelStation` at a gas station to enable automatic refueling (**F** also refills for testing).

## 5. UI (Unity Canvas)
- Create Canvas → Panels for Main Menu and Dashboard.
- Add `MainMenuUI` and `DashboardUI`, then drag your `UnityEngine.UI.Text` elements into their fields.
- Buttons call `MainMenuUI.PlayGame`, `NextTruckColor`, `ShowMissions`, `CycleWeather`, `RestartScene`, `ExitGame`.

## 6. Environment, traffic & weather
- Build the road, markings, terrain, trees, buildings, signs, fuel station.
- Assign **Road** / **Ground** tags to road/terrain colliders so small bumps don't cause damage.
- Create simple car/bus prefabs with `TrafficVehicle`, then assign them to `TrafficSpawner.trafficPrefabs`.
- Add a rain `ParticleSystem` and headlight `Light` components to `WeatherController`.

## 7. Controls
| Key | Action |
|---|---|
| W / ↑ | Accelerate |
| S / ↓ | Brake / Reverse |
| A D / ← → | Steer |
| Space | Handbrake |
| C | Camera (3rd / 1st person) |
| R | Reset truck |
| E | Engine on/off |
| F | Refuel (dev helper) |
| T | Cycle weather (Sunny / Rain / Foggy) |
| H | Horn |
| Esc | Pause / Resume |

## 8. Build settings (Windows + WebGL)
**File → Build Profiles**:
- **Windows**: add `MainMenu`, `GameScene`, `Garage`; set resolution/graphics; Build → `.exe`.
- **WebGL**: switch platform to WebGL; set Compression Format = Brotli or Disabled for local testing; keep traffic counts low (`maxVehicles <= 10`) and textures compressed so the page loads quickly. A WebGL build can be uploaded to ` rezvynakib.github.io/unity-truck/` and linked from your portfolio.

Note: `Application.Quit()` is automatically disabled on WebGL; `MainMenuUI.ExitGame()` shows a message instead.

## 9. Suggested build order (from your 60-day roadmap)
1. Road + terrain + skybox (Days 1–10)
2. Truck model + WheelColliders + TruckController (Days 11–25)
3. Cameras + dashboard (Days 26–30)
4. Traffic + collisions (Days 36–40)
5. Missions + fuel + damage (Days 41–45)
6. Audio + weather + menu/garage (Days 46–55)
7. Test, optimize, build for Windows and WebGL (Days 56–60)
