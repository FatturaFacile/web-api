// <copyright file="StoreFrameworkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.Orders;

/// <summary>
/// Stores a framework agreement or a sales order (call-off) ("POST /api/v1/sales-bounded-context/orders").
/// </summary>
public sealed record StoreFrameworkOrderCommand : ICommand<SbcFrameworkOrderDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the order kind (required).
    /// </summary>
    public Optional<string?> OrderKind { get; init; }

    /// <summary>
    /// Gets the framework order identifier.
    /// </summary>
    public Optional<Guid?> FrameworkOrderId { get; init; }

    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Optional<Guid?> DossierId { get; init; }

    /// <summary>
    /// Gets the quote identifier.
    /// </summary>
    public Optional<Guid?> QuoteId { get; init; }

    /// <summary>
    /// Gets the order number.
    /// </summary>
    public Optional<string?> OrderNumber { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the ceiling amount.
    /// </summary>
    public Optional<decimal?> CeilingAmount { get; init; }

    /// <summary>
    /// Gets the valid from.
    /// </summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>
    /// Gets the valid to.
    /// </summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>
    /// Gets the ATP quantity.
    /// </summary>
    public Optional<decimal?> AtpQty { get; init; }

    /// <summary>
    /// Gets the CTP quantity.
    /// </summary>
    public Optional<decimal?> CtpQty { get; init; }

    /// <summary>
    /// Gets the requested quantity.
    /// </summary>
    public Optional<decimal?> RequestedQty { get; init; }

    /// <summary>
    /// Gets the shipped quantity.
    /// </summary>
    public Optional<decimal?> ShippedQty { get; init; }

    /// <summary>
    /// Gets the total amount.
    /// </summary>
    public Optional<decimal?> TotalAmount { get; init; }

    /// <summary>
    /// Gets the lines.
    /// </summary>
    public Optional<JsonElement?> Lines { get; init; }
}
