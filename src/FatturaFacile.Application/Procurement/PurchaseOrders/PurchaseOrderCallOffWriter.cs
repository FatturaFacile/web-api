// <copyright file="PurchaseOrderCallOffWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Writes the draft "blanket_release" purchase order of a call-off on a framework agreement. The order takes its number
/// from the gapless "purchase_order" series; the supplier must be able to receive orders. The released quantities and the
/// consumed amount of the agreement are booked by the call-off handler, not here, and the lines are priced exactly as the
/// agreement prices them (no supplier default discount).
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="lines">The lines of the purchase orders.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="eligibility">The supplier eligibility check.</param>
/// <param name="journal">The numbering and the event log of the purchase orders.</param>
/// <param name="projects">The projects.</param>
/// <param name="tenants">The tenant of the request.</param>
public sealed class PurchaseOrderCallOffWriter(
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderLine> lines,
    IRepository<Supplier> suppliers,
    SupplierOrderEligibility eligibility,
    PurchaseOrderJournal journal,
    IProjectLookup projects,
    ITenantProvider tenants) : ICallOffOrderWriter
{
    /// <inheritdoc/>
    public Task<CallOffOrderDto> CreateAsync(CallOffOrderDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return CreateCoreAsync(draft, cancellationToken);
    }

    private static PurchaseOrderLine BuildLine(PurchaseOrder order, CallOffLineDraft draft, int index)
    {
        var line = new PurchaseOrderLine(order.Id, index + 1, draft.Description, draft.Quantity);
        line.AssignTenant(order.TenantId);
        line.LinkSources(draft.SupplierCatalogId, draft.SupplierContractLineId);
        line.SetExpectedDelivery(draft.ExpectedDeliveryDate);
        var tax = PurchasePricing.Tax(draft.NetAmount, draft.TaxRate);
        line.ApplyTerms(new PurchaseOrderLineTerms
        {
            Uom = draft.Uom,
            BaseUom = draft.Uom,
            UomConversionFactor = 1m,
            QuantityBaseOrdered = PurchasePricing.ToBase(draft.Quantity, 1m),
            UnitPrice = draft.UnitPrice,
            TaxRate = draft.TaxRate,
            LineNetAmount = draft.NetAmount,
            LineTaxAmount = tax,
            LineTotalAmount = draft.NetAmount + tax,
        });
        return line;
    }

    private async Task<CallOffOrderDto> CreateCoreAsync(CallOffOrderDraft draft, CancellationToken cancellationToken)
    {
        var supplier = await suppliers.GetByIdAsync(draft.SupplierId, cancellationToken).ConfigureAwait(false)
            ?? throw ProcurementErrors.RuleViolation("supplier_id", "The supplier does not exist in the active company.");
        await eligibility.RequireForNewOrderAsync(supplier, cancellationToken).ConfigureAwait(false);
        if (draft.ProjectId is { } projectId && !await projects.ExistsAsync(projectId, cancellationToken).ConfigureAwait(false))
        {
            throw ProcurementErrors.RuleViolation("project_id", "The project does not exist in the active company.");
        }

        var number = await journal.NextNumberAsync(draft.OrderDate, cancellationToken).ConfigureAwait(false);
        var order = new PurchaseOrder(supplier.Id, number, draft.OrderDate, draft.Currency);
        order.AssignTenant(tenants.TenantId);
        order.MirrorPoNumber();
        order.SetOrderType(PurchaseOrderTypes.BlanketRelease);
        order.SetDeliveryDueDate(draft.ExpectedDeliveryDate);
        order.SetDimensions(branchId: null, departmentId: null, draft.CostCenterId, draft.ProjectId);
        order.SetCommercialTerms(supplier.PaymentTermsCode, supplier.Incoterms, PurchaseOrder.EmptyShippingAddress);
        order.SetNotes(draft.Notes);
        order.LinkSources(draft.SupplierContractId, purchaseRequisitionId: null);
        var net = 0m;
        var tax = 0m;
        for (var index = 0; index < draft.Lines.Count; index++)
        {
            var line = BuildLine(order, draft.Lines[index], index);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            net += line.LineNetAmount;
            tax += line.LineTaxAmount;
        }

        order.SetTotals(net, tax, net + tax);
        await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        await journal.RecordAsync(
            order.Id,
            "created",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["po_number"] = order.OrderNumber, ["total"] = order.TotalGross, ["call_off"] = true },
            cancellationToken).ConfigureAwait(false);
        return new CallOffOrderDto(order.Id, order.OrderNumber, order.OrderType, order.Status, order.SupplierId, draft.SupplierContractId, order.Date, draft.ExpectedDeliveryDate, order.Currency, net);
    }
}
