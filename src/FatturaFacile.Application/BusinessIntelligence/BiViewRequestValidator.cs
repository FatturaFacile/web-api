// <copyright file="BiViewRequestValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Validates <see cref="BiViewRequest"/>.</summary>
public sealed class BiViewRequestValidator : AbstractValidator<BiViewRequest>
{
    private const string Prefix = "filters.";

    /// <summary>Initializes a new instance of the <see cref="BiViewRequestValidator"/> class.</summary>
    public BiViewRequestValidator()
    {
        _ = RuleFor(v => v.Filters).Custom((filters, context) =>
        {
            // The viewer sends "period" and "filters" at the top of the query string, not inside an envelope.
            foreach (var (field, message) in DashboardFilters.Errors(filters))
            {
                context.AddFailure(field.StartsWith(Prefix, StringComparison.Ordinal) ? field[Prefix.Length..] : field, message);
            }
        });
        _ = RuleFor(v => v.Drill).Custom((steps, context) =>
        {
            if (steps.Count > WidgetRules.MaxDrill)
            {
                context.AddFailure("drill", "A drill-down has at most 6 steps.");
                return;
            }

            for (var index = 0; index < steps.Count; index++)
            {
                if (steps[index].Dimension is not { Length: > 0 and <= WidgetRules.MaxKeyLength })
                {
                    context.AddFailure(string.Create(CultureInfo.InvariantCulture, $"drill.{index}.dimension"), "The dimension of a drill step is required.");
                }
            }
        });
    }
}
