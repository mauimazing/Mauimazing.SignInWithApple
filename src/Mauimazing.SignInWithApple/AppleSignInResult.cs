using System.Text;

namespace Mauimazing.SignInWithApple;

/// <summary>
/// The result of a sign-in with <see cref="IAppleSignIn"/>: who the user is, and the tokens that your server
/// verifies.
/// </summary>
/// <remarks>
/// The app can't judge the tokens itself, because a tampered app could fake the answer. Send
/// <see cref="IdentityToken"/> to your server, and trust <see cref="UserId"/> only after your server has verified the
/// token.
/// </remarks>
public sealed class AppleSignInResult
{
	/// <summary>
	/// Initializes a new instance of the <see cref="AppleSignInResult"/> class.
	/// </summary>
	/// <param name="userId">The identifier that Apple gives the user for your apps.</param>
	/// <param name="identityToken">The identity token, a JSON Web Token that Apple signed.</param>
	/// <param name="authorizationCode">
	/// The code that your server exchanges for tokens, or <see langword="null"/> when Apple sent none.
	/// </param>
	/// <param name="email">The email address that the user shared, or <see langword="null"/>.</param>
	/// <param name="givenName">The given name that the user shared, or <see langword="null"/>.</param>
	/// <param name="familyName">The family name that the user shared, or <see langword="null"/>.</param>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="userId"/> or <paramref name="identityToken"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="ArgumentException">
	/// <paramref name="userId"/> or <paramref name="identityToken"/> is empty.
	/// </exception>
	public AppleSignInResult(
		string userId,
		string identityToken,
		string? authorizationCode = null,
		string? email = null,
		string? givenName = null,
		string? familyName = null)
	{
		ArgumentException.ThrowIfNullOrEmpty(userId);
		ArgumentException.ThrowIfNullOrEmpty(identityToken);

		UserId = userId;
		IdentityToken = identityToken;
		AuthorizationCode = authorizationCode;
		Email = email;
		GivenName = givenName;
		FamilyName = familyName;
	}

	/// <summary>
	/// Gets the identifier that Apple gives the user for your apps.
	/// </summary>
	/// <remarks>
	/// The identifier stays the same every time the user signs in, and is the same in all apps of your developer
	/// team. It is the <c>sub</c> claim of <see cref="IdentityToken"/>.
	/// </remarks>
	public string UserId { get; }

	/// <summary>
	/// Gets the identity token, a JSON Web Token (JWT) that Apple signed and that your server verifies.
	/// </summary>
	/// <remarks>
	/// Your server checks the signature with Apple's public keys, that the token was issued by
	/// <c>https://appleid.apple.com</c> for the bundle identifier of your app, and that it hasn't expired.
	/// </remarks>
	public string IdentityToken { get; }

	/// <summary>
	/// Gets the authorization code, which your server can exchange with Apple for tokens of its own, or
	/// <see langword="null"/> when Apple sent none.
	/// </summary>
	/// <remarks>
	/// The code works only once and only for five minutes, so send it to your server straight away.
	/// </remarks>
	public string? AuthorizationCode { get; }

	/// <summary>
	/// Gets the email address that the user shared, or <see langword="null"/>.
	/// </summary>
	/// <remarks>
	/// Apple shares the address only when you ask for it with <see cref="AppleSignInOptions.RequestEmail"/>, and only
	/// the first time the user signs in to your app. It can be a private relay address that forwards to the user's
	/// own.
	/// </remarks>
	public string? Email { get; }

	/// <summary>
	/// Gets the given name that the user shared, or <see langword="null"/>.
	/// </summary>
	/// <remarks>
	/// Apple shares the name only when you ask for it with <see cref="AppleSignInOptions.RequestFullName"/>, and only
	/// the first time the user signs in to your app.
	/// </remarks>
	public string? GivenName { get; }

	/// <summary>
	/// Gets the family name that the user shared, or <see langword="null"/>.
	/// </summary>
	/// <remarks>
	/// Apple shares the name only when you ask for it with <see cref="AppleSignInOptions.RequestFullName"/>, and only
	/// the first time the user signs in to your app.
	/// </remarks>
	public string? FamilyName { get; }

	internal static AppleSignInResult FromCredential(
		string? userId,
		ReadOnlySpan<byte> identityToken,
		ReadOnlySpan<byte> authorizationCode,
		string? email,
		string? givenName,
		string? familyName)
	{
		if (string.IsNullOrEmpty(userId))
		{
			throw new AppleSignInException(AppleSignInError.InvalidResponse, "Apple returned a credential without a user identifier.");
		}

		if (identityToken.IsEmpty)
		{
			throw new AppleSignInException(AppleSignInError.InvalidResponse, "Apple returned a credential without an identity token.");
		}

		return new AppleSignInResult(
			userId,
			Encoding.UTF8.GetString(identityToken),
			authorizationCode.IsEmpty ? null : Encoding.UTF8.GetString(authorizationCode),
			NullIfEmpty(email),
			NullIfEmpty(givenName),
			NullIfEmpty(familyName));
	}

	private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
