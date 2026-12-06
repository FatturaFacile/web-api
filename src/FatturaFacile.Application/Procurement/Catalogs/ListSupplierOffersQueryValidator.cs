// <copyright file="ListSupplierOffersQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Validates <see cref="ListSupplierOffersQuery"/>: "sku" is required (at most 100 characters) and "quantity" is a positive number
/// with up to four decimals.
/// </summary>
public sealed class ListSupplierOffersQueryValidator : AbstractValidator<ListSupplierOffersQuery>
{
    /// <summary>
    /// The maximum length of the SKU.
    /// </summary>
    public const int SkuMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListSupplierOffersQueryValidator"/> class.
    /// </summary>
    public ListSupplierOffersQueryValidator()
    {
        _ = RuleFor(q => q.Sku)
            .Must(text => !string.IsNullOrWhiteSpace(text))
            .WithMessage("The sku field is required.")
            .OverridePropertyName("sku");
        _ = RuleFor(q => q.Sku)
            .Must(text => text!.Trim().Length <= SkuMaxLength)
            .WithMessage("The sku field must not be greater than 100 characters.")
            .When(q => !string.IsNullOrWhiteSpace(q.Sku))
            .OverridePropertyName("sku");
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
    }
}
