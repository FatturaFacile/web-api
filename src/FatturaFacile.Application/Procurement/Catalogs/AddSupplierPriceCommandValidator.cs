// <copyright file="AddSupplierPriceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Validates a price (Laravel "StoreSupplierPriceRequest").
/// </summary>
public sealed class AddSupplierPriceCommandValidator : AbstractValidator<AddSupplierPriceCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddSupplierPriceCommandValidator"/> class.
    /// </summary>
    public AddSupplierPriceCommandValidator()
    {
        _ = RuleFor(c => c.Input.Currency.Value)
            .Length(SupplierPriceList.CurrencyLength)
            .WithMessage("The currency field must be 3 characters.")
            .When(c => !string.IsNullOrWhiteSpace(c.Input.Currency.Value))
            .OverridePropertyName("currency");
        _ = RuleFor(c => c.Input.MinQuantity.Value)
            .GreaterThan(0m)
            .WithMessage("The min quantity field must be greater than 0.")
            .When(c => c.Input.MinQuantity.Value is not null)
            .OverridePropertyName("min_quantity");
        _ = RuleFor(c => c.Input.MinQuantity.Value)
            .Must(value => ProcurementInputs.HasAtMostDecimals(value!.Value, SupplierPriceList.Scale))
            .WithMessage("The min quantity field must have 0-4 decimal places.")
            .When(c => c.Input.MinQuantity.Value is not null)
            .OverridePropertyName("min_quantity");
        _ = RuleFor(c => c.Input.UnitPrice.Value)
            .NotNull()
            .WithMessage("The unit price field is required.")
            .OverridePropertyName("unit_price");
        _ = RuleFor(c => c.Input.UnitPrice.Value)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("The unit price field must be at least 0.")
            .When(c => c.Input.UnitPrice.Value is not null)
            .OverridePropertyName("unit_price");
        _ = RuleFor(c => c.Input.UnitPrice.Value)
            .Must(value => ProcurementInputs.HasAtMostDecimals(value!.Value, SupplierPriceList.Scale))
            .WithMessage("The unit price field must have 0-4 decimal places.")
            .When(c => c.Input.UnitPrice.Value is not null)
            .OverridePropertyName("unit_price");
        _ = RuleFor(c => c.Input.ValidFrom.Value)
            .NotNull()
            .WithMessage("The valid from field is required.")
            .OverridePropertyName("valid_from");
        _ = RuleFor(c => c.Input.ValidTo.Value)
            .Must((command, validTo) => validTo >= command.Input.ValidFrom.Value)
            .WithMessage("The valid to field must be a date after or equal to valid from.")
            .When(c => c.Input.ValidTo.Value is not null && c.Input.ValidFrom.Value is not null)
            .OverridePropertyName("valid_to");
    }
}
