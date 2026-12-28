namespace Mauimazing.SignInWithApple;

internal sealed partial class AppleSignInImplementation : IAppleSignIn
{
	private static readonly AppleSignInOptions _defaultOptions = new();

	public Task<AppleSignInResult> SignInAsync(CancellationToken cancellationToken = default) =>
		SignInAsync(_defaultOptions, cancellationToken);

	public Task<AppleSignInResult> SignInAsync(AppleSignInOptions options, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(options);

		if (cancellationToken.IsCancellationRequested)
		{
			return Task.FromCanceled<AppleSignInResult>(cancellationToken);
		}

		if (!IsSupported)
		{
			return Task.FromException<AppleSignInResult>(new FeatureNotSupportedException(
				$"Sign in with Apple isn't available on this device. Check {nameof(IAppleSignIn)}.{nameof(IsSupported)} first."));
		}

		return SignInOnPlatformAsync(options, cancellationToken);
	}

	private static async Task<AppleSignInResult> SignInOnPlatformAsync(AppleSignInOptions options, CancellationToken cancellationToken)
	{
		try
		{
			return await MainThread.InvokeOnMainThreadAsync(() => SignInOnMainThreadAsync(options, cancellationToken)).ConfigureAwait(false);
		}
		catch (Exception exception) when (exception is not (AppleSignInException or FeatureNotSupportedException or InvalidOperationException or OperationCanceledException))
		{
			throw new AppleSignInException(AppleSignInError.Unknown, "Sign in with Apple failed unexpectedly.", exception);
		}
	}

	private static partial Task<AppleSignInResult> SignInOnMainThreadAsync(AppleSignInOptions options, CancellationToken cancellationToken);
}
