// <copyright file="ApplyReorderRulesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Checks an apply request: forecasts or products are required.</summary>
public sealed class ApplyReorderRulesCommandValidator : AbstractValidator<ApplyReorderRulesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ApplyReorderRulesCommandValidator"/> class.</summary>
    public ApplyReorderRulesCommandValidator()
    {
        RequireIds("forecast_ids", c => c.ForecastIds, c => c.ProductIds);
        RequireIds("product_ids", c => c.ProductIds, c => c.ForecastIds);
    }

    private void RequireIds(
        string field,
        Func<ApplyReorderRulesCommand, IReadOnlyList<Guid?>?> ids,
        Func<ApplyReorderRulesCommand, IReadOnlyList<Guid?>?> other) =>
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var values = ids(command);
            if (values is null or { Count: 0 })
            {
                if (other(command) is null or { Count: 0 })
                {
                    context.AddFailure(field, $"The {field.Replace('_', ' ')} field is required.");
                }
            }
            else if (values.Count > ForecastingRules.MaxApplyIds)
            {
                context.AddFailure(field, $"The {field.Replace('_', ' ')} field must not have more than {ForecastingRules.MaxApplyIds} items.");
            }
            else if (values.Any(v => v is null))
            {
                context.AddFailure(field, $"The {field.Replace('_', ' ')} field must contain valid UUIDs.");
            }
        });
}
