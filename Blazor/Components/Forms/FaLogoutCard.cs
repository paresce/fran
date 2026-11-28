using Fran.Rendering;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace Fran.Components;

/// <summary>
/// The standard Paresce ecosystem sign-out progress (<c>/logout</c>) and post-logout
/// confirmation (<c>/logged-out</c>) card. Adapts its canonical wording and secondary
/// navigation to <see cref="Topology"/> (hiding "Return to {AppName}" on <see cref="FaAuthTopology.GatedSite"/>
/// to prevent redirect bounce loops).
/// </summary>
public sealed class FaLogoutCard : ComponentBase
{
    [Parameter, EditorRequired] public string AppName { get; set; } = "";
    [Parameter] public string? AppSubtitle { get; set; }
    [Parameter] public string? LogoUri { get; set; }

    /// <summary>
    /// Controls canonical message wording and whether a "Return to {AppName}" button is shown.
    /// Defaults to <see cref="FaAuthTopology.OpenSite"/>.
    /// </summary>
    [Parameter] public FaAuthTopology Topology { get; set; } = FaAuthTopology.OpenSite;

    /// <summary>
    /// When true, renders the in-progress signing-out spinner state for <c>/logout</c>.
    /// </summary>
    [Parameter] public bool IsSigningOut { get; set; }

    [Parameter] public string? StatusBadge { get; set; }
    [Parameter] public string? Title { get; set; }
    [Parameter] public string? Message { get; set; }

    [Parameter] public string LoginHref { get; set; } = "login";
    [Parameter] public string LoginButtonText { get; set; } = "Sign in again";
    [Parameter] public EventCallback OnLoginClick { get; set; }

    /// <summary>
    /// Optional explicit override for showing the secondary return-home button.
    /// When null, automatically hidden for <see cref="FaAuthTopology.GatedSite"/> and shown otherwise.
    /// </summary>
    [Parameter] public bool? ShowHomeButton { get; set; }
    [Parameter] public string HomeHref { get; set; } = "/";
    [Parameter] public string? HomeButtonText { get; set; }
    [Parameter] public EventCallback OnHomeClick { get; set; }

    [Parameter] public RenderFragment? CustomActions { get; set; }
    [Parameter] public RenderFragment? FooterContent { get; set; }
    [Parameter] public bool WrapInContainer { get; set; } = true;
    [Parameter] public string? CssClass { get; set; }

    private bool EffectiveShowHomeButton =>
        ShowHomeButton ?? (Topology != FaAuthTopology.GatedSite);

    private string ResolvedTitle => Title ?? (IsSigningOut ? "Signing out" : "You're signed out");

    private string ResolvedMessage => Message ?? (IsSigningOut
        ? $"Signing you out of {AppName}…"
        : Topology switch
        {
            FaAuthTopology.GatedSite => $"You have signed out of {AppName}. Sign in again to continue.",
            FaAuthTopology.PageGated => $"You have signed out of {AppName}.",
            _ => $"You have signed out of {AppName}. You can sign back in anytime or continue browsing public pages."
        });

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
        builder.AddAttribute(seq++, "class", CssClassNames.Combine("fa-logout-card", CssClass));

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

        if (IsSigningOut)
        {
            builder.OpenComponent<FaSpinner>(seq++);
            builder.AddComponentParameter(seq++, nameof(FaSpinner.Size), "36px");
            builder.AddComponentParameter(seq++, nameof(FaSpinner.Variant), FaLoaderVariant.Primary);
            builder.AddComponentParameter(seq++, nameof(FaSpinner.Label), "Signing out");
            builder.CloseComponent();
        }
        else
        {
            builder.OpenElement(seq++, "span");
            builder.AddAttribute(seq++, "class", "fa-login-status-pill");
            builder.AddContent(seq++, StatusBadge ?? "Signed out");
            builder.CloseElement();

            builder.OpenElement(seq++, "div");
            builder.AddAttribute(seq++, "class", "fa-logout-icon-circle");
            builder.AddAttribute(seq++, "aria-hidden", "true");
            builder.AddMarkupContent(seq++, "<svg viewBox=\"0 0 24 24\" width=\"26\" height=\"26\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4\"/><polyline points=\"16 17 21 12 16 7\"/><line x1=\"21\" y1=\"12\" x2=\"9\" y2=\"12\"/></svg>");
            builder.CloseElement();
        }

        builder.OpenElement(seq++, "h1");
        builder.AddAttribute(seq++, "class", "fa-login-title");
        builder.AddContent(seq++, ResolvedTitle);
        builder.CloseElement();

        builder.OpenElement(seq++, "p");
        builder.AddAttribute(seq++, "class", "fa-login-subtitle");
        builder.AddContent(seq++, ResolvedMessage);
        builder.CloseElement();

        if (!IsSigningOut)
        {
            builder.OpenElement(seq++, "div");
            builder.AddAttribute(seq++, "class", "fa-login-actions");

            if (OnLoginClick.HasDelegate)
            {
                builder.OpenElement(seq++, "button");
                builder.AddAttribute(seq++, "type", "button");
                builder.AddAttribute(seq++, "class", "fa-btn fa-btn-primary");
                builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => OnLoginClick.InvokeAsync()));
                builder.AddContent(seq++, LoginButtonText);
                builder.CloseElement();
            }
            else
            {
                builder.OpenElement(seq++, "a");
                builder.AddAttribute(seq++, "href", LoginHref);
                builder.AddAttribute(seq++, "class", "fa-btn fa-btn-primary fa-login-guest-btn");
                builder.AddContent(seq++, LoginButtonText);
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

        builder.CloseElement(); // fa-logout-card

        if (WrapInContainer)
        {
            builder.CloseElement(); // fa-login-wrapper
        }
    }
}
