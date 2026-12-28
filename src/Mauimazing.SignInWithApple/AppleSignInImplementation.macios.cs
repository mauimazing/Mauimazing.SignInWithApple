using AuthenticationServices;

namespace Mauimazing.SignInWithApple;

internal sealed partial class AppleSignInImplementation
{
	private static AuthorizationSession? _session;

	public bool IsSupported => true;

	private static partial Task<AppleSignInResult> SignInOnMainThreadAsync(AppleSignInOptions options, CancellationToken cancellationToken)
	{
		if (Volatile.Read(ref _session) is not null)
		{
			throw new InvalidOperationException("Another sign-in with Apple is still in progress.");
		}

		var window = FindKeyWindow()
			?? throw new InvalidOperationException("The app has no window to show the Sign in with Apple sheet in.");

		using var provider = new ASAuthorizationAppleIdProvider();
		using var request = provider.CreateRequest();
		request.RequestedScopes = GetScopes(options);

		var session = new AuthorizationSession(request, window);
		Volatile.Write(ref _session, session);

		return session.RunAsync(cancellationToken);
	}

	private static ASAuthorizationScope[] GetScopes(AppleSignInOptions options) =>
		(options.RequestFullName, options.RequestEmail) switch
		{
			(true, true) => [ASAuthorizationScope.FullName, ASAuthorizationScope.Email],
			(true, false) => [ASAuthorizationScope.FullName],
			(false, true) => [ASAuthorizationScope.Email],
			_ => [],
		};

	private static UIWindow? FindKeyWindow()
	{
		UIWindow? fallback = null;

		foreach (var scene in UIApplication.SharedApplication.ConnectedScenes)
		{
			if (scene is not UIWindowScene windowScene)
			{
				continue;
			}

			var window = windowScene.KeyWindow ?? windowScene.Windows.FirstOrDefault();

			if (window is null)
			{
				continue;
			}

			if (windowScene.ActivationState == UISceneActivationState.ForegroundActive)
			{
				return window;
			}

			fallback ??= window;
		}

		return fallback;
	}

	private sealed class AuthorizationSession : NSObject, IASAuthorizationControllerDelegate, IASAuthorizationControllerPresentationContextProviding
	{
		private readonly TaskCompletionSource<AppleSignInResult> _completion = new(TaskCreationOptions.RunContinuationsAsynchronously);

		private readonly ASAuthorizationController _controller;

		private readonly UIWindow _window;

		private CancellationTokenRegistration _cancellation;

		public AuthorizationSession(ASAuthorizationRequest request, UIWindow window)
		{
			_window = window;
			_controller = new ASAuthorizationController([request])
			{
				Delegate = this,
				PresentationContextProvider = this,
			};
		}

		public Task<AppleSignInResult> RunAsync(CancellationToken cancellationToken)
		{
			_cancellation = cancellationToken.Register(() => Cancel(cancellationToken));

			if (_completion.Task.IsCompleted)
			{
				return _completion.Task;
			}

			try
			{
				_controller.PerformRequests();
			}
			catch
			{
				Finish();
				throw;
			}

			return _completion.Task;
		}

		[Export("authorizationController:didCompleteWithAuthorization:")]
		public void DidComplete(ASAuthorizationController controller, ASAuthorization authorization)
		{
			Finish();

			try
			{
				_completion.TrySetResult(ReadResult(authorization));
			}
			catch (Exception exception)
			{
				_completion.TrySetException(exception);
			}
		}

		[Export("authorizationController:didCompleteWithError:")]
		public void DidComplete(ASAuthorizationController controller, NSError error)
		{
			Finish();

			long? code = error.Domain == ASAuthorizationError.Unknown.GetDomain() ? (long)error.Code : null;

			if (AppleAuthorizationError.IsCancellation(code))
			{
				_completion.TrySetCanceled();
			}
			else
			{
				_completion.TrySetException(AppleAuthorizationError.CreateException(code, error.LocalizedDescription));
			}
		}

		public UIWindow GetPresentationAnchor(ASAuthorizationController controller) => _window;

		private static AppleSignInResult ReadResult(ASAuthorization authorization)
		{
			if (authorization.GetCredential<ASAuthorizationAppleIdCredential>() is not { } credential)
			{
				throw new AppleSignInException(AppleSignInError.InvalidResponse, "Apple returned no Apple Account credential.");
			}

			var name = credential.FullName;

			return AppleSignInResult.FromCredential(
				credential.User,
				credential.IdentityToken?.ToArray(),
				credential.AuthorizationCode?.ToArray(),
				credential.Email,
				name?.GivenName,
				name?.FamilyName);
		}

		private void Cancel(CancellationToken cancellationToken)
		{
			if (_completion.TrySetCanceled(cancellationToken))
			{
				Release();
				MainThread.BeginInvokeOnMainThread(CloseSheet);
			}
		}

		private void CloseSheet()
		{
			if (OperatingSystem.IsIOSVersionAtLeast(16) || OperatingSystem.IsMacCatalystVersionAtLeast(16))
			{
				_controller.Cancel();
			}
		}

		private void Finish()
		{
			_cancellation.Dispose();
			Release();
		}

		private void Release() => Interlocked.CompareExchange(ref _session, null, this);
	}
}
