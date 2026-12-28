namespace Mauimazing.SignInWithApple.Tests;

public sealed class AppleAuthorizationErrorTests
{
	[Fact]
	public void IsCancellation_CanceledCode_IsTrue() =>
		Assert.True(AppleAuthorizationError.IsCancellation(1001));

	[Theory]
	[InlineData(null)]
	[InlineData(0L)]
	[InlineData(1000L)]
	[InlineData(1002L)]
	[InlineData(1003L)]
	[InlineData(1004L)]
	public void IsCancellation_OtherCodes_IsFalse(long? code) =>
		Assert.False(AppleAuthorizationError.IsCancellation(code));

	[Theory]
	[InlineData(1000L, AppleSignInError.Unknown)]
	[InlineData(1002L, AppleSignInError.InvalidResponse)]
	[InlineData(1003L, AppleSignInError.NotHandled)]
	[InlineData(1004L, AppleSignInError.Failed)]
	[InlineData(1005L, AppleSignInError.Unknown)]
	[InlineData(4711L, AppleSignInError.Unknown)]
	public void CreateException_AuthorizationErrorCode_MapsToError(long code, AppleSignInError expected)
	{
		var exception = AppleAuthorizationError.CreateException(code, "description");

		Assert.Equal(expected, exception.Error);
	}

	[Fact]
	public void CreateException_ErrorOfAnotherDomain_IsUnknown()
	{
		var exception = AppleAuthorizationError.CreateException(null, "description");

		Assert.Equal(AppleSignInError.Unknown, exception.Error);
	}

	[Fact]
	public void CreateException_WithCodeAndDescription_AddsBothToMessage()
	{
		var exception = AppleAuthorizationError.CreateException(1004, " The operation couldn't be completed. ");

		Assert.EndsWith("(AuthenticationServices error 1004: The operation couldn't be completed.)", exception.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public void CreateException_WithoutDescription_AddsOnlyCodeToMessage(string? description)
	{
		var exception = AppleAuthorizationError.CreateException(1002, description);

		Assert.EndsWith("(AuthenticationServices error 1002)", exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void CreateException_WithoutCode_AddsOnlyDescriptionToMessage()
	{
		var exception = AppleAuthorizationError.CreateException(null, "description");

		Assert.EndsWith("(description)", exception.Message, StringComparison.Ordinal);
		Assert.DoesNotContain("AuthenticationServices error", exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void CreateException_WithoutCodeAndDescription_HasPlainMessage()
	{
		var exception = AppleAuthorizationError.CreateException(null, null);

		Assert.Equal("Sign in with Apple failed.", exception.Message);
	}

	[Fact]
	public void CreateException_UnspecifiedError_HintsAtSetup()
	{
		var exception = AppleAuthorizationError.CreateException(1000, null);

		Assert.Contains("Sign in with Apple capability", exception.Message, StringComparison.Ordinal);
	}

	[Fact]
	public void CreateException_UnrecognizedCode_DoesNotHintAtSetup()
	{
		var exception = AppleAuthorizationError.CreateException(1005, null);

		Assert.DoesNotContain("capability", exception.Message, StringComparison.Ordinal);
	}
}
