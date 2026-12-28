using Microsoft.Maui.ApplicationModel;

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

	[Fact]
	public void SignInAsync_NullOptions_ThrowsBeforeReturningTask() =>
		Assert.Throws<ArgumentNullException>("options", () => { _ = AppleSignIn.Default.SignInAsync(null!, TestContext.Current.CancellationToken); });

	[Fact]
	public void SignInAsync_NullOptionsAndCanceledToken_ThrowsArgumentNullException()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		cancellationTokenSource.Cancel();

		Assert.Throws<ArgumentNullException>("options", () => { _ = AppleSignIn.Default.SignInAsync(null!, cancellationTokenSource.Token); });
	}

	[Fact]
	public async Task SignInAsync_CanceledToken_ReturnsCanceledTask()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		var task = AppleSignIn.Default.SignInAsync(cancellationTokenSource.Token);

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
	}

	[Fact]
	public async Task SignInAsync_WithOptionsAndCanceledToken_ReturnsCanceledTask()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		var task = AppleSignIn.Default.SignInAsync(new AppleSignInOptions { RequestEmail = true }, cancellationTokenSource.Token);

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
	}

	[Fact]
	public async Task SignInAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupported() =>
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			AppleSignIn.Default.SignInAsync(TestContext.Current.CancellationToken));

	[Fact]
	public async Task SignInAsync_WithOptionsOnPlatformNeutralTarget_ThrowsFeatureNotSupported() =>
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			AppleSignIn.Default.SignInAsync(new AppleSignInOptions { RequestFullName = true, RequestEmail = true }, TestContext.Current.CancellationToken));

	private sealed class FakeAppleSignIn : IAppleSignIn
	{
		public bool IsSupported => true;

		public Task<AppleSignInResult> SignInAsync(CancellationToken cancellationToken = default) =>
			SignInAsync(new AppleSignInOptions(), cancellationToken);

		public Task<AppleSignInResult> SignInAsync(AppleSignInOptions options, CancellationToken cancellationToken = default) =>
			Task.FromResult(new AppleSignInResult("user", "token"));
	}
}
