# Maui Vision

A cross-platform .NET MAUI sample that captures a photo, analyzes it with Azure AI Vision (Image Analysis), draws overlays (bounding boxes and polygons) using SkiaSharp, and narrates the results with Text-to-Speech. Targets Android, iOS, Mac Catalyst, and Windows.

> Important: This repository currently stores Azure AI Vision credentials in code for demo purposes. Do not ship secrets in source. See the Security and configuration section for how to set your own keys securely and rotate any exposed ones.

## What it does

- Capture a photo using the device camera (MediaPicker)
- Send the image to Azure AI Vision Image Analysis (caption + OCR; object and dense captions supported by service class)
- Overlay detections on the image using SkiaSharp (rectangles for objects/captions; polygons for OCR lines)
- Read out the caption and detected text using MAUI Essentials TextToSpeech
- MVVM with CommunityToolkit for commands and property change notifications

## Solution layout

- `MauiVisionSln/MauiVision` — .NET MAUI app (UI + view models + DI + platform targets)
  - `Views/MainView.xaml` — main UI with camera button and image preview
  - `ViewModels/MainViewModel.cs` — capture, analyze, annotate, and text-to-speech logic
  - `Services/` — app services
    - `AzureAIVision.cs` — calls Azure AI Vision Image Analysis
    - `IAiVision.cs`, `IAlertDialogService.cs`, `DefaultMauiAlertDialogService.cs`
  - `Configuration/` — app configuration abstraction
    - `ISettings.cs`, `Settings.cs` (ApplicationSettings)
  - `MauiProgram.cs` — DI setup and registrations
- `MauiVisionSln/Vision.Core` — shared domain models for detections
  - `VisionDetection`, `VisionObject`, `VisionText`, `VisionTextGrouping`, `VisionBoundingBox`, `VisionPoint`
- `MauiVisionSln/VisionAnnotationService.Core` — SkiaSharp-based annotation services
  - `Interfaces/IVisionAnnotator.cs`
  - `Services/SkiaVisionAnnotator.cs`
- `MauiVisionSln/AzureVision.Core` — placeholder library (no implementation yet)
- `MauiVisionSln/MauiVisionSln.sln` — Visual Studio solution file

## Tech stack

- .NET 8, .NET MAUI (Single Project with multi-targeting)
- CommunityToolkit.Maui and CommunityToolkit.Mvvm
- SkiaSharp for drawing overlays
- Azure AI Vision Image Analysis SDK (`Azure.AI.Vision.ImageAnalysis`)
- MAUI Essentials: MediaPicker, TextToSpeech, Connectivity

NuGet references (from `MauiVision.csproj`):
- Microsoft.Maui.Controls, Microsoft.Maui.Controls.Compatibility
- CommunityToolkit.Maui, CommunityToolkit.Mvvm
- Azure.AI.Vision.ImageAnalysis
- Microsoft.Extensions.Logging.Debug
- SkiaSharp
- (Legacy) Microsoft.Azure.CognitiveServices.Vision.ComputerVision — referenced but not actively used in the app code

## Prerequisites

- Windows 10/11 for Windows target (min: 10.0.17763; set to build for 19041 in Debug/Release)
- .NET 8 SDK
- .NET MAUI workload installed
- Visual Studio 2022 17.9+ with the ".NET Multi-platform App UI development" workload (recommended on Windows), or use the .NET CLI
- Platform SDKs as needed:
  - Android: SDKs via Visual Studio or Android Studio
  - iOS/Mac Catalyst: macOS with Xcode (for building and running on Apple platforms)
- An Azure AI Vision resource (endpoint + key) with Image Analysis enabled

## Configuration (Azure AI Vision)

The app uses an `ISettings` abstraction resolved via DI. The default implementation `ApplicationSettings` now uses placeholders instead of real secrets:

- `MauiVision/Configuration/Settings.cs`
  - `AzureAiVisionEndpoint` = `<AZURE_VISION_ENDPOINT>`
  - `AzureAiVisionKey` = `<AZURE_VISION_KEY>`

To run the app, provide your own endpoint and key. Choose one of these options:

