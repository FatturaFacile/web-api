// <copyright file="RmaAuthorizationAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Returns.Warranties;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// Builds the views of RMA authorisations of the engine (Laravel "RmaResource"): the customer name, the lines and, for the detail
/// views, the status history and the linked documents.
/// </summary>
/// <param name="lines">The lines.</param>
/// <param name="contacts">The customers.</param>
/// <param name="history">The status history.</param>
/// <param name="documents">The linked documents.</param>
public sealed class RmaAuthorizationAssembler(
    IRepository<RmaAuthorizationLine> lines,
    IRepository<Contact> contacts,
    IRepository<RmaStatusHistoryEntry> history,
    IRepository<RmaLinkedDocument> documents)
{
    /// <summary>
    /// Builds the views of returns, in the order given.
    /// </summary>
    /// <param name="rmas">The returns.</param>
    /// <param name="detailed">Whether to load the history and the linked documents.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<RmaAuthorizationDto>> BuildAsync(IReadOnlyCollection<RmaAuthorization> rmas, bool detailed, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rmas);
        return BuildCoreAsync(rmas, detailed, cancellationToken);
    }

    private static RmaAuthorizationDto Build(
        RmaAuthorization r,
        string? customerName,
        IReadOnlyList<RmaAuthorizationLineDto> rows,
        IReadOnlyList<RmaHistoryEntryDto>? entries,
        IReadOnlyList<RmaDocumentDto>? linked) =>
        new(
            r.Id,
            r.RmaNumber,
            r.LegalEntityId,
            r.CustomerId,
            customerName,
            r.OriginalSalesOrderId,
            r.OriginalSalesInvoiceId,
            r.ReturnChannel,
            r.Status,
            RmaEngineStatuses.From(r.Status),
            r.FiscalCountry,
            r.Currency,
            r.WarehouseId,
            r.CarrierCode,
            r.TrackingNumber,
            r.ReturnLabelUrl,
            r.RmaBarcode,
            r.RequestedAt,
            r.ApprovedAt,
            r.InTransitAt,
            r.ReceivedAt,
            r.InspectedAt,
            r.SettledAt,
            r.RejectedAt,
            r.Notes,
            r.RejectionReason,
            r.WindowOverridden,
            r.TotalRefundAmount,
            r.SettlementSummary is null ? null : JsonSerializer.Deserialize<JsonElement>(r.SettlementSummary),
            rows,
            entries,
            linked);

    private async Task<IReadOnlyList<RmaAuthorizationDto>> BuildCoreAsync(IReadOnlyCollection<RmaAuthorization> rmas, bool detailed, CancellationToken cancellationToken)
    {
        var ids = rmas.Select(r => r.Id).ToList();
        var customerIds = rmas.Select(r => r.CustomerId).Distinct().ToList();
        var lineRows = (await lines.ListAsync(l => ids.Contains(l.RmaId), cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.CreatedAt).ThenBy(l => l.Id)
            .GroupBy(l => l.RmaId)
            .ToDictionary(g => g.Key, g => g.Select(RmaAuthorizationLineDto.From).ToList());
        var customerRows = (await contacts.ListAsync(c => customerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var entryRows = detailed
            ? (await history.ListAsync(h => ids.Contains(h.RmaId), cancellationToken).ConfigureAwait(false))
                .OrderBy(h => h.CreatedAt).ThenBy(h => h.Id)
                .GroupBy(h => h.RmaId)
                .ToDictionary(g => g.Key, g => g.Select(RmaHistoryEntryDto.From).ToList())
            : null;
        var documentRows = detailed
            ? (await documents.ListAsync(d => ids.Contains(d.RmaId), cancellationToken).ConfigureAwait(false))
                .OrderBy(d => d.CreatedAt).ThenBy(d => d.Id)
                .GroupBy(d => d.RmaId)
                .ToDictionary(g => g.Key, g => g.Select(RmaDocumentDto.From).ToList())
            : null;
        return
        [
            .. rmas.Select(r =>
            {
                _ = customerRows.TryGetValue(r.CustomerId, out var customer);
                return Build(
                    r,
                    WarrantyAssembler.CustomerName(customer),
                    lineRows.GetValueOrDefault(r.Id) ?? [],
                    entryRows is null ? null : entryRows.GetValueOrDefault(r.Id) ?? [],
                    documentRows is null ? null : documentRows.GetValueOrDefault(r.Id) ?? []);
            }),
        ];
    }
}
