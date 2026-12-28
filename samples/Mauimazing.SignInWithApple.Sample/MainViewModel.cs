using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Mauimazing.SignInWithApple.Sample;

public sealed class MainViewModel : INotifyPropertyChanged
{
	private static readonly AppleSignInOptions _options = new() { RequestFullName = true, RequestEmail = true };

	private readonly IAppleSignIn _appleSignIn;

	private bool _isSigningIn;

	private AppleSignInResult? _result;

	private string _signInStatus;

	public MainViewModel(IAppleSignIn appleSignIn)
	{
		ArgumentNullException.ThrowIfNull(appleSignIn);

		_appleSignIn = appleSignIn;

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

		_signInStatus = IsSupported
			? "Tap Sign in with Apple to show the sign-in sheet of the system."
			: "Sign in with Apple isn't available on this platform.";

		SignInCommand = new Command(async () => await SignInAsync(), () => IsSupported && !IsSigningIn);
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public Command SignInCommand { get; }

	public bool IsSigningIn
	{
		get => _isSigningIn;
		private set
		{
			if (SetProperty(ref _isSigningIn, value))
			{
				SignInCommand.ChangeCanExecute();
			}
		}
	}

	public string SignInStatus
	{
		get => _signInStatus;
		private set => SetProperty(ref _signInStatus, value);
	}

	public bool HasResult => _result is not null;

	public string UserId => _result?.UserId ?? string.Empty;

	public string UserName => _result is null ? string.Empty : FormatName(_result.GivenName, _result.FamilyName);

	public string Email => _result is null ? string.Empty : _result.Email ?? "Not shared";

	public string IdentityToken => _result is null ? string.Empty : Shorten(_result.IdentityToken);

	public string AuthorizationCode => _result is null ? string.Empty : Shorten(_result.AuthorizationCode);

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

	private async Task SignInAsync()
	{
		IsSigningIn = true;
		SignInStatus = "Waiting for Sign in with Apple…";

		try
		{
			var result = await _appleSignIn.SignInAsync(_options);

			SetResult(result);
			SignInStatus = "Signed in. A server has to verify the identity token.";
		}
		catch (OperationCanceledException)
		{
			SetResult(null);
			SignInStatus = "The sign-in was canceled.";
		}
		catch (AppleSignInException exception)
		{
			SetResult(null);
			SignInStatus = $"Sign-in failed with {nameof(AppleSignInError)}.{exception.Error}: {exception.Message}";
		}
		catch (Exception exception)
		{
			SetResult(null);
			SignInStatus = $"Sign-in failed: {exception.Message}";
		}
		finally
		{
			IsSigningIn = false;
		}
	}

	private void SetResult(AppleSignInResult? result)
	{
		_result = result;

		OnPropertyChanged(nameof(HasResult));
		OnPropertyChanged(nameof(UserId));
		OnPropertyChanged(nameof(UserName));
		OnPropertyChanged(nameof(Email));
		OnPropertyChanged(nameof(IdentityToken));
		OnPropertyChanged(nameof(AuthorizationCode));
	}

	private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(field, value))
		{
			return false;
		}

		field = value;
		OnPropertyChanged(propertyName);

		return true;
	}

	private void OnPropertyChanged(string? propertyName) =>
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

	private static string FormatBool(bool value) => value ? "true" : "false";

	private static string FormatName(string? givenName, string? familyName)
	{
		var name = $"{givenName} {familyName}".Trim();

		return name.Length == 0 ? "Not shared" : name;
	}

	private static string Shorten(string? token) =>
		token switch
		{
			null => "None",
			{ Length: > 24 } => $"{token[..24]}…",
			_ => token,
		};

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