1) Quick demo (not for production)
- Edit `MauiVision/Configuration/Settings.cs` and replace the placeholders with your values.
- Do NOT commit real credentials.

2) Preferable (still simple)
- Keep the placeholders checked in. Locally, replace the placeholder strings in `MauiVision/Configuration/Settings.cs` with your endpoint and key before running.

Security note: If a key has been checked into the repository at any point, rotate that key in the Azure Portal and purge it from history if this is a public repo.

## Build and run

You can open the solution in Visual Studio and select the target (Android/Windows/iOS/MacCatalyst), or use the .NET CLI.

CLI setup (PowerShell):

```powershell
# Verify .NET is installed
dotnet --info

# Install or update MAUI workload if needed
# (Requires elevated PowerShell)
dotnet workload install maui
```

Run on Windows (example):

```powershell
# From the solution folder (or repo root), build and run the Windows target
# If starting at repo root, cd into the solution folder first
cd .\MauiVisionSln\MauiVision

# Restore workloads for this project (optional if already installed)
dotnet workload restore

# Run Windows target
# Adjust framework if your Windows SDK differs
# net8.0-windows10.0.19041.0 is defined in the project for Debug/Release

dotnet build -t:Run -f net8.0-windows10.0.19041.0 -c Debug
```

Run on Android (example):

```powershell
cd .\MauiVisionSln\MauiVision

dotnet build -t:Run -f net8.0-android -c Debug
```

Other targets:
- iOS: `-f net8.0-ios` (requires a Mac)
- Mac Catalyst: `-f net8.0-maccatalyst` (requires a Mac)

> Note: First Android/iOS runs may take time for emulator/device provisioning and AOT/packaging steps.

## Using the app

1. Launch the app on your device or emulator.
2. Tap the camera button.
3. Grant camera permissions when prompted.
4. The app captures a photo and sends it to Azure AI Vision for caption + OCR.
5. The detected text and objects are overlaid on the image; the caption and text are spoken aloud.

Current UI wires the "Take Photo" command to the combined caption + OCR flow (`IAiVision.ReadImage`). The service also supports `AnalyseObjects` and `AnalyseDenseCaptions` if you want to extend the UI with additional buttons.

## Permissions

- Camera access is required to capture photos via `MediaPicker`.
- Internet access is required to call Azure AI Vision.
- Text-to-speech uses the platform TTS engine (no microphone access needed).

MAUI and Essentials handle the relevant permission declarations by target; you may still need to accept runtime prompts on device.

## Troubleshooting

- Build says MAUI workload missing
  - Install the MAUI workload: `dotnet workload install maui`
- Azure returns 401/403 or analysis errors
  - Verify endpoint and key, region match, and that Image Analysis is enabled.
- No Internet warning in app
  - The app checks `Connectivity.Current.NetworkAccess`; connect to a network and retry.
- Annotations not visible
  - Ensure the image is being loaded after annotation and that the overlay paint color is visible against the image (currently red, size 2, text size 40).

## Architecture notes

- Dependency Injection is configured in `MauiProgram.cs`:
  - `IAiVision` → `AzureAiVision`
  - `IVisionAnnotator` → `SkiaVisionAnnotator`
  - `ISettings` → `ApplicationSettings`
  - `IAlertDialogService` → `DefaultMauiAlertDialogService`
- `AzureAiVision` calls Image Analysis with requested `VisualFeatures` and maps SDK responses to `Vision.Core` model classes.
- `SkiaVisionAnnotator` draws rectangles and OCR polygons over the image using SkiaSharp.
- `MainViewModel` orchestrates capture → analysis → annotate → text-to-speech and updates bindable properties.

## Roadmap ideas

- Replace hard-coded credentials with environment or secure storage backed settings
- Wire separate UI actions for Objects and Dense Captions analysis
- Save annotated image to gallery or share
- Add unit tests around mapping and annotation logic
- Migrate to latest Azure Vision SDK features as they GA

## License

Add a license file of your choice (e.g., MIT) at the repository root. Until then, this project is provided as-is for learning and demonstration purposes.

---

If you want, I can secure the configuration (no secrets in source) and add platform-specific guidance in code. Let me know your preferred approach for storing the Azure credentials.