// <copyright file="DropshipmentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// The request that places the supplier order of a dropship sales order.
/// </summary>
public sealed record DropshipmentInput
{
    /// <summary>
    /// Gets the dropship sales order.
    /// </summary>
    public Guid? SalesOrderId { get; init; }

    /// <summary>
    /// Gets the supplier.
    /// </summary>
    public Guid? SupplierId { get; init; }

    /// <summary>
    /// Gets the expected delivery date.
    /// </summary>
    public DateOnly? ExpectedDeliveryDate { get; init; }

    /// <summary>
    /// Gets the currency (three letters).
    /// </summary>
    public string? Currency { get; init; }

    /// <summary>
    /// Gets the exchange rate to the accounting currency.
    /// </summary>
    public decimal? ExchangeRate { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; init; }

    /// <summary>
    /// Gets the delivery address.
    /// </summary>
    public DropshipAddressInput? DeliveryAddress { get; init; }

    /// <summary>
    /// Gets the lines to order; every item of the sales order when empty.
    /// </summary>
    public IReadOnlyList<DropshipLineInput>? Lines { get; init; }
}
