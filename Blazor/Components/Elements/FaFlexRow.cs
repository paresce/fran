using Fran.Rendering;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Fran.Components;

/// <summary>
/// Mobile-first responsive Flexbox row (<c>display: flex; flex-wrap: wrap;</c>) for forms,
/// cards, and grouped actions. Children automatically wrap and fit narrow mobile viewports
/// without horizontal overflow.
/// </summary>
public sealed class FaFlexRow : ComponentBase
{
    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public string? CssClass { get; set; }
    [Parameter] public string? Gap { get; set; }
    [Parameter] public string? Align { get; set; }
    [Parameter] public string? Justify { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        var styleParts = new List<string>();
        if (!string.IsNullOrWhiteSpace(Gap)) styleParts.Add($"gap:{Gap}");
        if (!string.IsNullOrWhiteSpace(Align)) styleParts.Add($"align-items:{Align}");
        if (!string.IsNullOrWhiteSpace(Justify)) styleParts.Add($"justify-content:{Justify}");

        builder.OpenElement(0, "div");
        builder.AddAttribute(1, "class", CssClassNames.Combine("fa-flex-row-wrap", CssClass));
        if (styleParts.Count > 0)
        {
            builder.AddAttribute(2, "style", string.Join(";", styleParts));
        }

        builder.AddMultipleAttributes(3, AdditionalAttributes);
        builder.AddContent(4, ChildContent);
        builder.CloseElement();
    }
}
