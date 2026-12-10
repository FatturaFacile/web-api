// <copyright file="SaveDashboardLayoutCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Dashboard.Widgets;
using FatturaFacile.Domain.Dashboard;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Validates <see cref="SaveDashboardLayoutCommand"/>: the widgets must exist, be distinct, fit in the grid and have
/// valid settings.
/// </summary>
public sealed class SaveDashboardLayoutCommandValidator : AbstractValidator<SaveDashboardLayoutCommand>
{
    private const int MaxRow = 1000;
    private const int MaxHeight = 50;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveDashboardLayoutCommandValidator"/> class.
    /// </summary>
    /// <param name="registry">The widgets.</param>
    public SaveDashboardLayoutCommandValidator(WidgetRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Name.HasValue && command.Name.Value is null)
            {
                context.AddFailure("name", "The name field must be a string.");
            }
            else if (command.Name.Value?.Length > DashboardLayout.NameMaxLength)
            {
                context.AddFailure("name", $"The name field must not be greater than {DashboardLayout.NameMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
            }

            if (command.WidgetsLayout.Value is not { } layout)
            {
                context.AddFailure("widgets_layout", "The widgets layout field must be present.");
                return;
            }

            if (layout.Count > registry.Ids.Count)
            {
                context.AddFailure("widgets_layout", $"The widgets layout field must not have more than {registry.Ids.Count.ToString(CultureInfo.InvariantCulture)} items.");
            }

            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (var index = 0; index < layout.Count; index++)
            {
                foreach (var failure in Check(layout[index], index, registry, seen))
                {
                    context.AddFailure(failure);
                }
            }
        });
    }

    private static IEnumerable<ValidationFailure> Check(WidgetPlacementInput entry, int index, WidgetRegistry registry, HashSet<string> seen)
    {
        var prefix = $"widgets_layout.{index.ToString(CultureInfo.InvariantCulture)}";
        var failures = new List<ValidationFailure>();
        if (string.IsNullOrWhiteSpace(entry.WidgetId))
        {
            failures.Add(new ValidationFailure($"{prefix}.widget_id", "The widget id field is required."));
        }
        else if (!seen.Add(entry.WidgetId))
        {
            failures.Add(new ValidationFailure($"{prefix}.widget_id", "The widget id field has a duplicate value."));
        }
        else if (!registry.Has(entry.WidgetId))
        {
            failures.Add(new ValidationFailure($"{prefix}.widget_id", $"The dashboard widget \"{entry.WidgetId}\" does not exist."));
        }

        var xValid = Range(failures, prefix, "x", entry.X, 0, WidgetRegistry.GridColumns - 1);
        _ = Range(failures, prefix, "y", entry.Y, 0, MaxRow);
        var wValid = Range(failures, prefix, "w", entry.W, 1, WidgetRegistry.GridColumns);
        _ = Range(failures, prefix, "h", entry.H, 1, MaxHeight);
        if (xValid && wValid && entry.X!.Value + entry.W!.Value > WidgetRegistry.GridColumns)
        {
            failures.Add(new ValidationFailure($"{prefix}.w", $"The widget does not fit in the {WidgetRegistry.GridColumns.ToString(CultureInfo.InvariantCulture)} column grid."));
        }

        if (registry.Has(entry.WidgetId) && entry.Settings is { } settings)
        {
            failures.AddRange(registry.Get(entry.WidgetId!).ValidateSettings(settings)
                .Select(error => new ValidationFailure($"{prefix}.settings.{error.Key}", error.Value)));
        }

        return failures;
    }

    private static bool Range(List<ValidationFailure> failures, string prefix, string field, int? value, int min, int max)
    {
        if (value is null)
        {
            failures.Add(new ValidationFailure($"{prefix}.{field}", $"The {field} field is required."));
            return false;
        }

        if (value < min || value > max)
        {
            failures.Add(new ValidationFailure($"{prefix}.{field}", $"The {field} field must be between {min.ToString(CultureInfo.InvariantCulture)} and {max.ToString(CultureInfo.InvariantCulture)}."));
            return false;
        }

        return true;
    }
}
