// <copyright file="SupplierContractLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// The fields of an agreement line in a request to add an item to a framework agreement (Laravel "StoreContractLineRequest").
/// </summary>
public sealed record SupplierContractLineInput
{
    /// <summary>
    /// Gets the catalogue entry of the item (it has to belong to the supplier of the agreement).
    /// </summary>
    public Optional<Guid?> SupplierCatalogId { get; init; }

    /// <summary>
    /// Gets the description of the item.
    /// </summary>
    public Optional<string?> Description { get; init; }

    /// <summary>
    /// Gets the unit of measure (default PCE).
    /// </summary>
    public Optional<string?> Uom { get; init; }

    /// <summary>
    /// Gets the agreed unit price.
    /// </summary>
    public Optional<decimal?> UnitPrice { get; init; }

    /// <summary>
    /// Gets the tax rate in percent (default 22).
    /// </summary>
    public Optional<decimal?> TaxRate { get; init; }

    /// <summary>
    /// Gets the committed quantity.
    /// </summary>
    public Optional<decimal?> CommittedQuantity { get; init; }

    /// <summary>
    /// Gets the first day the price applies.
    /// </summary>
    public Optional<DateOnly?> PriceValidFrom { get; init; }

    /// <summary>
    /// Gets the last day the price applies.
    /// </summary>
    public Optional<DateOnly?> PriceValidTo { get; init; }
}
