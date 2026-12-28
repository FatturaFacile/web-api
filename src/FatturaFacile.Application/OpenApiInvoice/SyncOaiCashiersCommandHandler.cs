// <copyright file="SyncOaiCashiersCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="SyncOaiCashiersCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="cashiers">The cashiers.</param>
/// <param name="rows">The cashiers of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncOaiCashiersCommandHandler(OaiStore store, OaiGatewayClient gateway, IRepository<OaiCashier> cashiers, OaiCashiers rows, IUnitOfWork unitOfWork)
    : IRequestHandler<SyncOaiCashiersCommand, OaiSyncResultDto>
{
    /// <inheritdoc/>
    public Task<OaiSyncResultDto> Handle(SyncOaiCashiersCommand request, CancellationToken cancellationToken) => HandleCoreAsync(cancellationToken);

    private async Task<OaiSyncResultDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var reply = await gateway.SendAsync(gateway.Open(setting), OaiGatewayRequest.ListCashiers(), cancellationToken).ConfigureAwait(false);
        var known = (await rows.AllAsync(cancellationToken).ConfigureAwait(false)).ToList();
#pragma warning disable IDE0028 // The set needs its comparer.
        HashSet<string> seen = new(StringComparer.Ordinal);
#pragma warning restore IDE0028
        var synced = 0;
        foreach (var record in reply.Records())
        {
            var remoteId = OaiText.Cut(OaiText.Read(record, "id"), 100);
            if (string.IsNullOrEmpty(remoteId))
            {
                continue;
            }

            var row = known.Find(c => string.Equals(c.RemoteId, remoteId, StringComparison.Ordinal));
            if (row is null)
            {
                row = new OaiCashier { RemoteId = remoteId };
                await cashiers.AddAsync(row, cancellationToken).ConfigureAwait(false);
                known.Add(row);
            }

            OaiCashiers.Apply(row, record);
            _ = seen.Add(remoteId);
            synced++;
        }

        var removed = 0;
        foreach (var gone in known.Where(c => !seen.Contains(c.RemoteId)))
        {
            cashiers.Remove(gone);
            removed++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new OaiSyncResultDto(synced, removed);
    }
}
