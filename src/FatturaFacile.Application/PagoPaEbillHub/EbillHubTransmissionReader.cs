// <copyright file="EbillHubTransmissionReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Payload;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Builds the transmissions the API returns: the status of the hub, the names and, when asked, the trail.</summary>
/// <param name="billers">The biller profiles.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="contacts">The customers.</param>
/// <param name="events">The trail of the transmissions.</param>
public sealed class EbillHubTransmissionReader(
    IRepository<EbillBillerProfile> billers,
    IRepository<Invoice> invoices,
    IRepository<Contact> contacts,
    IRepository<EbillTransmissionEvent> events)
{
    private const string NoRecipient = "none";

    /// <summary>Presents transmissions.</summary>
    /// <param name="rows">The transmissions.</param>
    /// <param name="withEvents">Whether the trail is added.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The map from the identifier of a transmission to what is returned.</returns>
    public Task<IReadOnlyDictionary<Guid, EbillHubTransmissionDto>> PresentAsync(IReadOnlyCollection<EbillTransmission> rows, bool withEvents, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentManyAsync(rows, withEvents, cancellationToken);
    }

    /// <summary>Presents one transmission.</summary>
    /// <param name="row">The transmission.</param>
    /// <param name="withEvents">Whether the trail is added.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What is returned.</returns>
    public Task<EbillHubTransmissionDto> PresentAsync(EbillTransmission row, bool withEvents, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(row);
        return PresentOneAsync(row, withEvents, cancellationToken);
    }

    private static EbillHubTransmissionDto Build(
        EbillTransmission row,
        Dictionary<Guid, string> billerNames,
        Dictionary<Guid, string> numbers,
        Dictionary<Guid, string> names,
        ILookup<Guid, EbillTransmissionEvent>? trail) => new()
        {
            Id = row.Id,
            BillerProfileId = row.BillerProfileId,
            BillerName = row.BillerProfileId is { } billerId && billerNames.TryGetValue(billerId, out var billerName) ? billerName : null,
            InvoiceId = row.InvoiceId,
            InvoiceNumber = numbers.GetValueOrDefault(row.InvoiceId),
            CustomerId = row.ContactId,
            CustomerName = row.ContactId is { } contactId && names.TryGetValue(contactId, out var name) ? name : null,
            TransactionId = row.SixTransactionId,
            EbillAccountId = string.Equals(row.RecipientId, NoRecipient, StringComparison.Ordinal) ? null : row.RecipientId,
            Status = HubTransmissionStatuses.Of(row),
            RejectionReasonCode = row.RejectionCode,
            RejectionReasonText = row.RejectionReason,
            FallbackMethod = row.FallbackMethod,
            FallbackExecutedAt = row.FallbackExecutedAt,
            DeliveredAt = row.DeliveredAt,
            ApprovedAt = row.ApprovedAt,
            PaidAt = row.PaidAt,
            CreatedAt = row.CreatedAt,
            Events = trail is null ? null : [.. trail[row.Id].Select(e => new EbillHubEventDto(e.EventType, e.OccurredAt, e.Details))],
        };

    private async Task<IReadOnlyDictionary<Guid, EbillHubTransmissionDto>> PresentManyAsync(IReadOnlyCollection<EbillTransmission> rows, bool withEvents, CancellationToken cancellationToken)
    {
        var billerIds = rows.Select(r => r.BillerProfileId).OfType<Guid>().Distinct().ToList();
        var invoiceIds = rows.Select(r => r.InvoiceId).Distinct().ToList();
        var contactIds = rows.Select(r => r.ContactId).OfType<Guid>().Distinct().ToList();
        var rowIds = rows.Select(r => r.Id).ToList();
        var billerNames = billerIds.Count == 0
            ? []
            : (await billers.ListAsync(b => billerIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id, b => b.BillerName);
        var numbers = invoiceIds.Count == 0
            ? []
            : (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id, i => i.InvoiceNumber);
        var names = contactIds.Count == 0
            ? []
            : (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, EbillInvoiceData.DisplayName);
        var trail = withEvents && rowIds.Count > 0
            ? (await events.ListAsync(e => rowIds.Contains(e.TransmissionId), cancellationToken).ConfigureAwait(false))
                .OrderBy(e => e.OccurredAt).ThenBy(e => e.Id)
                .ToLookup(e => e.TransmissionId)
            : null;
        return rows.ToDictionary(r => r.Id, r => Build(r, billerNames, numbers, names, trail));
    }

    private async Task<EbillHubTransmissionDto> PresentOneAsync(EbillTransmission row, bool withEvents, CancellationToken cancellationToken)
    {
        var presented = await PresentManyAsync([row], withEvents, cancellationToken).ConfigureAwait(false);
        return presented[row.Id];
    }
}
