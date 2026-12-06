// <copyright file="ListNumberingSeriesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.NumberingSeries;

/// <summary>
/// Validates <see cref="ListNumberingSeriesQuery"/> with the rules of Laravel "NumberingSeriesIndexRequest".
/// </summary>
public sealed class ListNumberingSeriesQueryValidator : AbstractValidator<ListNumberingSeriesQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListNumberingSeriesQueryValidator"/> class.
    /// </summary>
    public ListNumberingSeriesQueryValidator()
    {
        _ = When(q => !string.IsNullOrWhiteSpace(q.DocumentType), () =>
            RuleFor(q => q.DocumentType)
                .MaximumLength(50)
                .WithMessage("The document type field must not be greater than 50 characters.")
                .OverridePropertyName("document_type"));

        _ = When(q => !string.IsNullOrWhiteSpace(q.FiscalYear), () =>
            RuleFor(q => q.FiscalYear)
                .Cascade(CascadeMode.Stop)
                .Must(value => NumberingSeriesRules.TryReadYear(value, out _))
                .WithMessage("The fiscal year field must be an integer.")
                .Must(value => NumberingSeriesRules.TryReadYear(value, out var year) && year is >= NumberingSeriesRules.MinFiscalYear and <= NumberingSeriesRules.MaxFiscalYear)
                .WithMessage("The fiscal year field must be between 2000 and 2100.")
                .OverridePropertyName("fiscal_year"));
    }
}
