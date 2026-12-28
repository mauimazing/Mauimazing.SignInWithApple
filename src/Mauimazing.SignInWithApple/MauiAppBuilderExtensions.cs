using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Mauimazing.SignInWithApple;

/// <summary>
/// Extension methods for registering Mauimazing.SignInWithApple with a <see cref="MauiAppBuilder"/>.
/// </summary>
public static class MauiAppBuilderExtensions
{
	/// <summary>
	/// Registers <see cref="IAppleSignIn"/> as a singleton that resolves to <see cref="AppleSignIn.Default"/>.
	/// </summary>
	/// <param name="builder">The <see cref="MauiAppBuilder"/> to configure.</param>
	/// <returns>The same <paramref name="builder"/> instance, so calls can be chained.</returns>
	/// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
	public static MauiAppBuilder UseMauimazingSignInWithApple(this MauiAppBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);

		builder.Services.TryAddSingleton(static _ => AppleSignIn.Default);

		return builder;
	}
}
