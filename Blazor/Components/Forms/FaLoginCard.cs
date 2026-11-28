using Fran.Rendering;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace Fran.Components;

/// <summary>
/// The standard Paresce ecosystem login card component.
/// Supports Logged-Out, Logged-In, and Access-Restricted states across all three universal
/// access topologies (<see cref="FaAuthTopology.GatedSite"/>, <see cref="FaAuthTopology.OpenSite"/>,
/// and <see cref="FaAuthTopology.PageGated"/>) with canonical Paresce copy and visual tokens.
/// </summary>
public sealed class FaLoginCard : ComponentBase
{
    [Parameter, EditorRequired] public string AppName { get; set; } = "";
    [Parameter] public string? AppSubtitle { get; set; }
    [Parameter] public string? LogoUri { get; set; }

    /// <summary>
    /// Controls canonical default wording and guest browsing visibility.
    /// Defaults to <see cref="FaAuthTopology.GatedSite"/>.
    /// </summary>
    [Parameter] public FaAuthTopology Topology { get; set; } = FaAuthTopology.GatedSite;

    /// <summary>
    /// Controls who signs in (Consumer, Client, or Employee), ensuring consumer apps
    /// never tell external users they need a Paresce account.
    /// Defaults to <see cref="FaAuthAudience.Consumer"/>.
    /// </summary>
    [Parameter] public FaAuthAudience Audience { get; set; } = FaAuthAudience.Consumer;

    /// <summary>
    /// Controls whether the card renders the standard Sign-in experience (<see cref="FaAuthMode.SignIn"/>)
    /// or the dedicated self-service Sign-up experience (<see cref="FaAuthMode.SignUp"/>) for consumer apps.
    /// </summary>
    [Parameter] public FaAuthMode Mode { get; set; } = FaAuthMode.SignIn;

    /// <summary>
    /// Optional explicit override for rendering the self-service "Create account" sign-up action
    /// on unauthenticated <see cref="FaAuthAudience.Consumer"/> sign-in cards.
    /// When null, renders automatically for <see cref="FaAuthAudience.Consumer"/> in <see cref="FaAuthMode.SignIn"/>
    /// whenever <see cref="OnSignUp"/> or <see cref="SignUpHref"/> is provided.
    /// </summary>
    [Parameter] public bool? ShowSignUp { get; set; }
    [Parameter] public string? SignUpHref { get; set; }
    [Parameter] public string SignUpButtonText { get; set; } = "Create account";
    [Parameter] public EventCallback OnSignUp { get; set; }

    /// <summary>
    /// Link target used in <see cref="FaAuthMode.SignUp"/> for returning users ("Already have an account? Sign in").
    /// </summary>
    [Parameter] public string SignInHref { get; set; } = "login";
    [Parameter] public string SwitchToSignInText { get; set; } = "Already have an account? Sign in";

    /// <summary>
    /// Optional explicit override for rendering the subtle Paresce staff sign-in link
    /// on unauthenticated <see cref="FaAuthAudience.Consumer"/> or <see cref="FaAuthAudience.Client"/> cards.
    /// When null, renders automatically whenever <see cref="OnStaffSignIn"/> or <see cref="StaffSignInHref"/> is provided.
    /// </summary>
    [Parameter] public bool? ShowStaffSignIn { get; set; }
    [Parameter] public string? StaffSignInHref { get; set; }
    [Parameter] public string StaffSignInText { get; set; } = "Paresce staff sign in";
    [Parameter] public EventCallback OnStaffSignIn { get; set; }

    [Parameter] public string? StatusBadge { get; set; }
    [Parameter] public string? Title { get; set; }
    [Parameter] public string? Subtitle { get; set; }
    [Parameter] public string? ReturnUrl { get; set; }

    /// <summary>
    /// Optional explicit override for guest browsing visibility.
    /// When null, defaults to true for <see cref="FaAuthTopology.OpenSite"/> and <see cref="FaAuthTopology.PageGated"/>,
    /// and false for <see cref="FaAuthTopology.GatedSite"/>.
    /// </summary>
    [Parameter] public bool? AllowGuestBrowsing { get; set; }
    [Parameter] public string GuestHref { get; set; } = "/";
    [Parameter] public string? GuestButtonText { get; set; }
    [Parameter] public EventCallback OnGuestClick { get; set; }

