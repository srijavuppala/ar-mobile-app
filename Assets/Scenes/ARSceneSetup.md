# AR Scene Setup Instructions

## Scene Hierarchy Setup

Create the following hierarchy in your Unity scene:

```
ARScene
├── AR Session
├── AR Session Origin
│   ├── AR Camera
│   ├── AR Manager (Script)
│   ├── Placement Cursor (Script)
│   └── Object Placer (Script)
├── UI Canvas
│   ├── Object Selection Panel
│   │   ├── Previous Button
│   │   ├── Object Name Text
│   │   └── Next Button
│   └── Status Panel
│       ├── Status Text
│       └── Clear Objects Button
└── EventSystem
```

## Component Configuration

### AR Session
- **ARSession (Script)**: Default settings
- **ARSessionOrigin (Script)**: Default settings

### AR Session Origin
- **AR Camera**: Default settings
- **AR Plane Manager (Script)**:
  - Plane Prefab: Assign your plane prefab
  - Requested Detection Mode: Horizontal
- **AR Raycast Manager (Script)**: Default settings
- **AR Manager (Script)**:
  - AR Session: Drag AR Session from hierarchy
  - AR Session Origin: Self-reference
  - AR Plane Manager: Self-reference
  - AR Raycast Manager: Self-reference
  - Plane Prefab: Assign plane prefab
  - Show Planes: True
- **Placement Cursor (Script)**:
  - Cursor Prefab: Assign cursor prefab
  - Cursor Height: 0.01
  - Show Cursor: True
  - AR Raycast Manager: Self-reference
  - AR Plane Manager: Self-reference
- **Object Placer (Script)**:
  - Placeable Objects: Array of prefabs to place
  - Current Object Index: 0
  - Placement Height: 0.01
  - Allow Multiple Placements: True
  - Max Placements: 10
  - AR Raycast Manager: Self-reference
  - Placement Cursor: Self-reference

### UI Canvas
- **Canvas Scaler**: Scale With Screen Size
- **Graphic Raycaster**: Default settings

## Build Settings

1. Go to File > Build Settings
2. Add your AR scene to the build
3. Select your target platform (Android/iOS)
4. Configure Player Settings:
   - Company Name: Your company name
   - Product Name: AR Mobile App
   - Package Name: com.yourname.arapp (Android) or Bundle Identifier (iOS)
   - Minimum API Level: 24 (Android 7.0) or iOS 11.0
   - Target API Level: Latest (Android) or Latest (iOS)

## XR Plugin Management

1. Go to Edit > Project Settings > XR Plug-in Management
2. Enable ARCore (Android) and/or ARKit (iOS)
3. Configure ARCore settings:
   - Depth: Optional
   - Instant Preview: Optional
4. Configure ARKit settings:
   - Face Tracking: Optional
   - Environment Depth: Optional

## Package Manager Dependencies

Install the following packages via Window > Package Manager:

1. **AR Foundation** (com.unity.xr.arfoundation)
2. **ARCore XR Plugin** (com.unity.xr.arcore) - Android only
3. **ARKit XR Plugin** (com.unity.xr.arkit) - iOS only
4. **XR Plugin Management** (com.unity.xr.management)

## Testing Checklist

- [ ] AR Session starts without errors
- [ ] Plane detection works (surfaces show visual indicators)
- [ ] Placement cursor appears and follows camera movement
- [ ] Touch input places objects correctly
- [ ] Object selection UI works
- [ ] Clear objects functionality works
- [ ] App builds successfully for target platform
- [ ] App runs on physical AR-compatible device