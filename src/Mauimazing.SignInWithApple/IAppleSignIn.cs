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

	/// <summary>
	/// Shows the Sign in with Apple sheet of the system and signs the user in, without asking for their name or email
	/// address.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the sign-in.</param>
	/// <returns>The user identifier and the identity token that your server verifies.</returns>
	/// <remarks>
	/// This overload uses the default <see cref="AppleSignInOptions"/>. See
	/// <see cref="SignInAsync(AppleSignInOptions, CancellationToken)"/> for how the sign-in works.
	/// </remarks>
	/// <exception cref="FeatureNotSupportedException">
	/// Sign in with Apple isn't available on this device. <see cref="IsSupported"/> is <see langword="false"/>.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// Another sign-in is still in progress, or the app has no window to show the sheet in.
	/// </exception>
	/// <exception cref="AppleSignInException">
	/// Apple couldn't sign the user in. <see cref="AppleSignInException.Error"/> tells you why.
	/// </exception>
	/// <exception cref="OperationCanceledException">
	/// The user closed the sheet without signing in, or <paramref name="cancellationToken"/> was canceled.
	/// </exception>
	Task<AppleSignInResult> SignInAsync(CancellationToken cancellationToken = default);

	/// <summary>
	/// Shows the Sign in with Apple sheet of the system and signs the user in.
	/// </summary>
	/// <param name="options">What to ask the user to share with your app.</param>
	/// <param name="cancellationToken">A token to cancel the sign-in.</param>
	/// <returns>
	/// The user identifier and the identity token that your server verifies, with the name and email address that the
	/// user shared.
	/// </returns>
	/// <remarks>
	/// <para>
	/// The app can't judge the identity token itself, because a tampered app could fake the answer. Send
	/// <see cref="AppleSignInResult.IdentityToken"/> to your server, which verifies it with Apple's public keys and
	/// then trusts <see cref="AppleSignInResult.UserId"/>.
	/// </para>
	/// <para>
	/// Apple shares the name and the email address only the first time a user signs in to your app. Later sign-ins
	/// return <see langword="null"/> for them, so store them when you get them.
	/// </para>
	/// <para>
	/// Your app needs the Sign in with Apple capability, which adds the entitlement
	/// <c>com.apple.developer.applesignin</c>. Without it, Apple refuses the request.
	/// </para>
	/// <para>
	/// You can call this method from any thread. Only one sign-in can run at a time. Canceling
	/// <paramref name="cancellationToken"/> ends the sign-in at once. On iOS 16 and Mac Catalyst 16 and later, the
	/// plugin also asks the system to close its sheet. If the system leaves the sheet open, the plugin ignores what
	/// the user does in it.
	/// </para>
	/// </remarks>
	/// <exception cref="ArgumentNullException"><paramref name="options"/> is <see langword="null"/>.</exception>
	/// <exception cref="FeatureNotSupportedException">
	/// Sign in with Apple isn't available on this device. <see cref="IsSupported"/> is <see langword="false"/>.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// Another sign-in is still in progress, or the app has no window to show the sheet in.
	/// </exception>
	/// <exception cref="AppleSignInException">
	/// Apple couldn't sign the user in. <see cref="AppleSignInException.Error"/> tells you why.
	/// </exception>
	/// <exception cref="OperationCanceledException">
	/// The user closed the sheet without signing in, or <paramref name="cancellationToken"/> was canceled.
	/// </exception>
	Task<AppleSignInResult> SignInAsync(AppleSignInOptions options, CancellationToken cancellationToken = default);
}
