// <copyright file="SaveSalesOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Creates a sales order ("POST /api/v1/sales/orders", full validation) or updates the supplied fields of one ("PUT|PATCH
/// /api/v1/sales/orders/{id}", partial validation). Supplied lines replace the stored ones and the totals are
/// recomputed.
/// </summary>
/// <param name="Id">The order to update, or <see langword="null"/> to create one.</param>
public sealed record SaveSalesOrderCommand(Guid? Id = null) : ICommand<SalesOrderDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the customer contact.
    /// </summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>
    /// Gets the document date.
    /// </summary>
    public Optional<DateOnly?> Date { get; init; }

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
    public Optional<IReadOnlyList<SalesOrderLineInput>?> Items { get; init; }

    /// <summary>
    /// Gets the due date.
    /// </summary>
    public Optional<DateOnly?> DueDate { get; init; }

    /// <summary>
    /// Gets the Incoterm.
    /// </summary>
    public Optional<string?> Incoterm { get; init; }

    /// <summary>
    /// Gets the place the Incoterm refers to.
    /// </summary>
    public Optional<string?> IncotermPlace { get; init; }

    /// <summary>
    /// Gets the status given by hand (see "SalesOrderStatus.Manual").
    /// </summary>
    public Optional<string?> Status { get; init; }
}
