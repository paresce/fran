using Fran.Rendering;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace Fran.Components;

/// <summary>
/// Standardized authentication transition and error card for Blazor's
/// <c>RemoteAuthenticatorView</c> (<c>/authentication/{action}</c>), covering
/// <c>authentication/login</c>, <c>login-callback</c>, <c>login-failed</c>,
/// <c>logout</c>, <c>logout-callback</c>, and <c>logout-failed</c>.
/// Eliminates raw unstyled framework fallback text across every Paresce app.
/// </summary>
public sealed class FaAuthStatusCard : ComponentBase
{
    [Parameter, EditorRequired] public string AppName { get; set; } = "";
    [Parameter] public string? AppSubtitle { get; set; }
    [Parameter] public string? LogoUri { get; set; }

    [Parameter] public FaAuthStatusKind Kind { get; set; } = FaAuthStatusKind.SigningIn;
    [Parameter] public FaAuthTopology Topology { get; set; } = FaAuthTopology.GatedSite;

    [Parameter] public string? StatusBadge { get; set; }
    [Parameter] public string? Title { get; set; }
    [Parameter] public string? Message { get; set; }

    /// <summary>
    /// Optional error detail string (e.g. Blazor's <c>@context</c> inside <c>&lt;LogInFailed&gt;</c> or <c>&lt;LogOutFailed&gt;</c>).
    /// Rendered inside a clean danger callout box when provided on failure states.
    /// </summary>
    [Parameter] public string? ErrorMessage { get; set; }

    [Parameter] public string? RetryHref { get; set; }
    [Parameter] public string? RetryButtonText { get; set; }
    [Parameter] public EventCallback OnRetry { get; set; }

    [Parameter] public bool? ShowHomeButton { get; set; }
    [Parameter] public string HomeHref { get; set; } = "/";
    [Parameter] public string? HomeButtonText { get; set; }
    [Parameter] public EventCallback OnHomeClick { get; set; }

    [Parameter] public RenderFragment? CustomActions { get; set; }
    [Parameter] public RenderFragment? FooterContent { get; set; }
    [Parameter] public bool WrapInContainer { get; set; } = true;
    [Parameter] public string? CssClass { get; set; }

    private bool IsFailure => Kind is FaAuthStatusKind.LoginFailed or FaAuthStatusKind.LogoutFailed;

    private bool EffectiveShowHomeButton =>
        ShowHomeButton ?? (Topology != FaAuthTopology.GatedSite);

    private string? ResolvedBadge => StatusBadge ?? Kind switch
    {
        FaAuthStatusKind.LoginFailed => "Sign-in failed",
        FaAuthStatusKind.LogoutFailed => "Sign-out issue",
        _ => null
    };

    private string ResolvedTitle => Title ?? Kind switch
    {
        FaAuthStatusKind.SigningIn => "Signing you in",
        FaAuthStatusKind.SigningOut => "Signing out",
        FaAuthStatusKind.LoginFailed => "We couldn't sign you in",
        FaAuthStatusKind.LogoutFailed => "We couldn't complete sign-out",
        _ => "Signing you in"
    };

    private string ResolvedMessage => Message ?? Kind switch
    {
        FaAuthStatusKind.SigningIn => "Connecting to your Paresce account…",
        FaAuthStatusKind.SigningOut => $"Signing you out of {AppName}…",
        FaAuthStatusKind.LoginFailed => $"Something went wrong while signing in to {AppName}. Please try again.",
        FaAuthStatusKind.LogoutFailed => $"There was a problem signing out of {AppName}. Try again or close your browser window.",
        _ => "Connecting to your Paresce account…"
    };

    private string ResolvedRetryHref => RetryHref ?? Kind switch
    {
        FaAuthStatusKind.LogoutFailed => "logout",
        _ => "login"
    };

    private string ResolvedRetryButtonText => RetryButtonText ?? Kind switch
    {
        FaAuthStatusKind.LogoutFailed => "Try signing out again",
        _ => "Try signing in again"
    };

