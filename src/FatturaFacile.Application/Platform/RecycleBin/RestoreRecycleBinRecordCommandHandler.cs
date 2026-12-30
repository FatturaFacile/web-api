// <copyright file="RestoreRecycleBinRecordCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Platform.RecycleBin;

/// <summary>Handles <see cref="RestoreRecycleBinRecordCommand"/>.</summary>
/// <param name="store">The deleted records.</param>
/// <param name="ledger">The audit ledger.</param>
public sealed class RestoreRecycleBinRecordCommandHandler(IRecycleBinStore store, IAuditLedger ledger) : IRequestHandler<RestoreRecycleBinRecordCommand, RecycleBinRecordDto>
{
    /// <inheritdoc/>
    public Task<RecycleBinRecordDto> Handle(RestoreRecycleBinRecordCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecycleBinRecordDto> HandleCoreAsync(RestoreRecycleBinRecordCommand request, CancellationToken cancellationToken)
    {
        var record = (RecycleBinCatalog.Has(request.Type) ? await store.FindAsync(request.Type, request.Id, cancellationToken).ConfigureAwait(false) : null)
            ?? throw EntityNotFoundException.For("Record", request.Id.ToString());
        await ledger.AppendAsync(RecycleBinAudit.Entry(RecycleBinAudit.Restored, request.Type, record), cancellationToken).ConfigureAwait(false);
        return await store.RestoreAsync(request.Type, request.Id, cancellationToken).ConfigureAwait(false)
            ? new RecycleBinRecordDto(record.Id, request.Type, record.Label, DeletedAt: null, RecycleBinCatalog.IsPurgeable(request.Type))
            : throw new ConflictException("recycle_bin_conflict", "Another record already uses one of the unique values of this record.");
    }
}
