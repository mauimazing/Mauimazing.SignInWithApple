namespace Mauimazing.SignInWithApple;

/// <summary>
/// Provides static access to the <see cref="IAppleSignIn"/> implementation for the current platform.
/// </summary>
public static class AppleSignIn
{
	private static IAppleSignIn? _defaultImplementation;

	/// <summary>
	/// Gets the default <see cref="IAppleSignIn"/> implementation for the current platform.
	/// </summary>
	public static IAppleSignIn Default =>
		LazyInitializer.EnsureInitialized(ref _defaultImplementation, static () => new AppleSignInImplementation());

	internal static void SetDefault(IAppleSignIn? implementation) =>
		Volatile.Write(ref _defaultImplementation, implementation);
}
