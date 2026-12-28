namespace Mauimazing.SignInWithApple;

/// <summary>
/// Options for <see cref="IAppleSignIn.SignInAsync(AppleSignInOptions, CancellationToken)"/>: what to ask the user to
/// share with your app.
/// </summary>
/// <remarks>
/// A new instance asks for neither the name nor the email address, so the sign-in returns only the user identifier
/// and the tokens. Options are immutable, so you can share an instance between sign-ins, and create a variation of it
/// with a <see langword="with"/> expression.
/// </remarks>
public sealed record AppleSignInOptions
{
	/// <summary>
	/// Gets a value indicating whether to ask the user for their name. The default is <see langword="false"/>.
	/// </summary>
	/// <remarks>
	/// Apple shares the name only the first time a user signs in to your app, and the user can edit it before
	/// sharing.
	/// </remarks>
	public bool RequestFullName { get; init; }

	/// <summary>
	/// Gets a value indicating whether to ask the user for their email address. The default is
	/// <see langword="false"/>.
	/// </summary>
	/// <remarks>
	/// Apple shares the email address only the first time a user signs in to your app. The user can choose to hide
	/// their address, and your app then gets a private relay address that forwards to it.
	/// </remarks>
	public bool RequestEmail { get; init; }
}
