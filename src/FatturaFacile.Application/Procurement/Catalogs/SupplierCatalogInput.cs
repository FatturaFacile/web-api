// <copyright file="SupplierCatalogInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// The fields of a catalogue entry in a registration or an update request (Laravel "StoreSupplierCatalogRequest"). An absent
/// field is left alone by an update.
/// </summary>
public sealed record SupplierCatalogInput
{
    /// <summary>
    /// Gets the supplier (required on registration, prohibited on update).
    /// </summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>
    /// Gets the part number of the supplier (unique per supplier).
    /// </summary>
    public Optional<string?> SupplierPartNumber { get; init; }

    /// <summary>
    /// Gets the internal SKU of the stock item.
    /// </summary>
    public Optional<string?> InternalSku { get; init; }

    /// <summary>
    /// Gets the name of the item.
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public Optional<string?> Description { get; init; }

    /// <summary>
    /// Gets the unit of measure.
    /// </summary>
    public Optional<string?> Uom { get; init; }

    /// <summary>
    /// Gets the lead time in days.
    /// </summary>
    public Optional<int?> LeadTimeDays { get; init; }

    /// <summary>
    /// Gets the minimum order quantity.
    /// </summary>
    public Optional<decimal?> MinimumOrderQuantity { get; init; }

    /// <summary>
    /// Gets a value indicating whether the entry can be ordered.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }
}
