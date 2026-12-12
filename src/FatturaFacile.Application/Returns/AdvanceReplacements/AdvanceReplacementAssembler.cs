// <copyright file="AdvanceReplacementAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Warranties;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Builds the views of the advance replacements: the names of their customer and products and whether they are late.
/// </summary>
/// <param name="contacts">The customers.</param>
/// <param name="products">The products.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class AdvanceReplacementAssembler(IRepository<Contact> contacts, IRepository<CatalogProduct> products, ITenantCalendar calendar)
{
    /// <summary>
    /// Builds the views of some advance replacements.
    /// </summary>
    /// <param name="replacements">The advance replacements.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the order of the replacements.</returns>
    public Task<IReadOnlyList<AdvanceReplacementDto>> BuildAsync(IReadOnlyCollection<AdvanceReplacement> replacements, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(replacements);
        return BuildCoreAsync(replacements, cancellationToken);
    }

    private static AdvanceReplacementDto Build(AdvanceReplacement r, string? customerName, string? faultyName, string? replacementName, bool isOverdue) =>
        new(
            r.Id,
            r.ReplacementNumber,
            r.CustomerReturnId,
            r.RmaId,
            r.ContactId,
            customerName,
            r.OriginalInvoiceId,
            r.FaultyProductId,
            faultyName,
            r.FaultySerialNumber,
            r.ReplacementProductId,
            replacementName,
            r.ReplacementSerialNumber,
            r.ReplacementUnitType,
            r.RefurbishedItemId,
            r.Quantity,
            r.WarehouseId,
            r.OutboundStockMovementId,
            r.Status,
            isOverdue,
            r.ShippedOn,
            r.SlaDays,
            r.ReturnDueOn,
            r.DefectiveReceivedAt,
            r.PenaltyAmount,
            r.Currency,
            r.PenaltyInvoiceId,
            r.PenaltyInvoiceNumber,
            r.BilledAt,
            r.Notes,
            r.CreatedAt,
            r.UpdatedAt);

    private async Task<IReadOnlyList<AdvanceReplacementDto>> BuildCoreAsync(IReadOnlyCollection<AdvanceReplacement> replacements, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var contactIds = replacements.Select(r => r.ContactId).Distinct().ToList();
        var productIds = replacements.SelectMany(r => new[] { r.FaultyProductId, r.ReplacementProductId }).Distinct().ToList();
        var contactRows = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var productRows = (await products.ListAsync(p => productIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        return
        [
            .. replacements.Select(r =>
            {
                _ = contactRows.TryGetValue(r.ContactId, out var contact);
                _ = productRows.TryGetValue(r.FaultyProductId, out var faulty);
                _ = productRows.TryGetValue(r.ReplacementProductId, out var replacement);
                return Build(r, WarrantyAssembler.CustomerName(contact), faulty?.Name, replacement?.Name, r.IsOverdue(today));
            }),
        ];
    }
}