    /// <summary>
    /// Whether the current session context is authenticated.
    /// </summary>
    [Parameter] public bool IsAuthenticated { get; set; }

    /// <summary>
    /// When true alongside <see cref="IsAuthenticated"/>, renders the canonical Access Restricted view
    /// informing the signed-in user their account does not yet have permission and offering "Sign out and switch account".
    /// </summary>
    [Parameter] public bool IsAccessDenied { get; set; }
    [Parameter] public string? AccessDeniedMessage { get; set; }

    [Parameter] public string? UserName { get; set; }
    [Parameter] public string? UserEmail { get; set; }
    [Parameter] public IEnumerable<string>? UserRoles { get; set; }

    [Parameter] public string HomeHref { get; set; } = "/";
    [Parameter] public string? ContinueButtonText { get; set; }

    [Parameter] public EventCallback OnSignIn { get; set; }
    [Parameter] public string SignInButtonText { get; set; } = "Sign in";
    [Parameter] public EventCallback OnSignOut { get; set; }
    [Parameter] public string? SignOutButtonText { get; set; }

    [Parameter] public RenderFragment? CustomActions { get; set; }
    [Parameter] public RenderFragment? FooterContent { get; set; }
    [Parameter] public bool WrapInContainer { get; set; } = true;
    [Parameter] public string? CssClass { get; set; }

    private bool EffectiveAllowGuestBrowsing =>
        AllowGuestBrowsing ?? (Audience != FaAuthAudience.Employee && Topology != FaAuthTopology.GatedSite);

    private bool EffectiveShowSignUp =>
        ShowSignUp ?? (Audience == FaAuthAudience.Consumer && Mode == FaAuthMode.SignIn && (OnSignUp.HasDelegate || !string.IsNullOrWhiteSpace(SignUpHref)));

    private bool EffectiveShowStaffSignIn =>
        ShowStaffSignIn ?? (Audience != FaAuthAudience.Employee && (OnStaffSignIn.HasDelegate || !string.IsNullOrWhiteSpace(StaffSignInHref)));

    private string ResolvedUnauthenticatedTitle => Title ?? (Mode == FaAuthMode.SignUp
        ? $"Create your {AppName} account"
        : Topology switch
        {
            FaAuthTopology.PageGated => "Sign in to continue",
            _ => $"Sign in to {AppName}"
        });

    private string ResolvedUnauthenticatedSubtitle => Subtitle ?? (Mode == FaAuthMode.SignUp
        ? "Use any email address to create your own secure account."
        : (Audience, Topology, EffectiveShowSignUp) switch
        {
            (FaAuthAudience.Employee, _, _) => "Sign in with your Paresce employee account to continue.",
            (FaAuthAudience.Client, FaAuthTopology.OpenSite, _) => $"Sign in with your client account to access {AppName}, or continue browsing public pages.",
            (FaAuthAudience.Client, FaAuthTopology.PageGated, _) => $"Sign in with your client account to access this page in {AppName}.",
            (FaAuthAudience.Client, _, _) => $"Sign in with your client account to access {AppName}.",
            (FaAuthAudience.Consumer, FaAuthTopology.OpenSite, true) => "Sign in or create an account to sync your personal data and preferences, or continue browsing without an account.",
            (FaAuthAudience.Consumer, FaAuthTopology.PageGated, true) => $"Sign in or create an account to access this page in {AppName}.",
            (FaAuthAudience.Consumer, _, true) => "Sign in or create an account to access your personal information.",
            (FaAuthAudience.Consumer, FaAuthTopology.OpenSite, false) => "Sign in to sync your personal data and preferences, or continue browsing without an account.",
            (FaAuthAudience.Consumer, FaAuthTopology.PageGated, false) => $"Sign in to access this page in {AppName}.",
            _ => "Sign in to access your account and personal information."
        });

    private string ResolvedGuestButtonText => GuestButtonText ?? Topology switch
    {
        FaAuthTopology.PageGated => $"Back to {AppName}",
        _ => "Continue without an account"
    };

    private string? ResolvedUnauthenticatedBadge => StatusBadge ?? (Audience, Topology) switch
    {
        (FaAuthAudience.Employee, _) => "Employee access",
        (_, FaAuthTopology.PageGated) => "Sign-in required",
        _ => null
    };

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        var seq = 0;

