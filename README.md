# Mauimazing.SignInWithApple

[![NuGet](https://img.shields.io/nuget/v/Com.Mauimazing.SignInWithApple)](https://www.nuget.org/packages/Com.Mauimazing.SignInWithApple)
[![CI](https://github.com/mauimazing/Mauimazing.SignInWithApple/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.SignInWithApple/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/mauimazing/Mauimazing.SignInWithApple/blob/main/LICENSE)

Sign in with Apple for .NET MAUI. `IAppleSignIn` shows the sign-in sheet of the system on iOS and Mac Catalyst, through Apple's AuthenticationServices framework.
Learn more at [mauimazing.com/docs/plugins/sign-in-with-apple](https://mauimazing.com/docs/plugins/sign-in-with-apple).

[![Plugins for .NET MAUI. One API for Android, iOS, Mac Catalyst and Windows. Get started.](https://raw.githubusercontent.com/mauimazing/Mauimazing.SignInWithApple/main/assets/readme-banner-lagoon.svg)](https://mauimazing.com/)

## Features

- **Sign in with Apple on iOS and Mac Catalyst.** `SignInAsync` shows the sign-in sheet of the system and returns the user identifier, the identity token and the authorization code for your server.
- **Name and email address.** `AppleSignInOptions` asks the user to share them with your app.
- **Availability detection.** `IsSupported` tells you whether Sign in with Apple is available on the device, so you only show a sign-in button that works.
- **One API for every platform.** Shared code uses `IAppleSignIn` and needs no `#if` blocks.
- **Dependency injection or static access.** Register with `UseMauimazingSignInWithApple()` and inject `IAppleSignIn`, or use `AppleSignIn.Default`.
- **No third-party dependencies.** The package depends only on .NET MAUI and is MIT licensed.
- **Native AOT and trimming compatible.** The AOT and trimming analyzers run on every build.
- **Nullable annotations and XML documentation** for every public API.
- **Source Link and symbol packages**, so you can step into the library source while debugging.

## Compatibility

| Plugin | .NET MAUI | Android                | iOS          | Mac Catalyst | Windows              |
| ------ | --------- | ---------------------- | ------------ | ------------ | -------------------- |
| 0.x    | 10        | 5.0 (API 21) and later | 15 and later | 15 and later | 10.0.17763 and later |

Sign in with Apple works on iOS and Mac Catalyst. On Android and Windows the package builds, and `IAppleSignIn.IsSupported` is `false`.

For Sign in with Google on Android, see [Mauimazing.SignInWithGoogle](https://github.com/mauimazing/Mauimazing.SignInWithGoogle). An app can use both plugins.

## Demo

The [`samples`](https://github.com/mauimazing/Mauimazing.SignInWithApple/tree/main/samples) folder has a .NET MAUI app for Android, iOS, Mac Catalyst and Windows that signs in with Apple and shows what the plugin detects on your device. The [sample README](https://github.com/mauimazing/Mauimazing.SignInWithApple/blob/main/samples/README.md) explains the entitlement that the sample needs before it can sign in.

## Guides

- [Installation](https://mauimazing.com/docs/plugins/sign-in-with-apple/installation), the package, the registration and the entitlement
- [Sign a user in](https://mauimazing.com/docs/plugins/sign-in-with-apple/sign-a-user-in), the result and how your server verifies the identity token

## Installation

```shell
dotnet add package Com.Mauimazing.SignInWithApple
```

Register the plugin in `MauiProgram.cs`:

```csharp
using Mauimazing.SignInWithApple;

builder
    .UseMauiApp<App>()
    .UseMauimazingSignInWithApple();
```

Your app needs the Sign in with Apple capability on its App ID and this entitlement in `Platforms/iOS/Entitlements.plist` and `Platforms/MacCatalyst/Entitlements.plist`:

```xml
<key>com.apple.developer.applesignin</key>
<array>
    <string>Default</string>
</array>
```

## Usage

### Sign in with Apple

Inject `IAppleSignIn` and show the sign-in sheet of the system. Send the identity token to your server, which verifies it and only then trusts the user identifier:

```csharp
public class LoginViewModel(IAppleSignIn appleSignIn, IMyServer server)
{
    public bool ShowAppleButton => appleSignIn.IsSupported;

    public async Task SignInWithAppleAsync()
    {
        try
        {
            AppleSignInResult result = await appleSignIn.SignInAsync();

            await server.SignInWithAppleAsync(result.IdentityToken);
        }
        catch (OperationCanceledException)
        {
            // The user closed the sheet without signing in.
        }
    }
}
```

### Ask for the name and the email address

Apple shares them only when you ask, and only the first time a user signs in to your app, so store them when you get them:

```csharp
var options = new AppleSignInOptions { RequestFullName = true, RequestEmail = true };

AppleSignInResult result = await appleSignIn.SignInAsync(options);
```

### Use it without dependency injection

`AppleSignIn.Default` is the same instance that dependency injection resolves:

```csharp
AppleSignInResult result = await AppleSignIn.Default.SignInAsync();
```

## Documentation

See [mauimazing.com/docs/plugins/sign-in-with-apple](https://mauimazing.com/docs/plugins/sign-in-with-apple) for the methods, the result and error types, the setup and the checks that your server makes.

## Development

You need the .NET SDK pinned in `global.json`, the .NET MAUI workload (`dotnet workload install maui`) and, for iOS and Mac Catalyst, the Xcode version that the workload requires. The Windows target only builds on Windows.

```shell
dotnet build Mauimazing.SignInWithApple.slnx
dotnet test --project tests/Mauimazing.SignInWithApple.Tests
```

Platform code is split by filename suffix: `*.android.cs`, `*.ios.cs`, `*.maccatalyst.cs`, `*.macios.cs` for iOS and Mac Catalyst, `*.windows.cs`, and `*.net.cs` for the plain `net10.0` target that the unit tests run.

Pull requests are squash-merged, so the title follows [Conventional Commits](https://www.conventionalcommits.org): `feat:` and `fix:` cause a release, `docs:`, `chore:`, `ci:`, `test:` and `refactor:` don't. [release-please](https://github.com/googleapis/release-please) keeps a release pull request with the next version and the changelog, and merging it publishes the package to NuGet. The versions follow [Semantic Versioning](https://semver.org) and are listed on the [releases page](https://github.com/mauimazing/Mauimazing.SignInWithApple/releases).

Report bugs and request features in [GitHub Issues](https://github.com/mauimazing/Mauimazing.SignInWithApple/issues).

## License

See [LICENSE](https://github.com/mauimazing/Mauimazing.SignInWithApple/blob/main/LICENSE).
