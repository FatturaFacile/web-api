// <copyright file="SalesOrderRegistrar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Registers a new sales order: the number is taken from the gapless order series of the document year, the lines and
/// totals are written, the order is tracked for insertion and the timeline records its creation. Used by the order
/// request and by the conversion of a quote.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="lines">The line store.</param>
/// <param name="sequence">The document number series.</param>
/// <param name="events">The document timeline.</param>
public sealed class SalesOrderRegistrar(IRepository<SalesOrder> orders, SalesOrderLineStore lines, IDocumentSequence sequence, IDocumentEventRecorder events)
{
    /// <summary>
    /// Creates a draft order; nothing is saved.
    /// </summary>
    /// <param name="contactId">The customer contact.</param>
    /// <param name="date">The document date (its year selects the number series).</param>
    /// <param name="currency">The ISO 4217 currency code.</param>
    /// <param name="configure">Sets the remaining attributes of the order before its lines are written.</param>
    /// <param name="inputs">The validated lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order, tracked for insertion.</returns>
    public Task<SalesOrder> RegisterAsync(
        Guid contactId,
        DateOnly date,
        string currency,
        Action<SalesOrder> configure,
        IReadOnlyList<SalesOrderLineInput> inputs,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(currency);
        ArgumentNullException.ThrowIfNull(configure);
        ArgumentNullException.ThrowIfNull(inputs);
        return RegisterCoreAsync(contactId, date, currency, configure, inputs, cancellationToken);
    }

    private async Task<SalesOrder> RegisterCoreAsync(
        Guid contactId,
        DateOnly date,
        string currency,
        Action<SalesOrder> configure,
        IReadOnlyList<SalesOrderLineInput> inputs,
        CancellationToken cancellationToken)
    {
        var number = await sequence.NextAsync(DocumentTypes.SalesOrder, date.Year, cancellationToken).ConfigureAwait(false);
        var order = new SalesOrder(contactId, number.Number, date, currency);
        configure(order);
        _ = await lines.WriteAsync(order, inputs, replace: false, cancellationToken).ConfigureAwait(false);
        await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(DocumentTypes.SalesOrder, order.Id, "created", payload: null, cancellationToken).ConfigureAwait(false);
        return order;
    }
}
