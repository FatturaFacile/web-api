// <copyright file="GetSupplierCatalogPriceQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Validates the quantity and the day of a price lookup.
/// </summary>
public sealed class GetSupplierCatalogPriceQueryValidator : AbstractValidator<GetSupplierCatalogPriceQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetSupplierCatalogPriceQueryValidator"/> class.
    /// </summary>
    public GetSupplierCatalogPriceQueryValidator()
    {
        _ = RuleFor(q => q.Quantity)
            .Must(text => ProcurementInputs.DecimalNumber(text) is not null)
            .WithMessage("The quantity field must be a number.")
            .When(q => !string.IsNullOrWhiteSpace(q.Quantity))
            .OverridePropertyName("quantity");
        _ = RuleFor(q => q.Quantity)
            .Must(text => ProcurementInputs.DecimalNumber(text) is > 0m)
            .WithMessage("The quantity field must be greater than 0.")
            .When(q => ProcurementInputs.DecimalNumber(q.Quantity) is not null)
            .OverridePropertyName("quantity");
        _ = RuleFor(q => q.Quantity)
            .Must(text => ProcurementInputs.HasAtMostDecimals(ProcurementInputs.DecimalNumber(text)!.Value, SupplierPriceList.Scale))
            .WithMessage("The quantity field must have 0-4 decimal places.")
            .When(q => ProcurementInputs.DecimalNumber(q.Quantity) is not null)
            .OverridePropertyName("quantity");
        _ = RuleFor(q => q.Date)
            .Must(text => ProcurementInputs.StrictDay(text) is not null)
            .WithMessage("The date field must match the format Y-m-d.")
            .When(q => !string.IsNullOrWhiteSpace(q.Date))
            .OverridePropertyName("date");
    }
}
