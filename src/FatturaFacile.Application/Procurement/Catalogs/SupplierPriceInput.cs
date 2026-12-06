// <copyright file="SupplierPriceInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// The fields of a price in a request to add a price to a catalogue entry (Laravel "StoreSupplierPriceRequest").
/// </summary>
public sealed record SupplierPriceInput
{
    /// <summary>
    /// Gets the ISO 4217 currency (default EUR).
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the quantity break (default 1).
    /// </summary>
    public Optional<decimal?> MinQuantity { get; init; }

    /// <summary>
    /// Gets the unit price.
    /// </summary>
    public Optional<decimal?> UnitPrice { get; init; }

    /// <summary>
    /// Gets the first day of validity.
    /// </summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>
    /// Gets the last day of validity.
    /// </summary>
    public Optional<DateOnly?> ValidTo { get; init; }
}
