namespace Mauimazing.SignInWithApple.Tests;

public sealed class AppleSignInTests : IDisposable
{
	public void Dispose() => AppleSignIn.SetDefault(null);

	[Fact]
	public void Default_ReturnsSameInstance()
	{
		var first = AppleSignIn.Default;
		var second = AppleSignIn.Default;

		Assert.Same(first, second);
	}

	[Fact]
	public void Default_OnPlatformNeutralTarget_IsNotSupported() =>
		Assert.False(AppleSignIn.Default.IsSupported);

	[Fact]
	public void SetDefault_ReplacesDefaultImplementation()
	{
		var fake = new FakeAppleSignIn();

		AppleSignIn.SetDefault(fake);

		Assert.Same(fake, AppleSignIn.Default);
	}

	[Fact]
	public void UseMauimazingSignInWithApple_RegistersDefaultAsSingleton()
	{
		var fake = new FakeAppleSignIn();
		AppleSignIn.SetDefault(fake);

		var builder = MauiApp.CreateBuilder(useDefaults: false).UseMauimazingSignInWithApple();
		using var services = builder.Services.BuildServiceProvider();

		Assert.Same(fake, services.GetRequiredService<IAppleSignIn>());
	}

	private sealed class FakeAppleSignIn : IAppleSignIn
	{
		public bool IsSupported => true;
	}
}
