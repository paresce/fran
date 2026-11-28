using Bunit;
using Fran.Components;
using Xunit;

namespace Fran.Tests;

public class FaLoginCardTests : BunitContext
{
    [Fact]
    public void FaLoginCard_GatedSite_UsesCanonicalCopyAndHidesGuestButton()
    {
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.AppSubtitle, "Swim Standards")
            .Add(x => x.Topology, FaAuthTopology.GatedSite)
            .Add(x => x.IsAuthenticated, false));

        Assert.Equal("Eamon", cut.Find(".fa-login-brand-name").TextContent);
        Assert.Equal("Swim Standards", cut.Find(".fa-login-brand-subtitle").TextContent);
        Assert.Equal("Sign in to Eamon", cut.Find("h1.fa-login-title").TextContent);
        Assert.Equal("Sign in to access your account and personal information.", cut.Find(".fa-login-subtitle").TextContent);
        Assert.DoesNotContain("Paresce account", cut.Markup);

        var primaryBtn = cut.Find("button.fa-btn-primary.fa-login-btn-entra");
        Assert.Contains("Sign in", primaryBtn.TextContent);

        Assert.Empty(cut.FindAll(".fa-login-guest-btn"));
    }

    [Fact]
    public void FaLoginCard_Consumer_WithStaffSignIn_RendersSubtleStaffLink()
    {
        var staffClicked = false;
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.Audience, FaAuthAudience.Consumer)
            .Add(x => x.IsAuthenticated, false)
            .Add(x => x.OnStaffSignIn, () => staffClicked = true));

        var staffBtn = cut.Find("button.fa-login-staff-link");
        Assert.Equal("Paresce staff sign in", staffBtn.TextContent);
        staffBtn.Click();
        Assert.True(staffClicked);
    }

    [Fact]
    public void FaLoginCard_EmployeeAudience_ShowsEmployeeBadgeAndCopy()
    {
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Paresce")
            .Add(x => x.Audience, FaAuthAudience.Employee)
            .Add(x => x.IsAuthenticated, false));

        Assert.Equal("Employee access", cut.Find(".fa-login-status-pill").TextContent);
        Assert.Equal("Sign in with your Paresce employee account to continue.", cut.Find(".fa-login-subtitle").TextContent);
        Assert.Empty(cut.FindAll(".fa-login-staff-link"));
    }

    [Fact]
    public void FaLoginCard_ClientAudience_ShowsClientCopy()
    {
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Clarence")
            .Add(x => x.Audience, FaAuthAudience.Client)
            .Add(x => x.StaffSignInHref, "login/staff")
            .Add(x => x.IsAuthenticated, false));

        Assert.Equal("Sign in with your client account to access Clarence.", cut.Find(".fa-login-subtitle").TextContent);
        Assert.Equal("login/staff", cut.Find("a.fa-login-staff-link").GetAttribute("href"));
        Assert.Empty(cut.FindAll(".fa-login-signup-btn"));
    }

    [Fact]
    public void FaLoginCard_Consumer_WithOnSignUp_RendersCreateAccountButtonAndCopy()
    {
        var signedUp = false;
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.Audience, FaAuthAudience.Consumer)
            .Add(x => x.Topology, FaAuthTopology.GatedSite)
            .Add(x => x.IsAuthenticated, false)
            .Add(x => x.OnSignUp, () => signedUp = true));

        Assert.Equal("Sign in or create an account to access your personal information.", cut.Find(".fa-login-subtitle").TextContent);
        var signUpBtn = cut.Find("button.fa-login-signup-btn");
        Assert.Contains("Create account", signUpBtn.TextContent);
        signUpBtn.Click();
        Assert.True(signedUp);
    }

    [Fact]
    public void FaLoginCard_Consumer_WithSignUpHref_RendersCreateAccountLink()
    {
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Vince")
            .Add(x => x.Audience, FaAuthAudience.Consumer)
            .Add(x => x.SignUpHref, "signup")
            .Add(x => x.IsAuthenticated, false));

        var link = cut.Find("a.fa-login-signup-btn");
        Assert.Equal("signup", link.GetAttribute("href"));
        Assert.Contains("Create account", link.TextContent);
    }

    [Fact]
    public void FaLoginCard_EmployeeAndClient_DoNotShowSignUpByDefault()
    {
        var emp = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Paresce")
            .Add(x => x.Audience, FaAuthAudience.Employee)
            .Add(x => x.SignUpHref, "signup")
            .Add(x => x.IsAuthenticated, false));

        var client = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Clarence")
            .Add(x => x.Audience, FaAuthAudience.Client)
            .Add(x => x.SignUpHref, "signup")
            .Add(x => x.IsAuthenticated, false));

        Assert.Empty(emp.FindAll(".fa-login-signup-btn"));
        Assert.Empty(client.FindAll(".fa-login-signup-btn"));
    }

    [Fact]
    public void FaLoginCard_SignUpMode_ShowsCreateAccountHeadingCtaAndSignInLink()
    {
        var created = false;
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Damaged Goods")
            .Add(x => x.Audience, FaAuthAudience.Consumer)
            .Add(x => x.Mode, FaAuthMode.SignUp)
            .Add(x => x.IsAuthenticated, false)
            .Add(x => x.OnSignUp, () => created = true));

        Assert.Equal("Create your Damaged Goods account", cut.Find("h1.fa-login-title").TextContent);
        Assert.Equal("Use any email address to create your own secure account.", cut.Find(".fa-login-subtitle").TextContent);

        var primaryBtn = cut.Find("button.fa-btn-primary.fa-login-btn-signup");
        Assert.Contains("Create account", primaryBtn.TextContent);
        primaryBtn.Click();
        Assert.True(created);

        var switchLink = cut.Find("a.fa-login-switch-btn");
        Assert.Equal("login", switchLink.GetAttribute("href"));
        Assert.Equal("Already have an account? Sign in", switchLink.TextContent);
    }

    [Fact]
    public void FaLoginCard_OpenSite_RendersCanonicalCopyAndGuestLink()
    {
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.Topology, FaAuthTopology.OpenSite)
            .Add(x => x.IsAuthenticated, false)
            .Add(x => x.GuestHref, "/ladder"));

        Assert.Equal("Sign in to Eamon", cut.Find("h1.fa-login-title").TextContent);
        Assert.Contains("continue browsing without an account", cut.Find(".fa-login-subtitle").TextContent);

        var guestLink = cut.Find("a.fa-login-guest-btn");
        Assert.Equal("/ladder", guestLink.GetAttribute("href"));
        Assert.Equal("Continue without an account", guestLink.TextContent);
    }

    [Fact]
    public void FaLoginCard_PageGated_ShowsSignInRequiredBadgeAndBackLink()
    {
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.Topology, FaAuthTopology.PageGated)
            .Add(x => x.IsAuthenticated, false));

        Assert.Equal("Sign-in required", cut.Find(".fa-login-status-pill").TextContent);
        Assert.Equal("Sign in to continue", cut.Find("h1.fa-login-title").TextContent);
        Assert.Equal("Back to Eamon", cut.Find("a.fa-login-guest-btn").TextContent);
    }

    [Fact]
    public void FaLoginCard_Unauthenticated_ClickingSignInAndGuest_TriggersCallbacks()
    {
        var signedIn = false;
        var guestClicked = false;

        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.Topology, FaAuthTopology.OpenSite)
            .Add(x => x.IsAuthenticated, false)
            .Add(x => x.OnSignIn, () => signedIn = true)
            .Add(x => x.OnGuestClick, () => guestClicked = true));

        cut.Find("button.fa-login-btn-entra").Click();
        cut.Find("button.fa-login-guest-btn").Click();

        Assert.True(signedIn);
        Assert.True(guestClicked);
    }

    [Fact]
    public void FaLoginCard_Authenticated_ShowsWelcomeInitialsRolesAndDefaultContinueAction()
    {
        var signedOut = false;
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.IsAuthenticated, true)
            .Add(x => x.UserName, "Ben Calvin")
            .Add(x => x.UserEmail, "ben.calvin@paresce.com")
            .Add(x => x.UserRoles, new[] { "Admin", "Tester" })
            .Add(x => x.OnSignOut, () => signedOut = true));

        Assert.Equal("Signed in", cut.Find(".fa-login-status-pill").TextContent);
        Assert.Equal("BC", cut.Find(".fa-login-avatar").TextContent.Trim());
        Assert.Equal("Welcome back, Ben Calvin", cut.Find("h1.fa-login-title").TextContent.Trim());
        Assert.Equal("ben.calvin@paresce.com", cut.Find(".fa-login-user-email").TextContent.Trim());

        var roleBadges = cut.FindAll(".fa-login-role-badge");
        Assert.Equal(2, roleBadges.Count);
        Assert.Equal("Admin", roleBadges[0].TextContent);
        Assert.Equal("Tester", roleBadges[1].TextContent);

        Assert.Equal("Continue to Eamon", cut.Find("a.fa-btn-primary").TextContent);

        cut.Find("button.fa-btn-danger").Click();
        Assert.True(signedOut);
    }

    [Fact]
    public void FaLoginCard_AccessRestricted_ShowsDangerPillCalloutAndSwitchAccountButton()
    {
        var signedOut = false;
        var cut = Render<FaLoginCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.Topology, FaAuthTopology.GatedSite)
            .Add(x => x.IsAuthenticated, true)
            .Add(x => x.IsAccessDenied, true)
            .Add(x => x.UserEmail, "guest@example.com")
            .Add(x => x.OnSignOut, () => signedOut = true));

        Assert.Equal("Access restricted", cut.Find(".fa-login-status-pill-danger").TextContent);
        Assert.Equal("You don't have access yet", cut.Find("h1.fa-login-title").TextContent);
        Assert.Equal("guest@example.com", cut.Find(".fa-login-callout-value").TextContent);

        var switchBtn = cut.Find("button.fa-btn-primary");
        Assert.Equal("Sign out and switch account", switchBtn.TextContent);
        switchBtn.Click();
        Assert.True(signedOut);
    }

    [Fact]
    public void FaLogoutCard_OpenSite_ShowsSignedOutCopyAndBothButtons()
    {
        var cut = Render<FaLogoutCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.Topology, FaAuthTopology.OpenSite));

        Assert.Equal("Signed out", cut.Find(".fa-login-status-pill").TextContent);
        Assert.Equal("You're signed out", cut.Find("h1.fa-login-title").TextContent);
        Assert.Contains("continue browsing public pages", cut.Find(".fa-login-subtitle").TextContent);

        var links = cut.FindAll("a.fa-btn");
        Assert.Equal(2, links.Count);
        Assert.Equal("Sign in again", links[0].TextContent);
        Assert.Equal("Return to Eamon", links[1].TextContent);
    }

    [Fact]
    public void FaLogoutCard_GatedSite_HidesHomeButtonToPreventBounceLoop()
    {
        var cut = Render<FaLogoutCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.Topology, FaAuthTopology.GatedSite));

        Assert.Equal("You have signed out of Eamon. Sign in again to continue.", cut.Find(".fa-login-subtitle").TextContent);

        var links = cut.FindAll("a.fa-btn");
        Assert.Single(links);
        Assert.Equal("Sign in again", links[0].TextContent);
    }

    [Fact]
    public void FaLogoutCard_IsSigningOut_RendersSpinnerWithoutButtons()
    {
        var cut = Render<FaLogoutCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.IsSigningOut, true));

        Assert.NotNull(cut.Find(".fa-spinner"));
        Assert.Equal("Signing out", cut.Find("h1.fa-login-title").TextContent);
        Assert.Equal("Signing you out of Eamon…", cut.Find(".fa-login-subtitle").TextContent);
        Assert.Empty(cut.FindAll(".fa-btn"));
    }

    [Fact]
    public void FaAuthStatusCard_LoginFailed_ShowsErrorCalloutAndTopologyButtons()
    {
        var cut = Render<FaAuthStatusCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.Kind, FaAuthStatusKind.LoginFailed)
            .Add(x => x.Topology, FaAuthTopology.OpenSite)
            .Add(x => x.ErrorMessage, "The user cancelled the sign-in request."));

        Assert.Equal("Sign-in failed", cut.Find(".fa-login-status-pill-danger").TextContent);
        Assert.Equal("We couldn't sign you in", cut.Find("h1.fa-login-title").TextContent);
        Assert.Contains("The user cancelled the sign-in request.", cut.Find(".fa-login-callout-danger").TextContent);

        var links = cut.FindAll("a.fa-btn");
        Assert.Equal(2, links.Count);
        Assert.Equal("Try signing in again", links[0].TextContent);
        Assert.Equal("login", links[0].GetAttribute("href"));
        Assert.Equal("Return to Eamon", links[1].TextContent);
    }

    [Fact]
    public void FaAuthStatusCard_LoginFailed_GatedSite_HidesHomeButton()
    {
        var cut = Render<FaAuthStatusCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.Kind, FaAuthStatusKind.LoginFailed)
            .Add(x => x.Topology, FaAuthTopology.GatedSite));

        var links = cut.FindAll("a.fa-btn");
        Assert.Single(links);
        Assert.Equal("Try signing in again", links[0].TextContent);
    }

    [Fact]
    public void FaAuthStatusCard_LogoutFailed_ShowsRetryLogoutAction()
    {
        var retried = false;
        var cut = Render<FaAuthStatusCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.Kind, FaAuthStatusKind.LogoutFailed)
            .Add(x => x.OnRetry, () => retried = true));

        Assert.Equal("Sign-out issue", cut.Find(".fa-login-status-pill-danger").TextContent);
        Assert.Equal("We couldn't complete sign-out", cut.Find("h1.fa-login-title").TextContent);

        var retryBtn = cut.Find("button.fa-btn-primary");
        Assert.Equal("Try signing out again", retryBtn.TextContent);
        retryBtn.Click();
        Assert.True(retried);
    }

    [Fact]
    public void FaAuthStatusCard_SigningIn_RendersSpinner()
    {
        var cut = Render<FaAuthStatusCard>(p => p
            .Add(x => x.AppName, "Eamon")
            .Add(x => x.Kind, FaAuthStatusKind.SigningIn));

        Assert.NotNull(cut.Find(".fa-spinner"));
        Assert.Equal("Signing you in", cut.Find("h1.fa-login-title").TextContent);
    }
}
