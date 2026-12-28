namespace Mauimazing.SignInWithApple;

internal static class AppleAuthorizationError
{
	public const long Unknown = 1000;

	public const long Canceled = 1001;

	public const long InvalidResponse = 1002;

	public const long NotHandled = 1003;

	public const long Failed = 1004;

	public static bool IsCancellation(long? code) => code == Canceled;

	public static AppleSignInException CreateException(long? code, string? description)
	{
		var detail = string.IsNullOrWhiteSpace(description) ? null : description.Trim();

		return code switch
		{
			Failed => Create(AppleSignInError.Failed, "Apple couldn't complete the sign-in.", code, detail),

			InvalidResponse => Create(AppleSignInError.InvalidResponse, "Apple answered the sign-in with an invalid response.", code, detail),

			NotHandled => Create(AppleSignInError.NotHandled, "The system didn't handle the sign-in request.", code, detail),

			Unknown => Create(
				AppleSignInError.Unknown,
				"Sign in with Apple failed without a specific reason. Check that the app has the Sign in with Apple capability and that the device is signed in to an Apple Account.",
				code,
				detail),

			_ => Create(AppleSignInError.Unknown, "Sign in with Apple failed.", code, detail),
		};
	}

	private static AppleSignInException Create(AppleSignInError error, string message, long? code, string? detail)
	{
		var source = code is null ? null : $"AuthenticationServices error {code}";

		var suffix = (source, detail) switch
		{
			(null, null) => string.Empty,
			(null, _) => $" ({detail})",
			(_, null) => $" ({source})",
			_ => $" ({source}: {detail})",
		};

		return new AppleSignInException(error, message + suffix);
	}
}
