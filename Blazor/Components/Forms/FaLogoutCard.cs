using Fran.Rendering;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace Fran.Components;

/// <summary>
/// The standard Paresce ecosystem post-logout confirmation card.
/// Displayed on the canonical post-logout route (/logged-out) when a user signs out of an application.
/// Confirms the session termination and provides quick actions to sign in again or return home.
/// </summary>
public sealed class FaLogoutCard : ComponentBase
{
    [Parameter, EditorRequired] public string AppName { get; set; } = "";
    [Parameter] public string? AppSubtitle { get; set; }
    [Parameter] public string? LogoUri { get; set; }
    [Parameter] public string Title { get; set; } = "Signed Out";
    [Parameter] public string? Message { get; set; }

    [Parameter] public string LoginHref { get; set; } = "login";
    [Parameter] public string LoginButtonText { get; set; } = "Sign In Again";
    [Parameter] public EventCallback OnLoginClick { get; set; }

    [Parameter] public string HomeHref { get; set; } = "/";
    [Parameter] public string HomeButtonText { get; set; } = "Return to Home";
    [Parameter] public EventCallback OnHomeClick { get; set; }

    [Parameter] public RenderFragment? CustomActions { get; set; }
    [Parameter] public RenderFragment? FooterContent { get; set; }
    [Parameter] public bool WrapInContainer { get; set; } = true;
    [Parameter] public string? CssClass { get; set; }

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

        // Sign-out icon indicator
        builder.OpenElement(seq++, "div");
        builder.AddAttribute(seq++, "class", "fa-logout-icon-circle");
        builder.AddAttribute(seq++, "aria-hidden", "true");
        builder.AddMarkupContent(seq++, "<svg viewBox=\"0 0 24 24\" width=\"28\" height=\"28\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.2\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4\"/><polyline points=\"16 17 21 12 16 7\"/><line x1=\"21\" y1=\"12\" x2=\"9\" y2=\"12\"/></svg>");
        builder.CloseElement();

        builder.OpenElement(seq++, "h1");
        builder.AddAttribute(seq++, "class", "fa-login-title");
        builder.AddContent(seq++, Title);
        builder.CloseElement();

        builder.OpenElement(seq++, "p");
        builder.AddAttribute(seq++, "class", "fa-login-subtitle");
        builder.AddContent(seq++, Message ?? $"You have successfully signed out of {AppName}.");
        builder.CloseElement();

        // Actions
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

        if (OnHomeClick.HasDelegate)
        {
            builder.OpenElement(seq++, "button");
            builder.AddAttribute(seq++, "type", "button");
            builder.AddAttribute(seq++, "class", "fa-btn fa-btn-outline");
            builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => OnHomeClick.InvokeAsync()));
            builder.AddContent(seq++, HomeButtonText);
            builder.CloseElement();
        }
        else
        {
            builder.OpenElement(seq++, "a");
            builder.AddAttribute(seq++, "href", HomeHref);
            builder.AddAttribute(seq++, "class", "fa-btn fa-btn-outline fa-login-guest-btn");
            builder.AddContent(seq++, HomeButtonText);
            builder.CloseElement();
        }

        if (CustomActions is not null)
        {
            builder.AddContent(seq++, CustomActions);
        }

        builder.CloseElement(); // fa-login-actions

        // Footer
        if (FooterContent is not null)
        {
            builder.OpenElement(seq++, "div");
            builder.AddAttribute(seq++, "class", "fa-login-footer");
            builder.AddContent(seq++, FooterContent);
            builder.CloseElement();
        }
        else
        {
            builder.OpenElement(seq++, "div");
            builder.AddAttribute(seq++, "class", "fa-login-footer");
            builder.AddContent(seq++, $"© {DateTime.UtcNow.Year} Parrescence. All rights reserved.");
            builder.CloseElement();
        }

        builder.CloseElement(); // fa-logout-card

        if (WrapInContainer)
        {
            builder.CloseElement(); // fa-login-wrapper
        }
    }
}
