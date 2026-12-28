namespace Mauimazing.SignInWithApple.Tests;

public sealed class MauiAppBuilderExtensionsTests
{
	[Fact]
	public void UseMauimazingSignInWithApple_NullBuilder_Throws() =>
		Assert.Throws<ArgumentNullException>(() => MauiAppBuilderExtensions.UseMauimazingSignInWithApple(null!));

	[Fact]
	public void UseMauimazingSignInWithApple_ReturnsSameBuilder()
	{
		var builder = MauiApp.CreateBuilder(useDefaults: false);

		Assert.Same(builder, builder.UseMauimazingSignInWithApple());
	}
}
