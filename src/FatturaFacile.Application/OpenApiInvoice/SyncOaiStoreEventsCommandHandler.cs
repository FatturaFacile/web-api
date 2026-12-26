// <copyright file="SyncOaiStoreEventsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="SyncOaiStoreEventsCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="events">The journal.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The options.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncOaiStoreEventsCommandHandler(OaiStore store, OaiGatewayClient gateway, OaiStoreEvents events, IDateTimeProvider clock, IOptions<OpenApiInvoiceOptions> options, IUnitOfWork unitOfWork)
    : IRequestHandler<SyncOaiStoreEventsCommand, OaiSyncResultDto>
{
    /// <inheritdoc/>
    public Task<OaiSyncResultDto> Handle(SyncOaiStoreEventsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiSyncResultDto> HandleCoreAsync(SyncOaiStoreEventsCommand request, CancellationToken cancellationToken)
    {
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var rows = await OaiRemotePages.ReadAsync(
            gateway,
            gateway.Open(setting),
            (skip, limit) => OaiGatewayRequest.ListStoreEvents(request.StoreId, request.FiscalId, skip, limit),
            options.Value.SyncMaxPages,
            cancellationToken).ConfigureAwait(false);
#pragma warning disable IDE0028 // The dictionary needs its comparer.
        Dictionary<string, OaiStoreEvent> seen = new(StringComparer.Ordinal);
#pragma warning restore IDE0028
        foreach (var record in rows)
        {
            var remoteId = OaiText.Cut(OaiText.Read(record, "id"), 100);
            if (string.IsNullOrEmpty(remoteId) || !seen.TryGetValue(remoteId, out var row))
            {
                row = await events.FindOrAddAsync(remoteId, cancellationToken).ConfigureAwait(false);
                if (!string.IsNullOrEmpty(remoteId))
                {
                    seen[remoteId] = row;
                }
            }

            OaiStoreEvents.Apply(row, record, clock.UtcNow);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new OaiSyncResultDto(rows.Count, 0);
    }
}
