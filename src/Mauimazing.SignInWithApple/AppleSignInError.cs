namespace Mauimazing.SignInWithApple;

/// <summary>
/// The reason a sign-in with Apple failed.
/// </summary>
public enum AppleSignInError
{
	/// <summary>
	/// Apple gave no specific reason, or the plugin doesn't recognize the reason.
	/// </summary>
	Unknown = 0,

	/// <summary>
	/// Apple couldn't complete the sign-in.
	/// </summary>
	Failed = 1,

	/// <summary>
	/// Apple answered the request with a response that the app can't use, for example a credential without an
	/// identity token.
	/// </summary>
	InvalidResponse = 2,

	/// <summary>
	/// The system didn't handle the request.
	/// </summary>
	NotHandled = 3,
}
