// <copyright file="SyncOaiEreportsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="SyncOaiEreportsCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="reports">The reports.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The options.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncOaiEreportsCommandHandler(OaiStore store, OaiGatewayClient gateway, OaiEreports reports, IDateTimeProvider clock, IOptions<OpenApiInvoiceOptions> options, IUnitOfWork unitOfWork)
    : IRequestHandler<SyncOaiEreportsCommand, OaiSyncResultDto>
{
    /// <inheritdoc/>
    public Task<OaiSyncResultDto> Handle(SyncOaiEreportsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiSyncResultDto> HandleCoreAsync(SyncOaiEreportsCommand request, CancellationToken cancellationToken)
    {
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var rows = await OaiRemotePages.ReadAsync(
            gateway,
            gateway.Open(setting),
            (skip, limit) => OaiGatewayRequest.ListEreports(request.FiscalId, request.State, request.Type, request.Kind, skip, limit),
            options.Value.SyncMaxPages,
            cancellationToken).ConfigureAwait(false);
#pragma warning disable IDE0028 // The dictionary needs its comparer.
        Dictionary<string, OaiEreport> seen = new(StringComparer.Ordinal);
#pragma warning restore IDE0028
        foreach (var record in rows)
        {
            var kind = OaiText.Read(record, "kind") ?? request.Kind ?? OaiEreportKinds.Report;
            var remoteId = OaiText.Read(record, "id");
            var key = kind + "/" + remoteId;
            if (string.IsNullOrEmpty(remoteId) || !seen.TryGetValue(key, out var row))
            {
                row = await reports.FindOrAddAsync(kind, remoteId, cancellationToken).ConfigureAwait(false);
                seen[key] = row;
            }

            OaiEreports.Apply(row, record, clock.UtcNow);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new OaiSyncResultDto(rows.Count, 0);
    }
}
