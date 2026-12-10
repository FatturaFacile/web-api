// <copyright file="IInventoryBookRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// The parameters of an inventory book (the legacy "InventoryBookRequest"): the query of "GET book" and the body of "POST book/exports".
/// </summary>
public interface IInventoryBookRequest
{
    /// <summary>
    /// Gets the fiscal year (required, 1900 to 2999).
    /// </summary>
    public Optional<int?> Year { get; }

    /// <summary>
    /// Gets the valuation date, which must fall in the fiscal year (default: its last day).
    /// </summary>
    public Optional<DateOnly?> AsOf { get; }

    /// <summary>
    /// Gets the warehouse to limit the book to.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; }

    /// <summary>
    /// Gets the output format: "json" or "csv".
    /// </summary>
    public Optional<string?> Format { get; }

    /// <summary>
    /// Gets a value indicating whether the period of the valuation date must be closed.
    /// </summary>
    public Optional<bool?> RequireClosed { get; }
}
