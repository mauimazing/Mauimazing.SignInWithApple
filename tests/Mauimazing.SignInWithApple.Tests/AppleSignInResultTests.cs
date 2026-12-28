using System.Text;

namespace Mauimazing.SignInWithApple.Tests;

public sealed class AppleSignInResultTests
{
	private static readonly byte[] _identityToken = Encoding.UTF8.GetBytes("header.payload.signature");

	private static readonly byte[] _authorizationCode = Encoding.UTF8.GetBytes("code-123");

	[Fact]
	public void Constructor_WithAllValues_SetsProperties()
	{
		var result = new AppleSignInResult("user", "token", "code", "ada@example.com", "Ada", "Lovelace");

		Assert.Equal("user", result.UserId);
		Assert.Equal("token", result.IdentityToken);
		Assert.Equal("code", result.AuthorizationCode);
		Assert.Equal("ada@example.com", result.Email);
		Assert.Equal("Ada", result.GivenName);
		Assert.Equal("Lovelace", result.FamilyName);
	}

	[Fact]
	public void Constructor_WithRequiredValuesOnly_HasNoOptionalValues()
	{
		var result = new AppleSignInResult("user", "token");

		Assert.Null(result.AuthorizationCode);
		Assert.Null(result.Email);
		Assert.Null(result.GivenName);
		Assert.Null(result.FamilyName);
	}

	[Fact]
	public void Constructor_NullUserId_Throws() =>
		Assert.Throws<ArgumentNullException>("userId", () => new AppleSignInResult(null!, "token"));

	[Fact]
	public void Constructor_EmptyUserId_Throws() =>
		Assert.Throws<ArgumentException>("userId", () => new AppleSignInResult(string.Empty, "token"));

	[Fact]
	public void Constructor_NullIdentityToken_Throws() =>
		Assert.Throws<ArgumentNullException>("identityToken", () => new AppleSignInResult("user", null!));

	[Fact]
	public void Constructor_EmptyIdentityToken_Throws() =>
		Assert.Throws<ArgumentException>("identityToken", () => new AppleSignInResult("user", string.Empty));

	[Fact]
	public void ToString_DoesNotRevealTokens()
	{
		var text = new AppleSignInResult("user", "secret-token", "secret-code").ToString();

		Assert.DoesNotContain("secret-token", text, StringComparison.Ordinal);
		Assert.DoesNotContain("secret-code", text, StringComparison.Ordinal);
	}

	[Fact]
	public void FromCredential_WithAllValues_DecodesTokensAsUtf8()
	{
		var result = AppleSignInResult.FromCredential("user", _identityToken, _authorizationCode, "ada@example.com", "Ada", "Lovelace");

		Assert.Equal("user", result.UserId);
		Assert.Equal("header.payload.signature", result.IdentityToken);
		Assert.Equal("code-123", result.AuthorizationCode);
		Assert.Equal("ada@example.com", result.Email);
		Assert.Equal("Ada", result.GivenName);
		Assert.Equal("Lovelace", result.FamilyName);
	}

	[Fact]
	public void FromCredential_WithoutAuthorizationCode_HasNoAuthorizationCode()
	{
		var result = AppleSignInResult.FromCredential("user", _identityToken, default, null, null, null);

		Assert.Null(result.AuthorizationCode);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public void FromCredential_MissingNameAndEmail_ReturnsNull(string? value)
	{
		var result = AppleSignInResult.FromCredential("user", _identityToken, _authorizationCode, value, value, value);

		Assert.Null(result.Email);
		Assert.Null(result.GivenName);
		Assert.Null(result.FamilyName);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	public void FromCredential_MissingUserId_ThrowsInvalidResponse(string? userId)
	{
		var exception = Assert.Throws<AppleSignInException>(() =>
			AppleSignInResult.FromCredential(userId, _identityToken, _authorizationCode, null, null, null));

		Assert.Equal(AppleSignInError.InvalidResponse, exception.Error);
	}

	[Fact]
	public void FromCredential_MissingIdentityToken_ThrowsInvalidResponse()
	{
		var exception = Assert.Throws<AppleSignInException>(() =>
			AppleSignInResult.FromCredential("user", default, _authorizationCode, null, null, null));

		Assert.Equal(AppleSignInError.InvalidResponse, exception.Error);
	}

	[Fact]
	public void FromCredential_NullTokenArrays_AreTreatedAsMissing()
	{
		byte[]? identityToken = null;

		var exception = Assert.Throws<AppleSignInException>(() =>
			AppleSignInResult.FromCredential("user", identityToken, null, null, null, null));

		Assert.Equal(AppleSignInError.InvalidResponse, exception.Error);
	}
}
