# AR Mobile App - Build & Deployment Instructions

## Prerequisites

### Software Requirements
- **Unity Hub** (latest version)
- **Unity Editor** (2022.3 LTS or newer)
- **Android Studio** (for Android builds) or **Xcode** (for iOS builds)
- **AR-compatible mobile device** for testing

### Hardware Requirements
- **Android**: Device with ARCore support (Android 7.0+)
- **iOS**: Device with ARKit support (iOS 11.0+, A12 Bionic chip or newer)

## Unity Project Setup

### 1. Create New Project
1. Open Unity Hub
2. Click "New Project"
3. Select "3D" template
4. Choose project name: "AR Mobile App"
5. Set location and click "Create Project"

### 2. Install Required Packages
1. Go to **Window > Package Manager**
2. Install the following packages:
   - **AR Foundation** (com.unity.xr.arfoundation)
   - **ARCore XR Plugin** (com.unity.xr.arcore) - Android only
   - **ARKit XR Plugin** (com.unity.xr.arkit) - iOS only
   - **XR Plugin Management** (com.unity.xr.management)

### 3. Configure Project Settings

#### Player Settings
1. Go to **Edit > Project Settings > Player**
2. Configure the following:

**Android Settings:**
- Company Name: Your company name
- Product Name: AR Mobile App
- Package Name: com.yourname.arapp
- Minimum API Level: 24 (Android 7.0)
- Target API Level: Latest
- Scripting Backend: IL2CPP
- Target Architectures: ARM64

**iOS Settings:**
- Company Name: Your company name
- Product Name: AR Mobile App
- Bundle Identifier: com.yourname.arapp
- Target minimum iOS Version: 11.0
- Target Device Family: iPhone
- Architecture: ARM64

#### XR Plugin Management
1. Go to **Edit > Project Settings > XR Plug-in Management**
2. Enable **ARCore** (Android) and/or **ARKit** (iOS)
3. Configure ARCore settings:
   - Depth: Optional
   - Instant Preview: Optional
4. Configure ARKit settings:
   - Face Tracking: Optional
   - Environment Depth: Optional

## Scene Setup

### 1. Create AR Scene
1. Create new scene: **File > New Scene > 3D**
2. Save as "ARScene" in Assets/Scenes/

### 2. Setup Scene Hierarchy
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
│   └── Status Panel
└── EventSystem
```

### 3. Configure Components

#### AR Session Origin
- Add **AR Plane Manager** component
- Add **AR Raycast Manager** component
- Assign **AR Manager** script
- Assign **Placement Cursor** script
- Assign **Object Placer** script

#### AR Manager Configuration
- AR Session: Drag AR Session from hierarchy
- AR Session Origin: Self-reference
- AR Plane Manager: Self-reference
- AR Raycast Manager: Self-reference
- Plane Prefab: Assign plane prefab
- Show Planes: True

#### Object Placer Configuration
- Placeable Objects: Array of prefabs (Cube, Sphere, etc.)
- Current Object Index: 0
- Placement Height: 0.01
- Allow Multiple Placements: True
- Max Placements: 10

## Building for Android

### 1. Android Studio Setup
1. Install Android Studio
2. Install Android SDK (API Level 24+)
3. Configure Android SDK path in Unity: **Edit > Preferences > External Tools**

### 2. Unity Build Settings
1. Go to **File > Build Settings**
2. Select **Android** platform
3. Click **Switch Platform** if needed
4. Add your AR scene to "Scenes In Build"
5. Click **Player Settings** and configure:
   - Package Name: com.yourname.arapp
   - Minimum API Level: 24
   - Target API Level: Latest
   - Scripting Backend: IL2CPP
   - Target Architectures: ARM64

### 3. Build Process
1. Connect your Android device via USB
2. Enable **Developer Options** and **USB Debugging** on device
3. In Unity, click **Build and Run**
4. Choose build location and click **Save**
5. Unity will build and install the app on your device

## Building for iOS

### 1. Xcode Setup
1. Install Xcode from Mac App Store
2. Install iOS SDK (iOS 11.0+)
3. Configure Xcode path in Unity: **Edit > Preferences > External Tools**

### 2. Unity Build Settings
1. Go to **File > Build Settings**
2. Select **iOS** platform
3. Click **Switch Platform** if needed
4. Add your AR scene to "Scenes In Build"
5. Click **Player Settings** and configure:
   - Bundle Identifier: com.yourname.arapp
   - Target minimum iOS Version: 11.0
   - Target Device Family: iPhone
   - Architecture: ARM64

### 3. Build Process
1. In Unity, click **Build**
2. Choose build location and click **Save**
3. Unity will create an Xcode project
4. Open the generated Xcode project
5. Configure signing and provisioning profiles
6. Build and run on your iOS device

## Testing on Device

### 1. Device Requirements
- **Android**: ARCore-compatible device (check [ARCore supported devices](https://developers.google.com/ar/discover/supported-devices))
- **iOS**: ARKit-compatible device (iPhone 6s or newer, iPad Pro, iPad 5th generation or newer)

### 2. Testing Checklist
- [ ] App launches without crashes
- [ ] Camera permission is requested and granted
- [ ] AR session initializes successfully
- [ ] Plane detection works (surfaces show visual indicators)
- [ ] Placement cursor appears and follows camera movement
- [ ] Touch input places objects correctly
- [ ] Object selection UI works
- [ ] Clear objects functionality works
- [ ] Performance is smooth (60 FPS target)

### 3. Common Issues & Solutions

#### AR Not Working
- Ensure device supports ARCore/ARKit
- Check camera permissions
- Verify AR packages are installed
- Test in well-lit environment

#### Build Errors
- Check Unity version compatibility
- Verify all required packages are installed
- Ensure correct platform settings
- Check device compatibility

#### Performance Issues
- Reduce object complexity
- Optimize textures and materials
- Limit number of placed objects
- Use object pooling for multiple objects

## Deployment

### 1. Android (Google Play Store)
1. Build release version with proper signing
2. Create Google Play Console account
3. Upload APK/AAB file
4. Fill out store listing information
5. Submit for review

### 2. iOS (App Store)
1. Build release version in Xcode
2. Archive and upload to App Store Connect
3. Create App Store listing
4. Submit for review

## Performance Optimization

### 1. 3D Models
- Use low-poly models (< 1000 triangles)
- Optimize textures (512x512 or smaller)
- Use compressed texture formats
- Implement LOD (Level of Detail) system

### 2. AR Performance
- Limit plane detection to necessary areas
- Use object pooling for frequently placed objects
- Implement occlusion culling
- Optimize lighting and shadows

### 3. Mobile Optimization
- Target 60 FPS
- Minimize battery usage
- Optimize memory usage
- Test on various device specifications

## Troubleshooting

### Common Build Errors
1. **"ARCore not supported"**: Check device compatibility
2. **"Camera permission denied"**: Add camera permission to manifest
3. **"Build failed"**: Check Unity version and package compatibility
4. **"App crashes on launch"**: Check console logs for specific errors

### Debug Tips
1. Use Unity's built-in profiler
2. Enable debug logging in AR components
3. Test on multiple devices
4. Use Unity's remote debugging features

## Additional Resources

- [Unity AR Foundation Documentation](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@latest/)
- [ARCore Developer Guide](https://developers.google.com/ar/develop)
- [ARKit Documentation](https://developer.apple.com/documentation/arkit)
- [Unity Mobile Performance Guide](https://docs.unity3d.com/Manual/MobileOptimisation.html)