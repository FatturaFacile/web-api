// <copyright file="ListEnasarcoPrincipalStatementsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// Validates <see cref="ListEnasarcoPrincipalStatementsQuery"/>: the year (2000 to 2100) and the quarter (1 to 4) are required.
/// </summary>
public sealed class ListEnasarcoPrincipalStatementsQueryValidator : AbstractValidator<ListEnasarcoPrincipalStatementsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListEnasarcoPrincipalStatementsQueryValidator"/> class.
    /// </summary>
    public ListEnasarcoPrincipalStatementsQueryValidator()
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
            .NotNull()
            .WithMessage("The quarter field is required.")
            .OverridePropertyName("quarter");
        _ = RuleFor(q => q.Quarter)
            .InclusiveBetween(1, 4)
            .When(q => q.Quarter is not null)
            .WithMessage("The quarter field must be between 1 and 4.")
            .OverridePropertyName("quarter");
    }
}