        if (WrapInContainer)
        {
            builder.OpenElement(seq++, "div");
            builder.AddAttribute(seq++, "class", "fa-login-wrapper");
        }

        builder.OpenElement(seq++, "div");
        builder.AddAttribute(seq++, "class", CssClassNames.Combine(
            "fa-login-card",
            IsAuthenticated ? "fa-login-card-authenticated" : null,
            IsAuthenticated && IsAccessDenied ? "fa-login-card-restricted" : null,
            CssClass));

        // Brand section
        RenderBrand(builder, ref seq);

        if (IsAuthenticated && IsAccessDenied)
        {
            RenderAccessDeniedView(builder, ref seq);
        }
        else if (IsAuthenticated)
        {
            RenderAuthenticatedView(builder, ref seq);
        }
        else
        {
            RenderUnauthenticatedView(builder, ref seq);
        }

        // Footer
        builder.OpenElement(seq++, "div");
        builder.AddAttribute(seq++, "class", "fa-login-footer");
        if (FooterContent is not null)
        {
            builder.AddContent(seq++, FooterContent);
        }
        else
        {
            builder.AddContent(seq++, $"© {DateTime.UtcNow.Year} Paresce. All rights reserved.");
        }
        builder.CloseElement();

        builder.CloseElement(); // fa-login-card