    private string ResolvedHomeButtonText => HomeButtonText ?? $"Return to {AppName}";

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
            "fa-auth-status-card",
            IsFailure ? "fa-auth-status-card-error" : null,
            CssClass));

        // Brand section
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

        builder.CloseElement(); // fa-login-brand

        if (IsFailure)
        {
            var badge = ResolvedBadge;
            if (!string.IsNullOrWhiteSpace(badge))
            {
                builder.OpenElement(seq++, "span");
                builder.AddAttribute(seq++, "class", "fa-login-status-pill fa-login-status-pill-danger");
                builder.AddContent(seq++, badge);
                builder.CloseElement();
            }

            builder.OpenElement(seq++, "div");
            builder.AddAttribute(seq++, "class", "fa-logout-icon-circle fa-logout-icon-circle-danger");
            builder.AddAttribute(seq++, "aria-hidden", "true");
            builder.AddMarkupContent(seq++, "<svg viewBox=\"0 0 24 24\" width=\"26\" height=\"26\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><circle cx=\"12\" cy=\"12\" r=\"10\"/><line x1=\"12\" y1=\"8\" x2=\"12\" y2=\"12\"/><line x1=\"12\" y1=\"16\" x2=\"12.01\" y2=\"16\"/></svg>");
            builder.CloseElement();
        }
        else
        {
            builder.OpenComponent<FaSpinner>(seq++);
            builder.AddComponentParameter(seq++, nameof(FaSpinner.Size), "36px");
            builder.AddComponentParameter(seq++, nameof(FaSpinner.Variant), FaLoaderVariant.Primary);
            builder.AddComponentParameter(seq++, nameof(FaSpinner.Label), ResolvedTitle);
            builder.CloseComponent();
        }

        builder.OpenElement(seq++, "h1");
        builder.AddAttribute(seq++, "class", "fa-login-title");
        builder.AddContent(seq++, ResolvedTitle);
        builder.CloseElement();

        builder.OpenElement(seq++, "p");
        builder.AddAttribute(seq++, "class", "fa-login-subtitle");
        builder.AddContent(seq++, ResolvedMessage);
        builder.CloseElement();

        if (IsFailure && !string.IsNullOrWhiteSpace(ErrorMessage))
        {
            builder.OpenElement(seq++, "div");
            builder.AddAttribute(seq++, "class", "fa-login-callout fa-login-callout-danger");
            builder.AddAttribute(seq++, "role", "alert");

            builder.OpenElement(seq++, "div");
            builder.AddAttribute(seq++, "class", "fa-login-callout-label");
            builder.AddContent(seq++, "Details");
            builder.CloseElement();

            builder.OpenElement(seq++, "div");
            builder.AddContent(seq++, ErrorMessage);
            builder.CloseElement();

            builder.CloseElement();
        }

        if (IsFailure)
        {
            builder.OpenElement(seq++, "div");
            builder.AddAttribute(seq++, "class", "fa-login-actions");

            if (OnRetry.HasDelegate)
            {
                builder.OpenElement(seq++, "button");
                builder.AddAttribute(seq++, "type", "button");
                builder.AddAttribute(seq++, "class", "fa-btn fa-btn-primary");
                builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => OnRetry.InvokeAsync()));
                builder.AddContent(seq++, ResolvedRetryButtonText);
                builder.CloseElement();
            }
            else
            {
                builder.OpenElement(seq++, "a");
                builder.AddAttribute(seq++, "href", ResolvedRetryHref);
                builder.AddAttribute(seq++, "class", "fa-btn fa-btn-primary fa-login-guest-btn");
                builder.AddContent(seq++, ResolvedRetryButtonText);
                builder.CloseElement();
            }

            if (EffectiveShowHomeButton)
            {
                if (OnHomeClick.HasDelegate)
                {
                    builder.OpenElement(seq++, "button");
                    builder.AddAttribute(seq++, "type", "button");
                    builder.AddAttribute(seq++, "class", "fa-btn fa-btn-outline");
                    builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => OnHomeClick.InvokeAsync()));
                    builder.AddContent(seq++, ResolvedHomeButtonText);
                    builder.CloseElement();
                }
                else
                {
                    builder.OpenElement(seq++, "a");
                    builder.AddAttribute(seq++, "href", HomeHref);
                    builder.AddAttribute(seq++, "class", "fa-btn fa-btn-outline fa-login-guest-btn");
                    builder.AddContent(seq++, ResolvedHomeButtonText);
                    builder.CloseElement();
                }
            }

            if (CustomActions is not null)
            {
                builder.AddContent(seq++, CustomActions);
            }

            builder.CloseElement(); // fa-login-actions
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

        builder.CloseElement(); // fa-auth-status-card

        if (WrapInContainer)
        {
            builder.CloseElement(); // fa-login-wrapper
        }
    }
}
