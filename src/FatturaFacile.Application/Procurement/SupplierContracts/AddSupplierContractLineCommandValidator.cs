// <copyright file="AddSupplierContractLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Validates an agreement line (Laravel "StoreContractLineRequest").
/// </summary>
public sealed class AddSupplierContractLineCommandValidator : AbstractValidator<AddSupplierContractLineCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddSupplierContractLineCommandValidator"/> class.
    /// </summary>
    /// <param name="catalogs">The catalogue entries.</param>
    public AddSupplierContractLineCommandValidator(IRepository<SupplierCatalog> catalogs)
    {
        ArgumentNullException.ThrowIfNull(catalogs);
        _ = RuleFor(c => c.Input.SupplierCatalogId.Value)
            .MustAsync(async (id, cancellationToken) => await catalogs.AnyAsync(c => c.Id == id!.Value, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected supplier catalog id is invalid.")
            .When(c => c.Input.SupplierCatalogId.Value is not null)
            .OverridePropertyName("supplier_catalog_id");
        _ = RuleFor(c => c.Input.Description.Value)
            .NotEmpty()
            .WithMessage("The description field is required.")
            .OverridePropertyName("description");
        _ = RuleFor(c => c.Input.Description.Value)
            .MaximumLength(SupplierContractLine.DescriptionMaxLength)
            .WithMessage("The description field must not be greater than 255 characters.")
            .OverridePropertyName("description");
        _ = RuleFor(c => c.Input.Uom.Value)
            .MaximumLength(SupplierContractLine.UomMaxLength)
            .WithMessage("The uom field must not be greater than 20 characters.")
            .OverridePropertyName("uom");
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
            .Must(value => ProcurementInputs.HasAtMostDecimals(value!.Value, SupplierContractLine.Scale))
            .WithMessage("The unit price field must have 0-4 decimal places.")
            .When(c => c.Input.UnitPrice.Value is not null)
            .OverridePropertyName("unit_price");
        _ = RuleFor(c => c.Input.TaxRate.Value)
            .InclusiveBetween(from: 0m, to: 100m)
            .WithMessage("The tax rate field must be between 0 and 100.")
            .When(c => c.Input.TaxRate.Value is not null)
            .OverridePropertyName("tax_rate");
        _ = RuleFor(c => c.Input.TaxRate.Value)
            .Must(value => ProcurementInputs.HasAtMostTwoDecimals(value!.Value))
            .WithMessage("The tax rate field must have 0-2 decimal places.")
            .When(c => c.Input.TaxRate.Value is not null)
            .OverridePropertyName("tax_rate");
        _ = RuleFor(c => c.Input.CommittedQuantity.Value)
            .GreaterThan(0m)
            .WithMessage("The committed quantity field must be greater than 0.")
            .When(c => c.Input.CommittedQuantity.Value is not null)
            .OverridePropertyName("committed_quantity");
        _ = RuleFor(c => c.Input.CommittedQuantity.Value)
            .Must(value => ProcurementInputs.HasAtMostDecimals(value!.Value, SupplierContractLine.Scale))
            .WithMessage("The committed quantity field must have 0-4 decimal places.")
            .When(c => c.Input.CommittedQuantity.Value is not null)
            .OverridePropertyName("committed_quantity");
        _ = RuleFor(c => c.Input.PriceValidFrom.Value)
            .NotNull()
            .WithMessage("The price valid from field is required.")
            .OverridePropertyName("price_valid_from");
        _ = RuleFor(c => c.Input.PriceValidTo.Value)
            .Must((command, validTo) => validTo >= command.Input.PriceValidFrom.Value)
            .WithMessage("The price valid to field must be a date after or equal to price valid from.")
            .When(c => c.Input.PriceValidTo.Value is not null && c.Input.PriceValidFrom.Value is not null)
            .OverridePropertyName("price_valid_to");
    }
}
