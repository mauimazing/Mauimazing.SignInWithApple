namespace Mauimazing.SignInWithApple.Sample;

public sealed class MainViewModel
{
	public MainViewModel(IAppleSignIn appleSignIn)
	{
		ArgumentNullException.ThrowIfNull(appleSignIn);

		var device = DeviceInfo.Current;

		IsSupported = appleSignIn.IsSupported;
		StatusGlyph = IsSupported ? "✓" : "✕";
		StatusTitle = IsSupported ? "Sign in with Apple is available" : "Sign in with Apple isn't available";
		StatusDetail = GetStatusDetail(IsSupported, device.Platform);

		InjectedResult = FormatBool(IsSupported);
		StaticResult = FormatBool(AppleSignIn.Default.IsSupported);
		SameInstanceResult = FormatBool(ReferenceEquals(appleSignIn, AppleSignIn.Default));

		Platform = $"{device.Platform} {device.VersionString}";
		Model = $"{device.Manufacturer} {device.Model}";
		Idiom = device.Idiom.ToString();
		DeviceKind = device.DeviceType == DeviceType.Virtual ? "Emulator or simulator" : "Physical device";
	}

	public bool IsSupported { get; }

	public string StatusGlyph { get; }

	public string StatusTitle { get; }

	public string StatusDetail { get; }

	public string InjectedResult { get; }

	public string StaticResult { get; }

	public string SameInstanceResult { get; }

	public string Platform { get; }

	public string Model { get; }

	public string Idiom { get; }

	public string DeviceKind { get; }

	private static string FormatBool(bool value) => value ? "true" : "false";

	private static string GetStatusDetail(bool isSupported, DevicePlatform platform)
	{
		if (platform == DevicePlatform.iOS)
		{
			return "Sign in with Apple is part of iOS, so every iPhone and iPad has the system sign-in sheet.";
		}

		if (platform == DevicePlatform.MacCatalyst)
		{
			return "Sign in with Apple is part of macOS, so every Mac has the system sign-in dialog.";
		}

		if (platform == DevicePlatform.Android)
		{
			return "Apple has no sign-in API for Android, and the plugin doesn't support Apple's web flow yet.";
		}

		if (platform == DevicePlatform.WinUI)
		{
			return "Apple has no sign-in API for Windows, and the plugin doesn't support Apple's web flow yet.";
		}

		return isSupported
			? "This device can use Sign in with Apple."
			: "The plugin has no Sign in with Apple flow for this platform.";
	}
}
