// <copyright file="BudgetPreviewQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying;
using FluentValidation;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Validates <see cref="BudgetPreviewQuery"/> with the rules of Laravel "BudgetPreviewRequest".
/// </summary>
public sealed class BudgetPreviewQueryValidator : AbstractValidator<BudgetPreviewQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BudgetPreviewQueryValidator"/> class.
    /// </summary>
    public BudgetPreviewQueryValidator()
    {
        _ = RuleFor(q => q.Currency.Value)
            .Must(currency => StatusMatch.In(currency, "CHF", "EUR"))
            .WithMessage("The currency must be CHF or EUR.")
            .When(q => q.Currency.Value is not null)
            .OverridePropertyName("currency");
        _ = RuleFor(q => q.FiscalYear.Value)
            .InclusiveBetween(2000, 2100)
            .WithMessage("The fiscal year must be between 2000 and 2100.")
            .When(q => q.FiscalYear.Value is not null)
            .OverridePropertyName("fiscal_year");
        _ = RuleFor(q => q.Lines.Value)
            .NotNull()
            .WithMessage("The lines field is required.")
            .OverridePropertyName("lines");
        _ = RuleFor(q => q.Lines.Value)
            .Must(lines => lines!.Count > 0)
            .WithMessage("The lines field must have at least 1 items.")
            .When(q => q.Lines.Value is not null)
            .OverridePropertyName("lines");
        _ = RuleForEach(q => q.Lines.Value)
            .Must(line => line.Quantity > 0m)
            .WithMessage("The quantity must be greater than zero.")
            .Must(line => line.EstimatedUnitPrice is >= 0m)
            .WithMessage("The estimated unit price must be zero or more.")
            .OverridePropertyName("lines");
    }
}
