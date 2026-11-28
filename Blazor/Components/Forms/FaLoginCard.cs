using Fran.Rendering;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace Fran.Components;

/// <summary>
/// The standard Paresce ecosystem login card component.
/// Supports both Logged-Out and Logged-In states across all three universal access topologies
/// (GatedSite, OpenSite/HybridSite, and PageGated).
/// Handles Entra ID sign-in, optional guest exploration, user initials avatar, role badges,
/// quick navigation actions, and sign-out.
/// </summary>
public sealed class FaLoginCard : ComponentBase
{
    [Parameter, EditorRequired] public string AppName { get; set; } = "";
    [Parameter] public string? AppSubtitle { get; set; }
    [Parameter] public string? LogoUri { get; set; }
    [Parameter] public string? Title { get; set; }
    [Parameter] public string? Subtitle { get; set; }
    [Parameter] public string? ReturnUrl { get; set; }

    /// <summary>
    /// When true, displays the guest exploration button for Open / Hybrid sites (e.g. Eamon).
    /// Defaults to false (GatedSite).
    /// </summary>
    [Parameter] public bool AllowGuestBrowsing { get; set; }
    [Parameter] public string GuestHref { get; set; } = "/";
    [Parameter] public string GuestButtonText { get; set; } = "Continue as Guest / Explore Public Data";
    [Parameter] public EventCallback OnGuestClick { get; set; }

    /// <summary>
    /// Whether the current session context is authenticated.
    /// Controls whether the card displays the Entra ID sign-in form or the Welcome/Profile card.
    /// </summary>
    [Parameter] public bool IsAuthenticated { get; set; }
    [Parameter] public string? UserName { get; set; }
    [Parameter] public string? UserEmail { get; set; }
    [Parameter] public IEnumerable<string>? UserRoles { get; set; }

    [Parameter] public EventCallback OnSignIn { get; set; }
    [Parameter] public string SignInButtonText { get; set; } = "Sign In with Microsoft Entra ID";
    [Parameter] public EventCallback OnSignOut { get; set; }
    [Parameter] public string SignOutButtonText { get; set; } = "Sign Out";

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
        builder.AddAttribute(seq++, "class", CssClassNames.Combine("fa-login-card", IsAuthenticated ? "fa-login-card-authenticated" : null, CssClass));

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

        if (IsAuthenticated)
        {
            RenderAuthenticatedView(builder, ref seq);
        }
        else
        {
            RenderUnauthenticatedView(builder, ref seq);
        }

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

        builder.CloseElement(); // fa-login-card

        if (WrapInContainer)
        {
            builder.CloseElement(); // fa-login-wrapper
        }
    }

    private void RenderUnauthenticatedView(RenderTreeBuilder builder, ref int seq)
    {
        builder.OpenElement(seq++, "h1");
        builder.AddAttribute(seq++, "class", "fa-login-title");
        builder.AddContent(seq++, Title ?? "Sign In");
        builder.CloseElement();

        builder.OpenElement(seq++, "p");
        builder.AddAttribute(seq++, "class", "fa-login-subtitle");
        builder.AddContent(seq++, Subtitle ?? $"Sign in with your Paresce account to access {AppName}.");
        builder.CloseElement();

        builder.OpenElement(seq++, "div");
        builder.AddAttribute(seq++, "class", "fa-login-actions");

        // Primary Sign In with Microsoft Entra ID button
        builder.OpenElement(seq++, "button");
        builder.AddAttribute(seq++, "type", "button");
        builder.AddAttribute(seq++, "class", "fa-login-btn-entra");
        builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => OnSignIn.InvokeAsync()));

        builder.OpenElement(seq++, "span");
        builder.AddAttribute(seq++, "class", "fa-login-ms-icon");
        builder.AddMarkupContent(seq++, "<svg viewBox=\"0 0 21 21\" width=\"18\" height=\"18\" aria-hidden=\"true\" fill=\"currentColor\"><rect x=\"1\" y=\"1\" width=\"9\" height=\"9\" fill=\"currentColor\"/><rect x=\"11\" y=\"1\" width=\"9\" height=\"9\" fill=\"currentColor\"/><rect x=\"1\" y=\"11\" width=\"9\" height=\"9\" fill=\"currentColor\"/><rect x=\"11\" y=\"11\" width=\"9\" height=\"9\" fill=\"currentColor\"/></svg>");
        builder.CloseElement();

        builder.OpenElement(seq++, "span");
        builder.AddContent(seq++, SignInButtonText);
        builder.CloseElement();

        builder.CloseElement(); // button

        // Optional guest browsing button (Topology B: OpenSite / HybridSite)
        if (AllowGuestBrowsing)
        {
            if (OnGuestClick.HasDelegate)
            {
                builder.OpenElement(seq++, "button");
                builder.AddAttribute(seq++, "type", "button");
                builder.AddAttribute(seq++, "class", "fa-btn fa-btn-outline fa-login-guest-btn");
                builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => OnGuestClick.InvokeAsync()));
                builder.AddContent(seq++, GuestButtonText);
                builder.CloseElement();
            }
            else
            {
                builder.OpenElement(seq++, "a");
                builder.AddAttribute(seq++, "href", GuestHref);
                builder.AddAttribute(seq++, "class", "fa-btn fa-btn-outline fa-login-guest-btn");
                builder.AddContent(seq++, GuestButtonText);
                builder.CloseElement();
            }
        }

        if (CustomActions is not null)
        {
            builder.AddContent(seq++, CustomActions);
        }

        builder.CloseElement(); // fa-login-actions
    }

    private void RenderAuthenticatedView(RenderTreeBuilder builder, ref int seq)
    {
        // Avatar circle with initials
        builder.OpenElement(seq++, "div");
        builder.AddAttribute(seq++, "class", "fa-login-avatar");
        builder.AddAttribute(seq++, "aria-hidden", "true");
        builder.AddContent(seq++, GetInitials(UserName, UserEmail));
        builder.CloseElement();

        builder.OpenElement(seq++, "h2");
        builder.AddAttribute(seq++, "class", "fa-login-title");
        builder.AddContent(seq++, Title ?? $"Welcome, {(string.IsNullOrWhiteSpace(UserName) ? "User" : UserName)}!");
        builder.CloseElement();

        if (!string.IsNullOrWhiteSpace(UserEmail))
        {
            builder.OpenElement(seq++, "p");
            builder.AddAttribute(seq++, "class", "fa-login-user-email");
            builder.AddContent(seq++, UserEmail);
            builder.CloseElement();
        }

        // Role badges
        if (UserRoles is not null)
        {
            var rolesList = UserRoles.Where(r => !string.IsNullOrWhiteSpace(r)).ToList();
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

        // Actions
        builder.OpenElement(seq++, "div");
        builder.AddAttribute(seq++, "class", "fa-login-actions");

        if (CustomActions is not null)
        {
            builder.AddContent(seq++, CustomActions);
        }

        // Sign out button
        builder.OpenElement(seq++, "button");
        builder.AddAttribute(seq++, "type", "button");
        builder.AddAttribute(seq++, "class", "fa-btn fa-btn-outline fa-btn-danger");
        builder.AddAttribute(seq++, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => OnSignOut.InvokeAsync()));
        builder.AddContent(seq++, SignOutButtonText);
        builder.CloseElement();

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
