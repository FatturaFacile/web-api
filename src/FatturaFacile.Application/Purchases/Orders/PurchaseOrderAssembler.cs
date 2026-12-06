// <copyright file="PurchaseOrderAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// Builds the <see cref="PurchaseOrderDto"/> of an order with its supplier summary and its lines.
/// </summary>
/// <param name="lines">The line store.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PurchaseOrderAssembler(PurchaseOrderLineStore lines, IRepository<Contact> contacts, IMapper mapper)
{
    /// <summary>
    /// Loads the supplier and the lines of an order and assembles its DTO.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order with its supplier and lines.</returns>
    public Task<PurchaseOrderDto> AssembleAsync(PurchaseOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return AssembleCoreAsync(order, cancellationToken);
    }

    /// <summary>
    /// Assembles the DTO of an order from already loaded parts.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="rows">The lines, in order.</param>
    /// <param name="supplier">The supplier, when visible.</param>
    /// <returns>The order with its supplier and lines.</returns>
    public PurchaseOrderDto Assemble(PurchaseOrder order, IEnumerable<PurchaseOrderItem> rows, Contact? supplier)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(rows);
        var items = rows.Select(mapper.Map<PurchaseOrderItemDto>).ToList();
        return mapper.Map<PurchaseOrderDto>(order) with { Supplier = PurchaseSupplierDto.From(supplier), Items = items };
    }

    private async Task<PurchaseOrderDto> AssembleCoreAsync(PurchaseOrder order, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var supplier = await contacts.GetByIdAsync(order.SupplierId, cancellationToken).ConfigureAwait(false);
        return Assemble(order, rows, supplier);
    }
}
