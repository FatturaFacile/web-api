// <copyright file="GetEnasarcoSummaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// Validates <see cref="GetEnasarcoSummaryQuery"/>: the year (2000 to 2100) is required; the quarter is optional (1 to 4).
/// </summary>
public sealed class GetEnasarcoSummaryQueryValidator : AbstractValidator<GetEnasarcoSummaryQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetEnasarcoSummaryQueryValidator"/> class.
    /// </summary>
    public GetEnasarcoSummaryQueryValidator()
    {
        _ = RuleFor(q => q.Year)
            .NotNull()
            .WithMessage("The year field is required.")
            .OverridePropertyName("year");
        _ = RuleFor(q => q.Year)
            .InclusiveBetween(CalculateTaxSettlementCommandValidator.MinYear, CalculateTaxSettlementCommandValidator.MaxYear)
            .When(q => q.Year is not null)
            .WithMessage($"The year field must be between {CalculateTaxSettlementCommandValidator.MinYear} and {CalculateTaxSettlementCommandValidator.MaxYear}.")
            .OverridePropertyName("year");
        _ = RuleFor(q => q.Quarter)
            .InclusiveBetween(1, 4)
            .When(q => q.Quarter is not null)
            .WithMessage("The quarter field must be between 1 and 4.")
            .OverridePropertyName("quarter");
    }
}
