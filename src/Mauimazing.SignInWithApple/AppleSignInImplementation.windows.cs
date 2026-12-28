namespace Mauimazing.SignInWithApple;

internal sealed partial class AppleSignInImplementation
{
	public bool IsSupported => false;

	private static partial Task<AppleSignInResult> SignInOnMainThreadAsync(AppleSignInOptions options, CancellationToken cancellationToken) =>
		Task.FromException<AppleSignInResult>(new FeatureNotSupportedException("The plugin has no Sign in with Apple flow for Windows."));
}
