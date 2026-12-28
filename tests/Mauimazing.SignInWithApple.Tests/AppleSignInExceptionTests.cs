namespace Mauimazing.SignInWithApple.Tests;

public sealed class AppleSignInExceptionTests
{
	[Fact]
	public void Constructor_WithoutError_HasUnknownError()
	{
		Assert.Equal(AppleSignInError.Unknown, new AppleSignInException().Error);
		Assert.Equal(AppleSignInError.Unknown, new AppleSignInException("message").Error);
		Assert.Equal(AppleSignInError.Unknown, new AppleSignInException("message", new InvalidOperationException()).Error);
	}

	[Fact]
	public void Constructor_WithMessageAndInnerException_SetsThem()
	{
		var innerException = new InvalidOperationException();

		var exception = new AppleSignInException("message", innerException);

		Assert.Equal("message", exception.Message);
		Assert.Same(innerException, exception.InnerException);
	}

	[Fact]
	public void Constructor_WithError_SetsErrorAndMessage()
	{
		var exception = new AppleSignInException(AppleSignInError.Failed, "message");

		Assert.Equal(AppleSignInError.Failed, exception.Error);
		Assert.Equal("message", exception.Message);
		Assert.Null(exception.InnerException);
	}

	[Fact]
	public void Constructor_WithErrorAndInnerException_SetsAll()
	{
		var innerException = new InvalidOperationException();

		var exception = new AppleSignInException(AppleSignInError.InvalidResponse, "message", innerException);

		Assert.Equal(AppleSignInError.InvalidResponse, exception.Error);
		Assert.Equal("message", exception.Message);
		Assert.Same(innerException, exception.InnerException);
	}
}
