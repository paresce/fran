namespace Fran.Components;

/// <summary>
/// The three universal Paresce ecosystem authentication access topologies.
/// Controls canonical default wording, guest browsing actions, and post-logout navigation.
/// </summary>
public enum FaAuthTopology
{
    /// <summary>
    /// Entire site requires authentication. No guest browsing link is shown on login,
    /// and no return-home button is shown on post-logout or failure screens (preventing bounce loops).
    /// </summary>
    GatedSite,

    /// <summary>
    /// Public-facing site open to everyone with or without an account (e.g. Eamon).
    /// Offers "Continue without an account" on login and "Return to {AppName}" on post-logout and error screens.
    /// </summary>
    OpenSite,

    /// <summary>
    /// Open site where a specific page or action requires authentication.
    /// Offers "Back to {AppName}" on login and "Return to {AppName}" on post-logout and error screens.
    /// </summary>
    PageGated
}

/// <summary>
/// Identifies who is signing in to the application, driving audience-appropriate wording
/// and optional staff sign-in controls on <see cref="FaLoginCard"/>.
/// </summary>
public enum FaAuthAudience
{
    /// <summary>
    /// Public consumer application (e.g. Eamon, Vince, DamagedGoods) where anyone creates
    /// and uses their own secure email account to protect their personal data.
    /// Never tells users they need a "Paresce account".
    /// </summary>
    Consumer,

    /// <summary>
    /// Dedicated B2B / client portal location where invited clients sign in with their client account.
    /// </summary>
    Client,

    /// <summary>
    /// Internal Paresce employee application (e.g. Paresce root ops) authenticated directly
    /// against the Paresce Workforce Entra ID tenant.
    /// </summary>
    Employee
}

/// <summary>
/// Controls whether <see cref="FaLoginCard"/> presents the Sign-in (<c>/login</c>)
/// or self-service Sign-up (<c>/signup</c>) experience for consumer apps.
/// </summary>
public enum FaAuthMode
{
    /// <summary>Standard sign-in view (<c>/login</c>).</summary>
    SignIn,

    /// <summary>Dedicated self-service account creation view (<c>/signup</c>) for public consumer apps.</summary>
    SignUp
}

/// <summary>
/// Lifecycle status rendered by <see cref="FaAuthStatusCard"/> inside Blazor's
/// <c>RemoteAuthenticatorView</c> (<c>/authentication/{action}</c>).
/// </summary>
public enum FaAuthStatusKind
{
    /// <summary>Redirecting to or completing sign-in (<c>authentication/login</c>, <c>login-callback</c>).</summary>
    SigningIn,

    /// <summary>Signing out or completing sign-out (<c>authentication/logout</c>, <c>logout-callback</c>).</summary>
    SigningOut,

    /// <summary>Sign-in failed or was cancelled (<c>authentication/login-failed</c>).</summary>
    LoginFailed,

    /// <summary>Sign-out encountered an error (<c>authentication/logout-failed</c>).</summary>
    LogoutFailed
}
