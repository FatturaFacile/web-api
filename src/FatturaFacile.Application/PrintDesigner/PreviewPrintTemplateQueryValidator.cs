// <copyright file="PreviewPrintTemplateQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.PrintDesigner;
using FluentValidation;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Validates <see cref="PreviewPrintTemplateQuery"/>.</summary>
public sealed class PreviewPrintTemplateQueryValidator : AbstractValidator<PreviewPrintTemplateQuery>
{
    private const int MaxCss = 20000;
    private const int MaxZones = 2;
    private static readonly string[] Languages = ["it", "de", "fr", "en"];

    /// <summary>Initializes a new instance of the <see cref="PreviewPrintTemplateQueryValidator"/> class.</summary>
    public PreviewPrintTemplateQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            OneOf(context, "language", query.Input.Language, Languages);
            OneOf(context, "format", query.Input.Format, PrintOutputFormats.All);
            if (query.Input.Draft is { } draft)
            {
                CheckDraft(draft, context);
            }
        });
    }

    private static void CheckDraft(PrintPreviewDraftInput draft, ValidationContext<PreviewPrintTemplateQuery> context)
    {
        if (draft.CssPrintStyles is { Length: > MaxCss })
        {
            context.AddFailure("draft.css_print_styles", "The draft.css print styles field must not be greater than 20000 characters.");
        }

        OneOf(context, "draft.page_size", draft.PageSize, PrintPageSizes.All);
        OneOf(context, "draft.orientation", draft.Orientation, PrintOrientations.All);
        Dimension(context, "draft.custom_width_mm", draft.CustomWidthMm, 500m);
        Dimension(context, "draft.custom_height_mm", draft.CustomHeightMm, 1000m);
        CheckLayout(draft, context);
        CheckZones(draft, context);
    }

    private static void CheckLayout(PrintPreviewDraftInput draft, ValidationContext<PreviewPrintTemplateQuery> context)
    {
        if (draft.LayoutSchema is not { } layout)
        {
            return;
        }

        if (layout.ValueKind is not (JsonValueKind.Object or JsonValueKind.Array) || PrintLayoutJson.Get(layout, "elements") is not { ValueKind: JsonValueKind.Array } elements)
        {
            context.AddFailure("draft.layout_schema_json.elements", "The draft.layout schema json.elements field is required when draft.layout schema json is present.");
        }
        else if (elements.GetArrayLength() > PrintLayoutSchemaValidator.MaxElements)
        {
            context.AddFailure("draft.layout_schema_json.elements", "The draft.layout schema json.elements field must not have more than 400 items.");
        }
    }

    private static void CheckZones(PrintPreviewDraftInput draft, ValidationContext<PreviewPrintTemplateQuery> context)
    {
        if (draft.ProtectedZones is not { } zones)
        {
            return;
        }

        if (zones.Count > MaxZones)
        {
            context.AddFailure("draft.protected_zones", "The draft.protected zones field must not have more than 2 items.");
        }

        for (var index = 0; index < zones.Count; index++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"draft.protected_zones.{index}.");
            if (string.IsNullOrEmpty(zones[index].ZoneType))
            {
                context.AddFailure(prefix + "zone_type", "The draft.protected zones zone type field is required.");
            }
            else
            {
                OneOf(context, prefix + "zone_type", zones[index].ZoneType, PrintZoneTypes.All);
            }

            OneOf(context, prefix + "enforced_font_family", zones[index].EnforcedFontFamily, PrintZoneTypes.Fonts);
        }
    }

    private static void Dimension(ValidationContext<PreviewPrintTemplateQuery> context, string key, decimal? value, decimal max)
    {
        if (value is { } number && (number < 20m || number > max))
        {
            context.AddFailure(key, string.Create(CultureInfo.InvariantCulture, $"The {key.Replace('_', ' ')} field must be between 20 and {max:0}."));
        }
    }

    private static void OneOf(ValidationContext<PreviewPrintTemplateQuery> context, string key, string? value, IReadOnlyList<string> allowed)
    {
        if (!string.IsNullOrEmpty(value) && !allowed.Contains(value, StringComparer.Ordinal))
        {
            context.AddFailure(key, $"The selected {key.Replace('_', ' ')} is invalid.");
        }
    }
}
