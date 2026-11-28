using Fran.Rendering;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Fran.Components;

/// <summary>
/// Mobile-first viewport-fit Flexbox form field container (<c>flex: 1 1 220px; min-inline-size: 0; max-inline-size: 100%;</c>).
/// Pairs with <see cref="FaFlexRow"/> so inputs stack gracefully on phones and expand side-by-side on desktop.
/// </summary>
public sealed class FaFlexField : ComponentBase
{
    [Parameter] public string? Label { get; set; }
    [Parameter] public string? ForId { get; set; }
    [Parameter] public bool Required { get; set; }
    [Parameter] public string? Hint { get; set; }
    [Parameter] public int Grow { get; set; } = 1;
    [Parameter] public string MinBasis { get; set; } = "13.75rem";
    [Parameter] public string? CssClass { get; set; }
    [Parameter] public RenderFragment? ChildContent { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, "div");
        builder.AddAttribute(1, "class", CssClassNames.Combine("fa-flex-field", CssClass));
        builder.AddAttribute(2, "style", $"flex:{Math.Max(1, Grow)} 1 {MinBasis};");
        builder.AddMultipleAttributes(3, AdditionalAttributes);

        var seq = 4;
        if (!string.IsNullOrWhiteSpace(Label))
        {
            builder.OpenElement(seq++, "label");
            builder.AddAttribute(seq++, "class", "fa-flex-field-label");
            if (!string.IsNullOrWhiteSpace(ForId))
            {
                builder.AddAttribute(seq++, "for", ForId);
            }

            builder.AddContent(seq++, Label);
            if (Required)
            {
                builder.OpenElement(seq++, "span");
                builder.AddAttribute(seq++, "class", "fa-flex-field-required");
                builder.AddAttribute(seq++, "aria-hidden", "true");
                builder.AddContent(seq++, " *");
                builder.CloseElement();
            }

            builder.CloseElement();
        }

        builder.AddContent(seq++, ChildContent);

        if (!string.IsNullOrWhiteSpace(Hint))
        {
            builder.OpenElement(seq++, "span");
            builder.AddAttribute(seq++, "class", "fa-flex-field-hint");
            builder.AddContent(seq++, Hint);
            builder.CloseElement();
        }

        builder.CloseElement();
    }
}