        if (WrapInContainer)
        {
            builder.CloseElement(); // fa-login-wrapper
        }
    }

    private void RenderBrand(RenderTreeBuilder builder, ref int seq)
    {
        builder.OpenElement(seq++, "div");
        builder.AddAttribute(seq++, "class", "fa-login-brand");

        if (!string.IsNullOrWhiteSpace(LogoUri))
        {
            builder.OpenElement(seq++, "img");
            builder.AddAttribute(seq++, "class", "fa-login-brand-logo");
            builder.AddAttribute(seq++, "src", LogoUri);
            builder.AddAttribute(seq++, "alt", AppName);
            builder.CloseElement();
        }

        builder.OpenElement(seq++, "span");
        builder.AddAttribute(seq++, "class", "fa-login-brand-name");
        builder.AddContent(seq++, AppName);
        builder.CloseElement();

        if (!string.IsNullOrWhiteSpace(AppSubtitle))
        {
            builder.OpenElement(seq++, "span");
            builder.AddAttribute(seq++, "class", "fa-login-brand-subtitle");
            builder.AddContent(seq++, AppSubtitle);
            builder.CloseElement();
        }

        builder.CloseElement();
    }

    private void RenderUnauthenticatedView(RenderTreeBuilder builder, ref int seq)
    {
        var badge = ResolvedUnauthenticatedBadge;
        if (!string.IsNullOrWhiteSpace(badge))
        {
            builder.OpenElement(seq++, "span");
            builder.AddAttribute(seq++, "class", "fa-login-status-pill");
            builder.AddContent(seq++, badge);
            builder.CloseElement();
        }

        builder.OpenElement(seq++, "h1");
        builder.AddAttribute(seq++, "class", "fa-login-title");
        builder.AddContent(seq++, ResolvedUnauthenticatedTitle);
        builder.CloseElement();

        builder.OpenElement(seq++, "p");
        builder.AddAttribute(seq++, "class", "fa-login-subtitle");
        builder.AddContent(seq++, ResolvedUnauthenticatedSubtitle);
        builder.CloseElement();

        builder.OpenElement(seq++, "div");
        builder.AddAttribute(seq++, "class", "fa-login-actions");

        if (Mode == FaAuthMode.SignUp)
        {
            // Primary Create account button (WCAG AAA/AA primary surface + text-on-primary)
            builder.OpenElement(seq++, "button");
            builder.AddAttribute(seq++, "type", "button");
            builder.AddAttribute(seq++, "class", "fa-btn fa-btn-primary fa-login-btn-entra fa-login-btn-signup");
            builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () =>
                OnSignUp.HasDelegate ? OnSignUp.InvokeAsync() : OnSignIn.InvokeAsync()));

            builder.OpenElement(seq++, "span");
            builder.AddAttribute(seq++, "class", "fa-login-ms-icon");
            builder.AddMarkupContent(seq++, "<svg viewBox=\"0 0 24 24\" width=\"18\" height=\"18\" aria-hidden=\"true\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"M16 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2\"/><circle cx=\"8.5\" cy=\"7\" r=\"4\"/><line x1=\"20\" y1=\"8\" x2=\"20\" y2=\"14\"/><line x1=\"23\" y1=\"11\" x2=\"17\" y2=\"11\"/></svg>");
            builder.CloseElement();

            builder.OpenElement(seq++, "span");
            builder.AddContent(seq++, SignUpButtonText);
            builder.CloseElement();

            builder.CloseElement(); // button

            // Returning user switch back to Sign in
            if (OnSignIn.HasDelegate)
            {
                builder.OpenElement(seq++, "button");
                builder.AddAttribute(seq++, "type", "button");
                builder.AddAttribute(seq++, "class", "fa-btn fa-btn-outline fa-login-switch-btn");
                builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => OnSignIn.InvokeAsync()));
                builder.AddContent(seq++, SwitchToSignInText);
                builder.CloseElement();
            }
            else if (!string.IsNullOrWhiteSpace(SignInHref))
            {
                builder.OpenElement(seq++, "a");
                builder.AddAttribute(seq++, "href", SignInHref);
                builder.AddAttribute(seq++, "class", "fa-btn fa-btn-outline fa-login-switch-btn");
                builder.AddContent(seq++, SwitchToSignInText);
                builder.CloseElement();
            }
        }
        else
        {
            // Primary Sign in button (WCAG AAA/AA primary surface + text-on-primary)
            builder.OpenElement(seq++, "button");
            builder.AddAttribute(seq++, "type", "button");
            builder.AddAttribute(seq++, "class", "fa-btn fa-btn-primary fa-login-btn-entra");
            builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => OnSignIn.InvokeAsync()));

            builder.OpenElement(seq++, "span");
            builder.AddAttribute(seq++, "class", "fa-login-ms-icon");
            builder.AddMarkupContent(seq++, "<svg viewBox=\"0 0 21 21\" width=\"17\" height=\"17\" aria-hidden=\"true\" fill=\"currentColor\"><rect x=\"1\" y=\"1\" width=\"9\" height=\"9\" fill=\"currentColor\"/><rect x=\"11\" y=\"1\" width=\"9\" height=\"9\" fill=\"currentColor\"/><rect x=\"1\" y=\"11\" width=\"9\" height=\"9\" fill=\"currentColor\"/><rect x=\"11\" y=\"11\" width=\"9\" height=\"9\" fill=\"currentColor\"/></svg>");
            builder.CloseElement();

            builder.OpenElement(seq++, "span");
            builder.AddContent(seq++, SignInButtonText);
            builder.CloseElement();

            builder.CloseElement(); // button

            // Secondary Create account button/link for Consumer self-service sign-up
            if (EffectiveShowSignUp)
            {
                if (OnSignUp.HasDelegate)
                {
                    builder.OpenElement(seq++, "button");
                    builder.AddAttribute(seq++, "type", "button");
                    builder.AddAttribute(seq++, "class", "fa-btn fa-btn-outline fa-login-signup-btn");
                    builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => OnSignUp.InvokeAsync()));

                    builder.OpenElement(seq++, "span");
                    builder.AddAttribute(seq++, "class", "fa-login-ms-icon");
                    builder.AddMarkupContent(seq++, "<svg viewBox=\"0 0 24 24\" width=\"17\" height=\"17\" aria-hidden=\"true\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"M16 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2\"/><circle cx=\"8.5\" cy=\"7\" r=\"4\"/><line x1=\"20\" y1=\"8\" x2=\"20\" y2=\"14\"/><line x1=\"23\" y1=\"11\" x2=\"17\" y2=\"11\"/></svg>");
                    builder.CloseElement();

                    builder.OpenElement(seq++, "span");
                    builder.AddContent(seq++, SignUpButtonText);
                    builder.CloseElement();

                    builder.CloseElement();
                }
                else if (!string.IsNullOrWhiteSpace(SignUpHref))
                {
                    builder.OpenElement(seq++, "a");
                    builder.AddAttribute(seq++, "href", SignUpHref);
                    builder.AddAttribute(seq++, "class", "fa-btn fa-btn-outline fa-login-signup-btn");

                    builder.OpenElement(seq++, "span");
                    builder.AddAttribute(seq++, "class", "fa-login-ms-icon");
                    builder.AddMarkupContent(seq++, "<svg viewBox=\"0 0 24 24\" width=\"17\" height=\"17\" aria-hidden=\"true\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"M16 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2\"/><circle cx=\"8.5\" cy=\"7\" r=\"4\"/><line x1=\"20\" y1=\"8\" x2=\"20\" y2=\"14\"/><line x1=\"23\" y1=\"11\" x2=\"17\" y2=\"11\"/></svg>");
                    builder.CloseElement();

                    builder.OpenElement(seq++, "span");
                    builder.AddContent(seq++, SignUpButtonText);
                    builder.CloseElement();

                    builder.CloseElement();
                }
            }
        }

        // Secondary guest/back link for OpenSite & PageGated topologies
        if (EffectiveAllowGuestBrowsing)
        {
            if (OnGuestClick.HasDelegate)
            {
                builder.OpenElement(seq++, "button");
                builder.AddAttribute(seq++, "type", "button");
                builder.AddAttribute(seq++, "class", "fa-btn fa-btn-outline fa-login-guest-btn");
                builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => OnGuestClick.InvokeAsync()));
                builder.AddContent(seq++, ResolvedGuestButtonText);
                builder.CloseElement();
            }
            else
            {
                builder.OpenElement(seq++, "a");
                builder.AddAttribute(seq++, "href", GuestHref);
                builder.AddAttribute(seq++, "class", "fa-btn fa-btn-outline fa-login-guest-btn");
                builder.AddContent(seq++, ResolvedGuestButtonText);
                builder.CloseElement();
            }
        }

        if (CustomActions is not null)
        {
            builder.AddContent(seq++, CustomActions);
        }

        builder.CloseElement(); // fa-login-actions

        if (EffectiveShowStaffSignIn)
        {
            builder.OpenElement(seq++, "div");
            builder.AddAttribute(seq++, "class", "fa-login-staff-section");

            if (OnStaffSignIn.HasDelegate)
            {
                builder.OpenElement(seq++, "button");
                builder.AddAttribute(seq++, "type", "button");
                builder.AddAttribute(seq++, "class", "fa-login-staff-link");
                builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => OnStaffSignIn.InvokeAsync()));
                builder.AddContent(seq++, StaffSignInText);
                builder.CloseElement();
            }
            else if (!string.IsNullOrWhiteSpace(StaffSignInHref))
            {
                builder.OpenElement(seq++, "a");
                builder.AddAttribute(seq++, "href", StaffSignInHref);
                builder.AddAttribute(seq++, "class", "fa-login-staff-link");
                builder.AddContent(seq++, StaffSignInText);
                builder.CloseElement();
            }

            builder.CloseElement(); // fa-login-staff-section
        }
    }

    private void RenderAuthenticatedView(RenderTreeBuilder builder, ref int seq)
    {
        var badge = StatusBadge ?? "Signed in";
        builder.OpenElement(seq++, "span");
        builder.AddAttribute(seq++, "class", "fa-login-status-pill");
        builder.AddContent(seq++, badge);
        builder.CloseElement();

        builder.OpenElement(seq++, "div");
        builder.AddAttribute(seq++, "class", "fa-login-avatar");
        builder.AddAttribute(seq++, "aria-hidden", "true");
        builder.AddContent(seq++, GetInitials(UserName, UserEmail));
        builder.CloseElement();

        builder.OpenElement(seq++, "h1");
        builder.AddAttribute(seq++, "class", "fa-login-title");
        builder.AddContent(seq++, Title ?? $"Welcome back, {(string.IsNullOrWhiteSpace(UserName) ? "there" : UserName)}");
        builder.CloseElement();

        if (!string.IsNullOrWhiteSpace(UserEmail))
        {
            builder.OpenElement(seq++, "p");
            builder.AddAttribute(seq++, "class", "fa-login-user-email");
            builder.AddContent(seq++, UserEmail);
            builder.CloseElement();
        }

        if (UserRoles is not null)
        {
            var rolesList = UserRoles.Where(r => !string.IsNullOrWhiteSpace(r)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (rolesList.Count > 0)
            {
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", "fa-login-roles");
                foreach (var role in rolesList)
                {
                    builder.OpenElement(seq++, "span");
                    builder.AddAttribute(seq++, "class", "fa-login-role-badge");
                    builder.AddContent(seq++, role);
                    builder.CloseElement();
                }
                builder.CloseElement();
            }
        }

        builder.OpenElement(seq++, "div");
        builder.AddAttribute(seq++, "class", "fa-login-actions");

        if (CustomActions is not null)
        {
            builder.AddContent(seq++, CustomActions);
        }
        else
        {
            builder.OpenElement(seq++, "a");
            builder.AddAttribute(seq++, "href", HomeHref);
            builder.AddAttribute(seq++, "class", "fa-btn fa-btn-primary fa-login-guest-btn");
            builder.AddContent(seq++, ContinueButtonText ?? $"Continue to {AppName}");
            builder.CloseElement();
        }

        builder.OpenElement(seq++, "button");
        builder.AddAttribute(seq++, "type", "button");
        builder.AddAttribute(seq++, "class", "fa-btn fa-btn-outline fa-btn-danger");
        builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => OnSignOut.InvokeAsync()));
        builder.AddContent(seq++, SignOutButtonText ?? "Sign out");
        builder.CloseElement();

        builder.CloseElement(); // fa-login-actions
    }

    private void RenderAccessDeniedView(RenderTreeBuilder builder, ref int seq)
    {
        builder.OpenElement(seq++, "span");
        builder.AddAttribute(seq++, "class", "fa-login-status-pill fa-login-status-pill-danger");
        builder.AddContent(seq++, StatusBadge ?? "Access restricted");
        builder.CloseElement();

        builder.OpenElement(seq++, "h1");
        builder.AddAttribute(seq++, "class", "fa-login-title");
        builder.AddContent(seq++, Title ?? "You don't have access yet");
        builder.CloseElement();

        builder.OpenElement(seq++, "div");
        builder.AddAttribute(seq++, "class", "fa-login-callout fa-login-callout-danger");

        if (!string.IsNullOrWhiteSpace(UserEmail))
        {
            builder.OpenElement(seq++, "div");
            builder.AddAttribute(seq++, "class", "fa-login-callout-label");
            builder.AddContent(seq++, "Signed in as");
            builder.CloseElement();

            builder.OpenElement(seq++, "div");
            builder.AddAttribute(seq++, "class", "fa-login-callout-value");
            builder.AddContent(seq++, UserEmail);
            builder.CloseElement();
        }

        builder.OpenElement(seq++, "div");
        builder.AddContent(seq++, AccessDeniedMessage ?? $"This account isn't authorized for {AppName} yet. Contact an administrator if you need access.");
        builder.CloseElement();

        builder.CloseElement(); // fa-login-callout

        builder.OpenElement(seq++, "div");
        builder.AddAttribute(seq++, "class", "fa-login-actions");

        builder.OpenElement(seq++, "button");
        builder.AddAttribute(seq++, "type", "button");
        builder.AddAttribute(seq++, "class", "fa-btn fa-btn-primary");
        builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => OnSignOut.InvokeAsync()));
        builder.AddContent(seq++, SignOutButtonText ?? "Sign out and switch account");
        builder.CloseElement();

        if (Topology == FaAuthTopology.PageGated)
        {
            builder.OpenElement(seq++, "a");
            builder.AddAttribute(seq++, "href", HomeHref);
            builder.AddAttribute(seq++, "class", "fa-btn fa-btn-outline fa-login-guest-btn");
            builder.AddContent(seq++, $"Back to {AppName}");
            builder.CloseElement();
        }

        if (CustomActions is not null)
        {
            builder.AddContent(seq++, CustomActions);
        }

        builder.CloseElement(); // fa-login-actions
    }

    private static string GetInitials(string? name, string? email)
    {
        var text = !string.IsNullOrWhiteSpace(name) ? name.Trim() : (!string.IsNullOrWhiteSpace(email) ? email.Trim() : "U");
        if (text.Contains('@'))
        {
            text = text.Split('@')[0];
        }

        var parts = text.Split(new[] { ' ', '.', '_', '-' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return "U";
        if (parts.Length == 1) return parts[0].Length >= 2 ? parts[0][..2].ToUpperInvariant() : parts[0].ToUpperInvariant();
        return $"{parts[0][0]}{parts[^1][0]}".ToUpperInvariant();
    }
}
