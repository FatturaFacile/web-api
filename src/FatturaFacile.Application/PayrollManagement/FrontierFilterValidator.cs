// <copyright file="FrontierFilterValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates the year, the regime and the search text of a request with a <see cref="FrontierFilter"/>.</summary>
/// <typeparam name="T">The request type.</typeparam>
public abstract class FrontierFilterValidator<T> : AbstractValidator<T>
    where T : IFrontierFiltered
{
    /// <summary>Initializes a new instance of the <see cref="FrontierFilterValidator{T}"/> class.</summary>
    protected FrontierFilterValidator()
    {
        _ = RuleFor(request => request.Filter).Custom((filter, context) =>
        {
            if (filter.Year is { } year && (year < FrontierFilter.MinimumYear || year > FrontierFilter.MaximumYear))
            {
                context.AddFailure("year", string.Create(CultureInfo.InvariantCulture, $"The year field must be between {FrontierFilter.MinimumYear} and {FrontierFilter.MaximumYear}."));
            }

            if (filter.Regime is not null && !FrontierFilter.Regimes.Contains(filter.Regime, StringComparer.Ordinal))
            {
                context.AddFailure("regime", "The selected regime is invalid.");
            }

            if (filter.Search is { Length: > FrontierFilter.MaximumSearchLength })
            {
                context.AddFailure("search", string.Create(CultureInfo.InvariantCulture, $"The search field must not be greater than {FrontierFilter.MaximumSearchLength} characters."));
            }
        });
    }
}
