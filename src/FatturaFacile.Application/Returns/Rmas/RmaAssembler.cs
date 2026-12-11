// <copyright file="RmaAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Warranties;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Builds the views of the return authorisations: their lines, the name of the customer and the number of the invoice.
/// </summary>
/// <param name="lines">The lines.</param>
/// <param name="contacts">The customers.</param>
/// <param name="invoices">The invoices.</param>
public sealed class RmaAssembler(IRepository<RmaLine> lines, IRepository<Contact> contacts, IRepository<Invoice> invoices)
{
    /// <summary>
    /// Builds the views of some return authorisations.
    /// </summary>
    /// <param name="rmas">The return authorisations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the order of the returns.</returns>
    public Task<IReadOnlyList<RmaDto>> BuildAsync(IReadOnlyCollection<Rma> rmas, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rmas);
        return BuildCoreAsync(rmas, cancellationToken);
    }

    private static RmaDto Build(Rma r, string? customerName, string? invoiceNumber, IReadOnlyList<RmaLineDto> rows) =>
        new(
            r.Id,
            r.RmaNumber,
            r.Status,
            r.ContactId,
            customerName,
            r.InvoiceId,
            invoiceNumber,
            r.SalesOrderId,
            r.WarehouseId,
            r.ReasonCode,
            r.RequestedOn,
            r.WindowOverridden,
            r.ApprovedAt,
            r.RejectedAt,
            r.RejectionReason,
            r.ReceivedAt,
            r.InspectedAt,
            r.ResolvedAt,
            r.ClosedAt,
            r.ResolutionType,
            r.RefundAmount,
            r.CreditNoteReference,
            r.ResolutionNotes,
            r.Notes,
            RmaStatuses.From(r.Status),
            rows,
            r.CreatedAt,
            r.UpdatedAt);

    private async Task<IReadOnlyList<RmaDto>> BuildCoreAsync(IReadOnlyCollection<Rma> rmas, CancellationToken cancellationToken)
    {
        var ids = rmas.Select(r => r.Id).ToList();
        var contactIds = rmas.Select(r => r.ContactId).Distinct().ToList();
        var invoiceIds = rmas.Where(r => r.InvoiceId is not null).Select(r => r.InvoiceId!.Value).Distinct().ToList();
        var lineRows = (await lines.ListAsync(l => ids.Contains(l.RmaId), cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.CreatedAt).ThenBy(l => l.Id)
            .GroupBy(l => l.RmaId)
            .ToDictionary(g => g.Key, g => g.Select(RmaLineDto.From).ToList());
        var contactRows = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var invoiceRows = (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        return
        [
            .. rmas.Select(r =>
            {
                _ = contactRows.TryGetValue(r.ContactId, out var contact);
                Invoice? invoice = null;
                _ = r.InvoiceId is { } invoiceId && invoiceRows.TryGetValue(invoiceId, out invoice);
                return Build(r, WarrantyAssembler.CustomerName(contact), invoice?.InvoiceNumber, lineRows.GetValueOrDefault(r.Id) ?? []);
            }),
        ];
    }
}
