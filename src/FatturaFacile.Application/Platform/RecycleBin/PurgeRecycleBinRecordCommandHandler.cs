// <copyright file="PurgeRecycleBinRecordCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.RecycleBin;

/// <summary>Handles <see cref="PurgeRecycleBinRecordCommand"/>.</summary>
/// <param name="store">The deleted records.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PurgeRecycleBinRecordCommandHandler(IRecycleBinStore store, IAuditLedger ledger, IUnitOfWork unitOfWork) : IRequestHandler<PurgeRecycleBinRecordCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(PurgeRecycleBinRecordCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static FieldRuleViolationException InUse() =>
        new("recycle_bin_in_use", "record", "The record is still referenced elsewhere and cannot be destroyed.");

    private async Task<bool> HandleCoreAsync(PurgeRecycleBinRecordCommand request, CancellationToken cancellationToken)
    {
        var record = (RecycleBinCatalog.Has(request.Type) ? await store.FindAsync(request.Type, request.Id, cancellationToken).ConfigureAwait(false) : null)
            ?? throw EntityNotFoundException.For("Record", request.Id.ToString());
        if (!RecycleBinCatalog.IsPurgeable(request.Type))
        {
            throw new FieldRuleViolationException("recycle_bin_not_purgeable", "record", "Records of this type are kept for legal retention.");
        }

        if (await store.IsReferencedAsync(request.Type, request.Id, cancellationToken).ConfigureAwait(false))
        {
            throw InUse();
        }

        // The entry is saved before the destruction, so that no record disappears without a trace.
        await ledger.AppendAsync(RecycleBinAudit.Entry(RecycleBinAudit.Purged, request.Type, record), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PurgeAsync(request.Type, request.Id, cancellationToken).ConfigureAwait(false) ? true : throw InUse();
    }
}
