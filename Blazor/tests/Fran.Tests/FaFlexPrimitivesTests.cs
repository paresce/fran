using System.Text.RegularExpressions;
using Bunit;
using Fran.Components;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace Fran.Tests;

public class FaFlexPrimitivesTests : BunitContext
{
    private static string FindBlazorRoot()
    {
        var current = Directory.GetCurrentDirectory();
        while (!string.IsNullOrEmpty(current))
        {
            var candidate = Path.Combine(current, "wwwroot", "css", "scss");
            if (Directory.Exists(candidate))
            {
                return current;
            }

            var sibling = Path.Combine(current, "Blazor", "wwwroot", "css", "scss");
            if (Directory.Exists(sibling))
            {
                return Path.Combine(current, "Blazor");
            }

            current = Directory.GetParent(current)?.FullName;
        }

        throw new DirectoryNotFoundException("Could not locate Fran Blazor root directory.");
    }

    [Fact]
    public void FaScrollableTabBar_RendersFloatingArrowsOutsideTablist()
    {
        var cut = Render<FaScrollableTabBar>(p => p
            .Add(x => x.AriaLabel, "Settings Sections")
            .Add(x => x.CssClass, "custom-tabs")
            .Add(x => x.ChildContent, (RenderFragment)(b =>
            {
                b.OpenElement(0, "button");
                b.AddAttribute(1, "role", "tab");
                b.AddContent(2, "Roster");
                b.CloseElement();
            })));

        var shell = cut.Find(".fa-scroll-tabs-shell[data-fa-scroll-tabs='true']");
        Assert.NotNull(shell);

        var prev = cut.Find("button.fa-scroll-arrow-prev[aria-label='Scroll left']");
        var next = cut.Find("button.fa-scroll-arrow-next[aria-label='Scroll right']");
        Assert.True(prev.HasAttribute("disabled"));
        Assert.True(next.HasAttribute("disabled"));

        var track = cut.Find(".fa-scroll-tabs-track.custom-tabs[role='tablist'][aria-label='Settings Sections']");
        Assert.Contains("Roster", track.TextContent);
        Assert.Empty(track.QuerySelectorAll(".fa-scroll-arrow"));
    }

    [Fact]
    public void FaFlexRowAndFaFlexField_RenderResponsiveFlexMarkup()
    {
        var cut = Render<FaFlexRow>(p => p
            .Add(x => x.Gap, "1rem")
            .Add(x => x.ChildContent, (RenderFragment)(b =>
            {
                b.OpenComponent<FaFlexField>(0);
                b.AddComponentParameter(1, nameof(FaFlexField.Label), "First Name");
                b.AddComponentParameter(2, nameof(FaFlexField.Required), true);
                b.AddComponentParameter(3, nameof(FaFlexField.Hint), "Legal first name");
                b.AddComponentParameter(4, nameof(FaFlexField.ChildContent), (RenderFragment)(cb =>
                {
                    cb.OpenElement(0, "input");
                    cb.AddAttribute(1, "type", "text");
                    cb.CloseElement();
                }));
                b.CloseComponent();
            })));

        var row = cut.Find(".fa-flex-row-wrap");
        Assert.NotNull(row);

        var field = cut.Find(".fa-flex-field");
        Assert.Contains("First Name", field.QuerySelector(".fa-flex-field-label")!.TextContent);
        Assert.Contains("Legal first name", field.QuerySelector(".fa-flex-field-hint")!.TextContent);
    }

    [Fact]
    public void FranStylesheets_ContainZeroCssGridDeclarations()
    {
        var blazorRoot = FindBlazorRoot();
        var scssDir = Path.Combine(blazorRoot, "wwwroot", "css", "scss");
        var gridRegex = new Regex(@"display\s*:\s*grid\b", RegexOptions.IgnoreCase);

        foreach (var file in Directory.EnumerateFiles(scssDir, "*.scss", SearchOption.AllDirectories))
        {
            var content = File.ReadAllText(file);
            var match = gridRegex.Match(content);
            Assert.False(match.Success, $"Found '{match.Value}' in {Path.GetFileName(file)}; Fran enforces Flexbox-only layouts.");
        }
    }
}
