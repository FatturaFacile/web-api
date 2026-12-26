// <copyright file="WidgetInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Validates the shape of the sent properties of a widget.</summary>
internal sealed partial class WidgetInputValidator : AbstractValidator<WidgetInput>
{
    /// <summary>Initializes a new instance of the <see cref="WidgetInputValidator"/> class.</summary>
    /// <param name="creating">Whether a title and a type are required.</param>
    public WidgetInputValidator(bool creating)
    {
        _ = When(i => creating || i.Title.HasValue, () => RuleFor(i => i.Title.Value).NotEmpty().MaximumLength(160).OverridePropertyName("title"));
        _ = When(i => creating || i.WidgetType.HasValue, () => RuleFor(i => i.WidgetType.Value)
            .Must(t => t is not null && WidgetRules.Types.Contains(t, StringComparer.Ordinal))
            .WithMessage("The selected widget type is invalid.")
            .OverridePropertyName("widget_type"));
        _ = RuleFor(i => i.Dataset.Value)
            .Must(d => d is null || DatasetKey.IsMatch(d))
            .WithMessage("The dataset format is invalid.")
            .OverridePropertyName("dataset");
        _ = RuleFor(i => i.Spec.Value)
            .Must(s => s is null || s.Value.ValueKind == JsonValueKind.Object)
            .WithMessage("The spec field must be an object.")
            .OverridePropertyName("spec");
        _ = RuleFor(i => i.CalculatedMeasures.Value).AreMeasureKeys().OverridePropertyName("calculated_measures");
        _ = RuleFor(i => i.Config).Custom((config, context) => CheckConfig(config.Value, context.AddFailure));
        _ = RuleFor(i => i.Layout.Value!.X).InclusiveBetween(0, 11).OverridePropertyName("layout.x").When(i => i.Layout.Value is not null);
        _ = RuleFor(i => i.Layout.Value!.Y).InclusiveBetween(0, 1000).OverridePropertyName("layout.y").When(i => i.Layout.Value is not null);
        _ = RuleFor(i => i.Layout.Value!.W).InclusiveBetween(1, 12).OverridePropertyName("layout.w").When(i => i.Layout.Value is not null);
        _ = RuleFor(i => i.Layout.Value!.H).InclusiveBetween(1, 40).OverridePropertyName("layout.h").When(i => i.Layout.Value is not null);
    }

    [GeneratedRegex(WidgetRules.DatasetPattern, RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex DatasetKey { get; }

    private static void CheckConfig(JsonElement? config, Action<string, string> fail)
    {
        if (config is not { } value || value.ValueKind is JsonValueKind.Null)
        {
            return;
        }

        if (value.ValueKind != JsonValueKind.Object)
        {
            // An empty list is how some clients send an empty object.
            if (value.ValueKind != JsonValueKind.Array || value.GetArrayLength() > 0)
            {
                fail("config", "The config field must be an object.");
            }

            return;
        }

        if (!value.TryGetProperty("drill_path", out var path) || path.ValueKind == JsonValueKind.Null)
        {
            return;
        }

        if (path.ValueKind != JsonValueKind.Array || path.GetArrayLength() > WidgetRules.MaxDrill)
        {
            fail("config.drill_path", "The drill path must be a list of at most 6 dimensions.");
            return;
        }

        for (var index = 0; index < path.GetArrayLength(); index++)
        {
            var item = path[index];
            if (item.ValueKind != JsonValueKind.String || item.GetString() is not { Length: > 0 and <= WidgetRules.MaxKeyLength })
            {
                fail(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"config.drill_path.{index}"), "A dimension key is required.");
            }
        }
    }
}
