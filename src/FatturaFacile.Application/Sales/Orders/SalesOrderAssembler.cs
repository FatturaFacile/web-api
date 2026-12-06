// <copyright file="SalesOrderAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Builds the <see cref="SalesOrderDto"/> of an order with its contact summary and its lines (Laravel
/// "SalesOrderResource" with the "contact" and "items" relations loaded) and its active credit holds.
/// </summary>
/// <param name="lines">The line store.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="holds">The holds of the orders.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SalesOrderAssembler(SalesOrderLineStore lines, IRepository<Contact> contacts, IRepository<SalesOrderHold> holds, IMapper mapper)
{
    /// <summary>
    /// Creates the summary of a customer.
    /// </summary>
    /// <param name="contact">The contact, or <see langword="null"/> when it is not visible.</param>
    /// <returns>The summary, or <see langword="null"/>.</returns>
    public static SalesOrderContactDto? Summarize(Contact? contact) => contact is null ? null : new SalesOrderContactDto(contact.Id, contact.DisplayName);

    /// <summary>
    /// Loads the contact and the lines of an order and assembles its DTO.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order with its contact and lines.</returns>
    public Task<SalesOrderDto> AssembleAsync(SalesOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return AssembleCoreAsync(order, cancellationToken);
    }

    /// <summary>
    /// Assembles the DTO of an order from already loaded parts.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="rows">The lines, in order.</param>
    /// <param name="contact">The contact, when visible.</param>
    /// <returns>The order with its contact and lines.</returns>
    public SalesOrderDto Assemble(SalesOrder order, IEnumerable<SalesOrderItem> rows, Contact? contact) =>
        Assemble(order, rows, contact, []);

    /// <summary>
    /// Builds the DTO of an order with its lines, its customer and its active holds.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="rows">The lines.</param>
    /// <param name="contact">The customer, when known.</param>
    /// <param name="activeHolds">The holds still in force.</param>
    /// <returns>The DTO.</returns>
    public SalesOrderDto Assemble(SalesOrder order, IEnumerable<SalesOrderItem> rows, Contact? contact, IReadOnlyList<SalesOrderHold> activeHolds)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(activeHolds);
        var items = rows.Select(mapper.Map<SalesOrderItemDto>).ToList();
        return mapper.Map<SalesOrderDto>(order) with
        {
            Contact = Summarize(contact),
            Items = items,
            CreditHoldId = activeHolds.Count == 0 ? null : activeHolds[0].Id,
            Holds = [.. activeHolds.Select(h => new SalesOrderHoldDto(h.Id.ToString(), h.Status, h.HoldReason, h.CreatedAt))],
        };
    }

    private async Task<SalesOrderDto> AssembleCoreAsync(SalesOrder order, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var contact = await contacts.GetByIdAsync(order.ContactId, cancellationToken).ConfigureAwait(false);
        var active = await holds.ListAsync(h => h.SalesOrderId == order.Id && h.Status == CreditStatuses.HoldActive, cancellationToken).ConfigureAwait(false);
        return Assemble(order, rows, contact, [.. active.OrderBy(h => h.PlacedAt)]);
    }
}
