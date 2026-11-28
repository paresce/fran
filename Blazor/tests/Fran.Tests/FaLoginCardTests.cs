using Bunit;
using Fran.Components;
using Xunit;

namespace Fran.Tests;

public class FaLoginCardTests : BunitContext
{
    [Fact]
    public void FaLoginCard_Unauthenticated_ShowsEntraSignInButton()
    {
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.AppSubtitle, "Swim Standards")
            .Add(x => x.IsAuthenticated, false));

        var brandName = cut.Find(".fa-login-brand-name");
        Assert.Equal("Eamon", brandName.TextContent);

        var brandSubtitle = cut.Find(".fa-login-brand-subtitle");
        Assert.Equal("Swim Standards", brandSubtitle.TextContent);

        var entraBtn = cut.Find(".fa-login-btn-entra");
        Assert.Contains("Sign In with Microsoft Entra ID", entraBtn.TextContent);

        // Guest button should NOT be rendered by default (GatedSite topology)
        Assert.Empty(cut.FindAll(".fa-login-guest-btn"));
    }

    [Fact]
    public void FaLoginCard_Unauthenticated_OpenSite_RendersGuestButton()
    {
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.IsAuthenticated, false)
            .Add(x => x.AllowGuestBrowsing, true)
            .Add(x => x.GuestHref, "/ladder")
            .Add(x => x.GuestButtonText, "Explore Without Account"));

        var guestLink = cut.Find("a.fa-login-guest-btn");
        Assert.NotNull(guestLink);
        Assert.Equal("/ladder", guestLink.GetAttribute("href"));
        Assert.Equal("Explore Without Account", guestLink.TextContent);
    }

    [Fact]
    public void FaLoginCard_Unauthenticated_ClickingSignIn_TriggersCallback()
    {
        var signedIn = false;
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.IsAuthenticated, false)
            .Add(x => x.OnSignIn, () => signedIn = true));

        var btn = cut.Find("button.fa-login-btn-entra");
        btn.Click();

        Assert.True(signedIn);
    }

    [Fact]
    public void FaLoginCard_Unauthenticated_ClickingGuest_TriggersCallback()
    {
        var guestClicked = false;
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.IsAuthenticated, false)
            .Add(x => x.AllowGuestBrowsing, true)
            .Add(x => x.OnGuestClick, () => guestClicked = true));

        var btn = cut.Find("button.fa-login-guest-btn");
        btn.Click();

        Assert.True(guestClicked);
    }

    [Fact]
    public void FaLoginCard_Authenticated_ShowsWelcomeAndInitialsAvatar()
    {
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.IsAuthenticated, true)
            .Add(x => x.UserName, "Ben Calvin")
            .Add(x => x.UserEmail, "ben.calvin@paresce.com")
            .Add(x => x.UserRoles, new[] { "Admin", "Tester" }));

        var avatar = cut.Find(".fa-login-avatar");
        Assert.Equal("BC", avatar.TextContent.Trim());

        var title = cut.Find("h2.fa-login-title");
        Assert.Equal("Welcome, Ben Calvin!", title.TextContent.Trim());

        var email = cut.Find(".fa-login-user-email");
        Assert.Equal("ben.calvin@paresce.com", email.TextContent.Trim());

        var roleBadges = cut.FindAll(".fa-login-role-badge");
        Assert.Equal(2, roleBadges.Count);
        Assert.Equal("Admin", roleBadges[0].TextContent);
        Assert.Equal("Tester", roleBadges[1].TextContent);
    }

    [Fact]
    public void FaLoginCard_Authenticated_ClickingSignOut_TriggersCallback()
    {
        var signedOut = false;
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.IsAuthenticated, true)
            .Add(x => x.UserName, "Tester")
            .Add(x => x.OnSignOut, () => signedOut = true));

        var signOutBtn = cut.Find("button.fa-btn-danger");
        signOutBtn.Click();

        Assert.True(signedOut);
    }

    [Fact]
    public void FaLogoutCard_RendersTitleAndMessage()
    {
        var cut = Render<FaLogoutCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.Title, "Signed Out")
            .Add(x => x.Message, "You have been logged out of Eamon.")
            .Add(x => x.LoginHref, "login")
            .Add(x => x.HomeHref, "/"));

        var brand = cut.Find(".fa-login-brand-name");
        Assert.Equal("Eamon", brand.TextContent);

        var title = cut.Find(".fa-login-title");
        Assert.Equal("Signed Out", title.TextContent);

        var msg = cut.Find(".fa-login-subtitle");
        Assert.Equal("You have been logged out of Eamon.", msg.TextContent);

        var links = cut.FindAll("a.fa-login-guest-btn");
        Assert.Equal(2, links.Count);
        Assert.Equal("login", links[0].GetAttribute("href"));
        Assert.Equal("/", links[1].GetAttribute("href"));
    }

    [Fact]
    public void FaLogoutCard_ClickingButtons_TriggersCallbacks()
    {
        var loginClicked = false;
        var homeClicked = false;

        var cut = Render<FaLogoutCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.OnLoginClick, () => loginClicked = true)
            .Add(x => x.OnHomeClick, () => homeClicked = true));

        var buttons = cut.FindAll("button.fa-btn");
        Assert.Equal(2, buttons.Count);

        buttons[0].Click();
        Assert.True(loginClicked);

        buttons[1].Click();
        Assert.True(homeClicked);
    }
}
