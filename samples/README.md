# Mauimazing.SignInWithApple sample app

A small .NET MAUI app for Android, iOS, Mac Catalyst and Windows that shows how to use Mauimazing.SignInWithApple and what it detects on your device. Use it to try the plugin before you add it to your own app, or to test changes to the library. It references the library source, so every change under `src/` shows up the next time you run it.

## What it shows

- **Availability:** whether Sign in with Apple is available on the device (`IAppleSignIn.IsSupported`), with a reason, for example "Sign in with Apple is part of iOS, so every iPhone and iPad has the system sign-in sheet".
- **Sign in with Apple:** a button that shows the sign-in sheet of the system with `IAppleSignIn.SignInAsync` and asks for the name and the email address. The app then shows the user identifier, the name and email address that the user shared, and the start of the tokens, or the reason the sign-in failed.
- **API:** the calls the app makes and what they return on this device: the injected `IAppleSignIn`, the static `AppleSignIn.Default`, and a check that both return the same instance.
- **Device:** platform, OS version, model, idiom and whether it runs on a physical device or an emulator/simulator.

The interesting code is in two files:

| File | What it does |
| ---- | ------------ |
| [`MauiProgram.cs`](Mauimazing.SignInWithApple.Sample/MauiProgram.cs) | Registers the plugin with `UseMauimazingSignInWithApple()` |
| [`MainViewModel.cs`](Mauimazing.SignInWithApple.Sample/MainViewModel.cs) | Gets `IAppleSignIn` injected, reads `IsSupported` and calls `SignInAsync` |

## Requirements

- The .NET SDK pinned in [`global.json`](../global.json) and the MAUI workload: `dotnet workload install maui`
- **Android:** the Android SDK, plus an emulator or a phone with USB debugging enabled
- **iOS and Mac Catalyst:** a Mac with the Xcode version your MAUI workload requires
- **Windows:** Windows 10 version 1809 or later

### Sign in with Apple

Sign in with Apple needs an entitlement, and what you need for it depends on where the app runs:

- **iOS Simulator:** needs no certificate and no Apple Developer account. The sample has the entitlement in [`Platforms/iOS/Entitlements.plist`](Mauimazing.SignInWithApple.Sample/Platforms/iOS/Entitlements.plist) and signs simulator builds ad hoc. The simulator has to be signed in to an Apple Account in its Settings app, or the system asks you to sign in there.
- **iPhone or iPad:** needs a provisioning profile with the Sign in with Apple capability. Change `ApplicationId` in the project file to an App ID of your own that has the capability.
- **Mac:** the sample has no entitlement on Mac Catalyst, because macOS doesn't start an app that has it without a matching provisioning profile. The button then shows the error that Apple reports. To sign in, add the entitlement to [`Platforms/MacCatalyst/Entitlements.plist`](Mauimazing.SignInWithApple.Sample/Platforms/MacCatalyst/Entitlements.plist) as the [main README](../README.md#installation) shows, and sign the app with a profile that has the capability.

## Run it

Run these commands from the repository root. You can also open `Mauimazing.SignInWithApple.slnx` in Visual Studio, Rider or VS Code, pick `Mauimazing.SignInWithApple.Sample` as the startup project, and choose a device.

### Android

Start an emulator or connect a phone, then run:

```shell
dotnet build samples/Mauimazing.SignInWithApple.Sample -t:Run -f net10.0-android
```

If more than one device is connected, choose one with `adb devices` and add `-p:AdbTarget=-s%20<serial>`.

### iOS Simulator

```shell
dotnet build samples/Mauimazing.SignInWithApple.Sample -t:Run -f net10.0-ios
```

The app opens in the default simulator. To pick a different one, find its UDID with `xcrun simctl list devices` and add `-p:_DeviceName=:v2:udid=<UDID>`.

### Mac

```shell
dotnet build samples/Mauimazing.SignInWithApple.Sample -t:Run -f net10.0-maccatalyst
```

### Windows

The sample runs unpackaged on Windows, so it needs no MSIX package or signing certificate:

```shell
dotnet run --project samples/Mauimazing.SignInWithApple.Sample -f net10.0-windows10.0.19041.0
```

## Troubleshooting

- **Android: `XA0137` (`run-as` failed) or "Activity class does not exist".** Unlock the emulator or phone and run again. Android doesn't create app data or start new apps until the device has been unlocked once after boot.
- **iOS or Mac Catalyst: "This version of .NET for iOS requires Xcode …".** Your Xcode doesn't match the installed workload. Install the Xcode version from the message, or update the workload with `dotnet workload update`.

## Using the plugin in your own app

The sample uses a project reference so it always builds against the latest library source. In your own app, install the NuGet package instead:

```shell
dotnet add package Com.Mauimazing.SignInWithApple
```

Then follow [Installation](../README.md#installation) and [Usage](../README.md#usage) in the main README.
