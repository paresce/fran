using Fran.Rendering;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Fran.Components;

/// <summary>
/// Mobile-first horizontally scrollable tab or filter-pill strip with floating Left/Right
/// scroll arrows positioned as siblings outside the ARIA <c>tablist</c>/<c>group</c> track.
/// Load <c>_content/Fran/js/fa-scroll-tabs.js</c> in the host document to enable smooth click
/// scrolling, automatic arrow visibility at scroll ends, and focus redirection.
/// </summary>
public sealed class FaScrollableTabBar : ComponentBase
{
    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public string? CssClass { get; set; }
    [Parameter] public string? WrapperClass { get; set; }
    [Parameter] public string Role { get; set; } = "tablist";
    [Parameter] public string AriaLabel { get; set; } = "Navigation Tabs";

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, "div");
        builder.AddAttribute(1, "class", CssClassNames.Combine("fa-scroll-tabs-shell", WrapperClass));
        builder.AddAttribute(2, "data-fa-scroll-tabs", "true");
        builder.AddMultipleAttributes(3, AdditionalAttributes);

        builder.OpenElement(4, "div");
        builder.AddAttribute(5, "class", "fa-scroll-arrows");

        builder.OpenElement(6, "button");
        builder.AddAttribute(7, "type", "button");
        builder.AddAttribute(8, "class", "fa-scroll-arrow fa-scroll-arrow-prev");
        builder.AddAttribute(9, "data-fa-scroll-prev", "true");
        builder.AddAttribute(10, "aria-label", "Scroll left");
        builder.AddAttribute(11, "disabled", true);
        builder.OpenElement(12, "span");
        builder.AddAttribute(13, "aria-hidden", "true");
        builder.AddContent(14, "\u2039");
        builder.CloseElement();
        builder.CloseElement();

        builder.OpenElement(15, "button");
        builder.AddAttribute(16, "type", "button");
        builder.AddAttribute(17, "class", "fa-scroll-arrow fa-scroll-arrow-next");
        builder.AddAttribute(18, "data-fa-scroll-next", "true");
        builder.AddAttribute(19, "aria-label", "Scroll right");
        builder.AddAttribute(20, "disabled", true);
        builder.OpenElement(21, "span");
        builder.AddAttribute(22, "aria-hidden", "true");
        builder.AddContent(23, "\u203A");
        builder.CloseElement();
        builder.CloseElement();

        builder.CloseElement(); // .fa-scroll-arrows

        builder.OpenElement(24, "div");
        builder.AddAttribute(25, "class", CssClassNames.Combine("fa-scroll-tabs-track", CssClass));
        builder.AddAttribute(26, "role", Role);
        builder.AddAttribute(27, "aria-label", AriaLabel);
        builder.AddAttribute(28, "data-fa-scroll-tabs-track", "true");
        builder.AddContent(29, ChildContent);
        builder.CloseElement();

        builder.CloseElement(); // .fa-scroll-tabs-shell
    }
}
