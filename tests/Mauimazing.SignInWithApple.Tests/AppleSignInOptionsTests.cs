namespace Mauimazing.SignInWithApple.Tests;

public sealed class AppleSignInOptionsTests
{
	[Fact]
	public void Constructor_ByDefault_RequestsNothing()
	{
		var options = new AppleSignInOptions();

		Assert.False(options.RequestFullName);
		Assert.False(options.RequestEmail);
	}

	[Fact]
	public void With_ChangesOnlyTheGivenOption()
	{
		var options = new AppleSignInOptions { RequestFullName = true };

		var variation = options with { RequestEmail = true };

		Assert.True(variation.RequestFullName);
		Assert.True(variation.RequestEmail);
		Assert.False(options.RequestEmail);
	}

	[Fact]
	public void Equals_SameValues_AreEqual() =>
		Assert.Equal(
			new AppleSignInOptions { RequestFullName = true, RequestEmail = true },
			new AppleSignInOptions { RequestFullName = true, RequestEmail = true });
}
