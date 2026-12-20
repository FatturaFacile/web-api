// <copyright file="GetArubaSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="GetArubaSummaryQuery"/>.</summary>
/// <param name="transmissions">The transmissions.</param>
/// <param name="notifications">The notifications.</param>
/// <param name="downloads">The download requests.</param>
/// <param name="esiti">The answers of the buyer.</param>
/// <param name="communications">The financial communications.</param>
/// <param name="store">The configuration store.</param>
public sealed class GetArubaSummaryQueryHandler(
    IRepository<ArubaTransmission> transmissions,
    IRepository<ArubaNotification> notifications,
    IRepository<ArubaDownload> downloads,
    IRepository<ArubaEsitoCommittente> esiti,
    IRepository<ArubaFinancialCommunication> communications,
    ArubaConfigurationStore store)
    : IRequestHandler<GetArubaSummaryQuery, ArubaSummaryDto>
{
    /// <inheritdoc/>
    public Task<ArubaSummaryDto> Handle(GetArubaSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>> CountByStatus(IReadOnlyList<ArubaTransmission> rows) =>
        rows.GroupBy(t => t.Direction, StringComparer.Ordinal).ToDictionary(
            direction => direction.Key,
            direction => (IReadOnlyDictionary<string, int>)direction.GroupBy(t => t.Status, StringComparer.Ordinal).ToDictionary(status => status.Key, status => status.Count(), StringComparer.Ordinal),
            StringComparer.Ordinal);

    private async Task<ArubaSummaryDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await transmissions.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var issued = rows.Where(t => string.Equals(t.Direction, ArubaDirections.Out, StringComparison.Ordinal)).ToList();
        var received = rows.Where(t => string.Equals(t.Direction, ArubaDirections.In, StringComparison.Ordinal)).ToList();
        var configuration = await store.FindAsync(cancellationToken).ConfigureAwait(false);
        return new ArubaSummaryDto
        {
            OutTotal = issued.Count,
            InTotal = received.Count,
            InToImport = received.Count(t => t.ImportedAt is null && t.ImportError is null),
            InImported = received.Count(t => t.ImportedAt is not null),
            InImportFailed = received.Count(t => t.ImportedAt is null && t.ImportError is not null),
            OutPending = issued.Count(t => !ArubaInvoiceStatuses.IsFinal(t.Status)),
            ByStatus = CountByStatus(rows),
            Notifications = await notifications.CountAsync(predicate: null, cancellationToken).ConfigureAwait(false),
            DownloadsPending = await downloads.CountAsync(d => d.Status == ArubaDownloadStatuses.Requested, cancellationToken).ConfigureAwait(false),
            EsitiPending = await esiti.CountAsync(e => e.Status == ArubaEsitoStatuses.Submitted, cancellationToken).ConfigureAwait(false),
            FinancialCommunicationsPending = await communications.CountAsync(c => c.Status == ArubaFinancialCommunicationStatuses.Submitted, cancellationToken).ConfigureAwait(false),
            LastSyncInAt = configuration?.LastSyncInAt,
            LastSyncOutAt = configuration?.LastSyncOutAt,
        };
    }
}
