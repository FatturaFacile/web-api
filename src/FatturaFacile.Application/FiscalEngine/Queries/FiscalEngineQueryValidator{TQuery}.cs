// <copyright file="FiscalEngineQueryValidator{TQuery}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.FiscalEngine.Queries;

/// <summary>
/// The shared rules of the engine queries.
/// </summary>
/// <typeparam name="TQuery">The query.</typeparam>
public abstract class FiscalEngineQueryValidator<TQuery> : AbstractValidator<TQuery>
    where TQuery : IFiscalEngineQuery
{
    private const decimal MaxAmount = 999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="FiscalEngineQueryValidator{TQuery}"/> class.</summary>
    protected FiscalEngineQueryValidator()
    {
        _ = RuleFor(q => q.On)
            .Must(value => FiscalEngineFormats.Date(value) is not null)
            .When(q => !string.IsNullOrEmpty(q.On))
            .WithMessage("The on field must match the format Y-m-d.")
            .OverridePropertyName("on");
        _ = RuleFor(q => q.Amount)
            .Must(value => decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var amount) && amount is >= 0m and <= MaxAmount)
            .When(q => !string.IsNullOrEmpty(q.Amount))
            .WithMessage("The amount field must be a number between 0 and 999999999999.")
            .OverridePropertyName("amount");
        _ = RuleFor(q => q.Code)
            .Must(FiscalEngineFormats.IsCode)
            .When(q => !string.IsNullOrEmpty(q.Code))
            .WithMessage("The code field format is invalid.")
            .OverridePropertyName("code");
    }
}
