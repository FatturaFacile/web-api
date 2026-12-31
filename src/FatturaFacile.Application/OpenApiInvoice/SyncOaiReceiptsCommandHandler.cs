// <copyright file="SyncOaiReceiptsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="SyncOaiReceiptsCommand"/>.</summary>
/// <param name="receipts">The receipts.</param>
/// <param name="gateway">The client.</param>
/// <param name="options">The options.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncOaiReceiptsCommandHandler(OaiReceipts receipts, OaiGatewayClient gateway, IOptions<OpenApiInvoiceOptions> options, IUnitOfWork unitOfWork)
    : IRequestHandler<SyncOaiReceiptsCommand, OaiMirrorResultDto>
{
    /// <inheritdoc/>
    public Task<OaiMirrorResultDto> Handle(SyncOaiReceiptsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiMirrorResultDto> HandleCoreAsync(SyncOaiReceiptsCommand request, CancellationToken cancellationToken)
    {
        var kind = OaiReceiptKinds.FromSegment(request.Segment) ?? throw OaiErrors.ReceiptNotFound();
        var target = await receipts.OpenAsync(cancellationToken).ConfigureAwait(false);
        var rows = await OaiRemotePages.ReadAsync(
            gateway,
            target,
            (skip, limit) => OaiGatewayRequest.ListReceipts(kind, skip, limit),
            options.Value.SyncMaxPages,
            cancellationToken).ConfigureAwait(false);
#pragma warning disable IDE0028 // The set needs its comparer.
        HashSet<string> seen = new(StringComparer.Ordinal);
#pragma warning restore IDE0028
        var created = 0;
        var updated = 0;
        foreach (var record in rows)
        {
            // A row without identifier cannot be matched, and one listed twice is applied once.
            if (OaiRemoteValues.Text(record, "id") is not { } remoteId || !seen.Add(remoteId))
            {
                continue;
            }

            var (_, isNew) = await receipts.UpsertAsync(kind, record, cancellationToken).ConfigureAwait(false);
            created += isNew ? 1 : 0;
            updated += isNew ? 0 : 1;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new OaiMirrorResultDto(created, updated, OaiMirrorResultDto.PagesRead(rows.Count, options.Value.SyncMaxPages));
    }
}
