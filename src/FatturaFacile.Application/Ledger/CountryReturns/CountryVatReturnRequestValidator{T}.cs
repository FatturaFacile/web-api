// <copyright file="CountryVatReturnRequestValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Validates the period and the credit of a national VAT return request. The Laravel spec lists no rules for these routes; the
/// period is required (the return cannot be filled without it), the last day is not before the first and the credit is not negative.
/// </summary>
/// <typeparam name="T">The request type.</typeparam>
public abstract class CountryVatReturnRequestValidator<T> : AbstractValidator<T>
    where T : ICountryVatReturnRequest
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CountryVatReturnRequestValidator{T}"/> class.
    /// </summary>
    protected CountryVatReturnRequestValidator()
    {
        _ = RuleFor(q => q.From)
            .NotNull()
            .WithMessage("The from field is required.")
            .OverridePropertyName("from");
        _ = RuleFor(q => q.To)
            .NotNull()
            .WithMessage("The to field is required.")
            .OverridePropertyName("to");
        _ = RuleFor(q => q.To)
            .Must((query, to) => to >= query.From)
            .When(q => q.From is not null && q.To is not null)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
        _ = RuleFor(q => q.Credit)
            .Must(credit => credit >= 0m)
            .When(q => q.Credit is not null)
            .WithMessage("The credit field must be at least 0.")
            .OverridePropertyName("credit");
    }
}
