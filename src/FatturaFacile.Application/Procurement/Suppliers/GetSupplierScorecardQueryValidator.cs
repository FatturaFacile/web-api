// <copyright file="GetSupplierScorecardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Validates the year and the quarter of a scorecard request: a value that is not a whole number is ignored (the current
/// period applies), a year outside the supported range is refused.
/// </summary>
public sealed class GetSupplierScorecardQueryValidator : AbstractValidator<GetSupplierScorecardQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetSupplierScorecardQueryValidator"/> class.
    /// </summary>
    public GetSupplierScorecardQueryValidator()
    {
        _ = RuleFor(q => q.Year)
            .Must(value => ProcurementInputs.WholeNumber(value) is { } year && year is >= GetSupplierScorecardQuery.MinYear and <= GetSupplierScorecardQuery.MaxYear)
            .WithMessage("The year field must be between 1 and 9000.")
            .When(q => ProcurementInputs.WholeNumber(q.Year) is not null)
            .OverridePropertyName("year");
    }
}
