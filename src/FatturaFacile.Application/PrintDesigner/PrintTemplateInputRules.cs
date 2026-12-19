// <copyright file="PrintTemplateInputRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.PrintDesigner;
using FluentValidation;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The validation rules of the content of a template, shared by the save and the validate requests.</summary>
public static class PrintTemplateInputRules
{
    private const int MaxName = 160;
    private const int MaxDescription = 2000;
    private const int MaxCss = 20000;
    private const int MaxSummary = 255;
    private const int MaxZones = 2;

    /// <summary>Checks the content of a template and reports every failure under its snake_case field name.</summary>
    /// <typeparam name="T">The type of the validated request.</typeparam>
    /// <param name="input">The content.</param>
    /// <param name="context">The validation context.</param>
    public static void Check<T>(PrintTemplateInput input, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(context);
        CheckText(input, context);
        CheckSheet(input, context);
        CheckLayout(input, context);
        CheckZones(input, context);
    }

    private static void CheckText<T>(PrintTemplateInput input, ValidationContext<T> context)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
        {
            context.AddFailure("name", "The name field is required.");
        }
        else if (input.Name.Length > MaxName)
        {
            context.AddFailure("name", "The name field must not be greater than 160 characters.");
        }

        if (input.Description is { Length: > MaxDescription })
        {
            context.AddFailure("description", "The description field must not be greater than 2000 characters.");
        }

        if (input.CssPrintStyles is { Length: > MaxCss })
        {
            context.AddFailure("css_print_styles", "The css print styles field must not be greater than 20000 characters.");
        }

        if (input.ChangeSummary is { Length: > MaxSummary })
        {
            context.AddFailure("change_summary", "The change summary field must not be greater than 255 characters.");
        }
    }

    private static void CheckSheet<T>(PrintTemplateInput input, ValidationContext<T> context)
    {
        OneOf(context, "document_type", input.DocumentType, PrintDocumentTypes.All, required: true);
        OneOf(context, "page_size", input.PageSize, PrintPageSizes.All, required: true);
        OneOf(context, "orientation", input.Orientation, PrintOrientations.All, required: false);
        var custom = string.Equals(input.PageSize, PrintPageSizes.CustomLabel, StringComparison.Ordinal);
        Dimension(context, "custom_width_mm", input.CustomWidthMm, 500m, custom);
        Dimension(context, "custom_height_mm", input.CustomHeightMm, 1000m, custom);
    }

    private static void Dimension<T>(ValidationContext<T> context, string key, decimal? value, decimal max, bool required)
    {
        if (value is not { } number)
        {
            if (required)
            {
                context.AddFailure(key, $"The {key.Replace('_', ' ')} field is required when page size is custom_label.");
            }

            return;
        }

        if (number < 20m || number > max)
        {
            context.AddFailure(key, string.Create(CultureInfo.InvariantCulture, $"The {key.Replace('_', ' ')} field must be between 20 and {max:0}."));
        }
    }

    private static void CheckLayout<T>(PrintTemplateInput input, ValidationContext<T> context)
    {
        if (input.LayoutSchema is not { ValueKind: JsonValueKind.Object or JsonValueKind.Array } layout)
        {
            context.AddFailure("layout_schema_json", "The layout schema json field is required.");
            return;
        }

        if (PrintLayoutJson.Get(layout, "elements") is not { ValueKind: JsonValueKind.Array } elements)
        {
            context.AddFailure("layout_schema_json.elements", "The layout schema json.elements field is required.");
            return;
        }

        if (elements.GetArrayLength() > PrintLayoutSchemaValidator.MaxElements)
        {
            context.AddFailure("layout_schema_json.elements", "The layout schema json.elements field must not have more than 400 items.");
        }
    }

    private static void CheckZones<T>(PrintTemplateInput input, ValidationContext<T> context)
    {
        if (input.ProtectedZones is not { } zones)
        {
            return;
        }

        if (zones.Count > MaxZones)
        {
            context.AddFailure("protected_zones", "The protected zones field must not have more than 2 items.");
        }

        for (var index = 0; index < zones.Count; index++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"protected_zones.{index}.");
            OneOf(context, prefix + "zone_type", zones[index].ZoneType, PrintZoneTypes.All, required: true);
            OneOf(context, prefix + "enforced_font_family", zones[index].EnforcedFontFamily, PrintZoneTypes.Fonts, required: false);
        }
    }

    private static void OneOf<T>(ValidationContext<T> context, string key, string? value, IReadOnlyList<string> allowed, bool required)
    {
        var label = key.Replace('_', ' ');
        if (string.IsNullOrEmpty(value))
        {
            if (required)
            {
                context.AddFailure(key, $"The {label} field is required.");
            }
        }
        else if (!allowed.Contains(value, StringComparer.Ordinal))
        {
            context.AddFailure(key, $"The selected {label} is invalid.");
        }
    }
}
