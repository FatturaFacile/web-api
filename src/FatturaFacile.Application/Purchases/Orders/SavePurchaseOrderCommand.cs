// <copyright file="SavePurchaseOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// Creates a purchase order ("POST /api/v1/purchases/orders", full validation) or updates the supplied fields of one ("PUT
/// /api/v1/purchases/orders/{id}", partial validation). Supplied lines replace the stored ones and the totals are
/// recomputed.
/// </summary>
/// <param name="Id">The order to update, or <see langword="null"/> to create one.</param>
public sealed record SavePurchaseOrderCommand(Guid? Id = null) : ICommand<PurchaseOrderDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the supplier contact.
    /// </summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>
    /// Gets the document date.
    /// </summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>
    /// Gets the delivery due date.
    /// </summary>
    public Optional<DateOnly?> DeliveryDueDate { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the lines.
    /// </summary>
    public Optional<IReadOnlyList<PurchaseOrderLineInput>?> Items { get; init; }
}
