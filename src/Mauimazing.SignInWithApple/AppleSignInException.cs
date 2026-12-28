namespace Mauimazing.SignInWithApple;

/// <summary>
/// The exception that is thrown when Apple can't sign the user in.
/// </summary>
/// <remarks>
/// <see cref="Error"/> tells you why the sign-in failed. A user who closes the sheet without signing in doesn't cause
/// this exception but an <see cref="OperationCanceledException"/>.
/// </remarks>
public sealed class AppleSignInException : Exception
{
	/// <summary>
	/// Initializes a new instance of the <see cref="AppleSignInException"/> class.
	/// </summary>
	public AppleSignInException()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="AppleSignInException"/> class with an error message.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	public AppleSignInException(string? message)
		: base(message)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="AppleSignInException"/> class with an error message and the
	/// exception that caused it.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	/// <param name="innerException">The exception that caused this exception, or <see langword="null"/>.</param>
	public AppleSignInException(string? message, Exception? innerException)
		: base(message, innerException)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="AppleSignInException"/> class with the reason of the failure and
	/// an error message.
	/// </summary>
	/// <param name="error">The reason the sign-in failed.</param>
	/// <param name="message">The message that describes the error.</param>
	public AppleSignInException(AppleSignInError error, string? message)
		: base(message)
	{
		Error = error;
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="AppleSignInException"/> class with the reason of the failure, an
	/// error message and the exception that caused it.
	/// </summary>
	/// <param name="error">The reason the sign-in failed.</param>
	/// <param name="message">The message that describes the error.</param>
	/// <param name="innerException">The exception that caused this exception, or <see langword="null"/>.</param>
	public AppleSignInException(AppleSignInError error, string? message, Exception? innerException)
		: base(message, innerException)
	{
		Error = error;
	}

	/// <summary>
	/// Gets the reason the sign-in failed.
	/// </summary>
	public AppleSignInError Error { get; }
}
