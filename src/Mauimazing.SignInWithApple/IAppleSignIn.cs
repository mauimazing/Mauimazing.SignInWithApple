namespace Mauimazing.SignInWithApple;

/// <summary>
/// Signs users in with their Apple Account through Sign in with Apple.
/// </summary>
/// <remarks>
/// Use <see cref="AppleSignIn.Default"/> for static access, or register the service with
/// <see cref="MauiAppBuilderExtensions.UseMauimazingSignInWithApple(MauiAppBuilder)"/> and inject
/// <see cref="IAppleSignIn"/>.
/// </remarks>
public interface IAppleSignIn
{
	/// <summary>
	/// Gets a value indicating whether Sign in with Apple is available on the current device.
	/// </summary>
	/// <remarks>
	/// Always <see langword="true"/> on iOS and Mac Catalyst, which include Sign in with Apple. Always
	/// <see langword="false"/> on Android and Windows, where Apple provides no native API.
	/// </remarks>
	bool IsSupported { get; }
}
