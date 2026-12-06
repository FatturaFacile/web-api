// <copyright file="DropshipDdtIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Issues the custom transport document of a dropshipment (Laravel "DropshipmentService::issueDdt"): it is numbered from the
/// "dropship_ddt" series once; the changes are saved by the caller.
/// </summary>
/// <param name="tenantRecords">The tenants.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="orderLines">The lines of the purchase orders.</param>
/// <param name="dropships">The dropshipments.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="context">The tenant, the clock and the document number series.</param>
public sealed class DropshipDdtIssuer(
    IRepository<Tenant> tenantRecords,
    IRepository<Supplier> suppliers,
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<PurchaseOrderDropship> dropships,
    PurchaseOrderJournal journal,
    FulfilmentContext context)
{
    /// <summary>
    /// Numbers and stores the transport document.
    /// </summary>
    /// <param name="dropship">The tracked dropshipment without a document.</param>
    /// <param name="order">The supplier order.</param>
    /// <param name="transport">The validated transport details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the document is stored (not saved).</returns>
    public Task IssueAsync(PurchaseOrderDropship dropship, PurchaseOrder order, DropshipTransportInput transport, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dropship);
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(transport);
        return IssueCoreAsync(dropship, order, transport, cancellationToken);
    }

    private async Task IssueCoreAsync(PurchaseOrderDropship dropship, PurchaseOrder order, DropshipTransportInput transport, CancellationToken cancellationToken)
    {
        var today = await context.TodayAsync(cancellationToken).ConfigureAwait(false);
        var number = await context.NextNumberAsync(DocumentTypes.DropshipDdt, today.Year, cancellationToken).ConfigureAwait(false);
        var tenant = context.TenantId is { } tenantId ? await tenantRecords.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var supplier = await suppliers.GetByIdAsync(order.SupplierId, cancellationToken).ConfigureAwait(false);
        var lines = await orderLines.ListAsync(l => l.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false);
        var payload = DropshipDdtBuilder.Build(new DropshipDdtSource(number, today, tenant, order, supplier, dropship, lines), transport);
        dropship.IssueDdt(number, context.UtcNow, payload);
        dropships.Update(dropship);
        await journal.RecordAsync(order.Id, "dropship_ddt_issued", new Dictionary<string, object?>(StringComparer.Ordinal) { ["ddt_number"] = number }, cancellationToken).ConfigureAwait(false);
    }
}
