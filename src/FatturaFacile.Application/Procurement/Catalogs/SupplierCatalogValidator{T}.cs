// <copyright file="SupplierCatalogValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// The rules shared by the registration and the update of a catalogue entry (Laravel "StoreSupplierCatalogRequest"). A
/// registration requires the supplier, the part number and the name; an update refuses the supplier and validates only the
/// fields that were sent. The part number is unique per supplier.
/// </summary>
/// <typeparam name="T">The request.</typeparam>
public abstract class SupplierCatalogValidator<T> : AbstractValidator<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SupplierCatalogValidator{T}"/> class.
    /// </summary>
    /// <param name="read">Reads the entry fields from the request.</param>
    /// <param name="targetId">Reads the entry being updated, or <see langword="null"/> on a registration.</param>
    /// <param name="suppliers">The suppliers.</param>
    /// <param name="catalogs">The catalogue entries.</param>
    /// <param name="creating">Whether the request registers an entry.</param>
    protected SupplierCatalogValidator(Func<T, SupplierCatalogInput> read, Func<T, Guid?> targetId, IRepository<Supplier> suppliers, IRepository<SupplierCatalog> catalogs, bool creating)
    {
        ArgumentNullException.ThrowIfNull(read);
        ArgumentNullException.ThrowIfNull(targetId);
        ArgumentNullException.ThrowIfNull(suppliers);
        ArgumentNullException.ThrowIfNull(catalogs);
        Identity(read, targetId, suppliers, catalogs, creating);
        Terms(read);
    }

    private static async Task<bool> IsPartNumberFreeAsync(IRepository<SupplierCatalog> catalogs, SupplierCatalogInput input, Guid? targetId, string partNumber, CancellationToken cancellationToken)
    {
        var supplierId = input.SupplierId.Value;
        if (targetId is { } id)
        {
            supplierId = (await catalogs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false))?.SupplierId;
        }

        var trimmed = partNumber.Trim();
        return supplierId is not { } supplier
            || !await catalogs.AnyAsync(c => c.SupplierId == supplier && c.SupplierPartNumber == trimmed && c.Id != targetId, cancellationToken).ConfigureAwait(false);
    }

    private static bool ExplicitNull<TValue>(Optional<TValue> field) => field.HasValue && field.Value is null;

    private void Identity(Func<T, SupplierCatalogInput> read, Func<T, Guid?> targetId, IRepository<Supplier> suppliers, IRepository<SupplierCatalog> catalogs, bool creating)
    {
        if (creating)
        {
            _ = RuleFor(r => read(r).SupplierId.Value)
                .NotNull()
                .WithMessage("The supplier id field is required.")
                .OverridePropertyName("supplier_id");
            _ = RuleFor(r => read(r).SupplierPartNumber.Value)
                .NotEmpty()
                .WithMessage("The supplier part number field is required.")
                .OverridePropertyName("supplier_part_number");
            _ = RuleFor(r => read(r).Name.Value)
                .NotEmpty()
                .WithMessage("The name field is required.")
                .OverridePropertyName("name");
            _ = RuleFor(r => read(r).SupplierId.Value)
                .MustAsync(async (id, cancellationToken) => await suppliers.AnyAsync(s => s.Id == id!.Value, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected supplier id is invalid.")
                .When(r => read(r).SupplierId.Value is not null)
                .OverridePropertyName("supplier_id");
        }
        else
        {
            _ = RuleFor(r => read(r).SupplierId.HasValue)
                .Must(sent => !sent)
                .WithMessage("The supplier id field is prohibited.")
                .OverridePropertyName("supplier_id");
            _ = RuleFor(r => read(r).SupplierPartNumber.Value)
                .NotEmpty()
                .WithMessage("The supplier part number field must be a string.")
                .When(r => read(r).SupplierPartNumber.HasValue)
                .OverridePropertyName("supplier_part_number");
            _ = RuleFor(r => read(r).Name.Value)
                .NotEmpty()
                .WithMessage("The name field must be a string.")
                .When(r => read(r).Name.HasValue)
                .OverridePropertyName("name");
        }

        _ = RuleFor(r => read(r).SupplierPartNumber.Value)
            .MaximumLength(SupplierCatalog.CodeMaxLength)
            .WithMessage("The supplier part number field must not be greater than 100 characters.")
            .OverridePropertyName("supplier_part_number");
        _ = RuleFor(r => read(r).SupplierPartNumber.Value)
            .MustAsync((request, partNumber, cancellationToken) => IsPartNumberFreeAsync(catalogs, read(request), targetId(request), partNumber!, cancellationToken))
            .WithMessage("The supplier part number has already been taken.")
            .When(r => !string.IsNullOrWhiteSpace(read(r).SupplierPartNumber.Value))
            .OverridePropertyName("supplier_part_number");
        _ = RuleFor(r => read(r).InternalSku.Value)
            .MaximumLength(SupplierCatalog.CodeMaxLength)
            .WithMessage("The internal sku field must not be greater than 100 characters.")
            .OverridePropertyName("internal_sku");
        _ = RuleFor(r => read(r).Name.Value)
            .MaximumLength(SupplierCatalog.NameMaxLength)
            .WithMessage("The name field must not be greater than 255 characters.")
            .OverridePropertyName("name");
        _ = RuleFor(r => read(r).Description.Value)
            .MaximumLength(SupplierCatalog.DescriptionMaxLength)
            .WithMessage("The description field must not be greater than 2000 characters.")
            .OverridePropertyName("description");
    }

    private void Terms(Func<T, SupplierCatalogInput> read)
    {
        _ = RuleFor(r => read(r).Uom.Value)
            .NotEmpty()
            .WithMessage("The uom field must be a string.")
            .When(r => read(r).Uom.HasValue)
            .OverridePropertyName("uom");
        _ = RuleFor(r => read(r).Uom.Value)
            .MaximumLength(SupplierCatalog.UomMaxLength)
            .WithMessage("The uom field must not be greater than 20 characters.")
            .OverridePropertyName("uom");
        _ = RuleFor(r => read(r).LeadTimeDays)
            .Must(field => !ExplicitNull(field))
            .WithMessage("The lead time days field must be an integer.")
            .OverridePropertyName("lead_time_days");
        _ = RuleFor(r => read(r).LeadTimeDays.Value)
            .GreaterThanOrEqualTo(0)
            .WithMessage("The lead time days field must be at least 0.")
            .When(r => read(r).LeadTimeDays.Value is not null)
            .OverridePropertyName("lead_time_days");
        _ = RuleFor(r => read(r).LeadTimeDays.Value)
            .LessThanOrEqualTo(SupplierCatalog.MaxLeadTimeDays)
            .WithMessage("The lead time days field must not be greater than 3650.")
            .When(r => read(r).LeadTimeDays.Value is not null)
            .OverridePropertyName("lead_time_days");
        _ = RuleFor(r => read(r).MinimumOrderQuantity)
            .Must(field => !ExplicitNull(field))
            .WithMessage("The minimum order quantity field must be a number.")
            .OverridePropertyName("minimum_order_quantity");
        _ = RuleFor(r => read(r).MinimumOrderQuantity.Value)
            .GreaterThan(0m)
            .WithMessage("The minimum order quantity field must be greater than 0.")
            .When(r => read(r).MinimumOrderQuantity.Value is not null)
            .OverridePropertyName("minimum_order_quantity");
        _ = RuleFor(r => read(r).MinimumOrderQuantity.Value)
            .Must(value => ProcurementInputs.HasAtMostDecimals(value!.Value, SupplierCatalog.QuantityScale))
            .WithMessage("The minimum order quantity field must have 0-4 decimal places.")
            .When(r => read(r).MinimumOrderQuantity.Value is not null)
            .OverridePropertyName("minimum_order_quantity");
        _ = RuleFor(r => read(r).IsActive)
            .Must(field => !ExplicitNull(field))
            .WithMessage("The is active field must be true or false.")
            .OverridePropertyName("is_active");
    }
}
