// <copyright file="RebateVolumeReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Rebates.Accruals;

/// <summary>
/// Reads the volume an agreement is earned on (Laravel "RebateAccrualService::volume"): the net value invoiced to the customer (issued
/// invoices minus credit notes, without proformas and without the credit notes the rebate settlements issued) or invoiced by the supplier
/// (invoices minus credit notes, limited to the orders of the supplier contract when the agreement names one), from the start of the
/// agreement up to the date.
/// </summary>
/// <param name="invoices">The sales invoices.</param>
/// <param name="passiveInvoices">The supplier invoices.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="settlements">The rebate settlements.</param>
public sealed class RebateVolumeReader(
    IRepository<Invoice> invoices,
    IRepository<PassiveInvoice> passiveInvoices,
    IRepository<PurchaseOrder> orders,
    IRepository<RebateSettlement> settlements)
{
    private static readonly string[] Issued = [InvoiceStatuses.Posted, InvoiceStatuses.Unpaid, InvoiceStatuses.PartiallyPaid, InvoiceStatuses.Paid];

    /// <summary>Gets the net volume invoiced in the period of the agreement up to a date.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="asOf">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The volume, rounded to cents.</returns>
    public Task<decimal> VolumeAsync(RebateAgreement agreement, DateOnly asOf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        return agreement.IsPurchase ? PurchaseVolumeAsync(agreement, asOf, cancellationToken) : SalesVolumeAsync(agreement, asOf, cancellationToken);
    }

    /// <summary>Gets the supplier invoices and credit notes that qualify for the agreement up to a date.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="asOf">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoices by date.</returns>
    public Task<IReadOnlyList<PassiveInvoice>> QualifyingInvoicesAsync(RebateAgreement agreement, DateOnly asOf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        return QualifyingCoreAsync(agreement, asOf, cancellationToken);
    }

    private async Task<IReadOnlyList<PassiveInvoice>> QualifyingCoreAsync(RebateAgreement agreement, DateOnly asOf, CancellationToken cancellationToken)
    {
        var start = agreement.StartsOn;
        var supplier = agreement.ContactId;
        IReadOnlyList<PassiveInvoice> found;
        if (agreement.SupplierContractId is { } contract)
        {
            var orderIds = (await orders.ListAsync(o => o.SupplierContractId == contract, cancellationToken).ConfigureAwait(false)).Select(o => (Guid?)o.Id).ToList();
            found = await passiveInvoices.ListAsync(p => p.SupplierId == supplier && p.Date >= start && p.Date <= asOf && orderIds.Contains(p.PurchaseOrderId), cancellationToken).ConfigureAwait(false);
        }
        else
        {
            found = await passiveInvoices.ListAsync(p => p.SupplierId == supplier && p.Date >= start && p.Date <= asOf, cancellationToken).ConfigureAwait(false);
        }

        return [.. found.OrderBy(p => p.Date).ThenBy(p => p.Id)];
    }

    private async Task<decimal> SalesVolumeAsync(RebateAgreement agreement, DateOnly asOf, CancellationToken cancellationToken)
    {
        var start = agreement.StartsOn;
        var contact = agreement.ContactId;
        var issued = await invoices.ListAsync(i => i.ContactId == contact && i.Date >= start && i.Date <= asOf && Issued.Contains(i.Status), cancellationToken).ConfigureAwait(false);
        var own = (await settlements.ListAsync(s => s.CreditNoteId != null, cancellationToken).ConfigureAwait(false)).Select(s => s.CreditNoteId!.Value).ToHashSet();
        var invoiced = issued.Where(i => !i.IsCreditNote && !i.IsProforma).Sum(i => i.TotalNet);
        var credited = issued.Where(i => i.IsCreditNote && !own.Contains(i.Id)).Sum(i => i.TotalNet);
        return RebateTierCalculator.Round(invoiced - credited);
    }

    private async Task<decimal> PurchaseVolumeAsync(RebateAgreement agreement, DateOnly asOf, CancellationToken cancellationToken)
    {
        var found = await QualifyingCoreAsync(agreement, asOf, cancellationToken).ConfigureAwait(false);
        var invoiced = found.Where(p => !p.IsCreditNote).Sum(p => p.TotalNet);
        var credited = found.Where(p => p.IsCreditNote).Sum(p => p.TotalNet);
        return RebateTierCalculator.Round(invoiced - credited);
    }
}
