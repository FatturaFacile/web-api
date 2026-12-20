// <copyright file="SealPreservationBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Handles <see cref="SealPreservationBatchCommand"/>; only owners and administrators seal.</summary>
/// <param name="batches">The batches.</param>
/// <param name="items">The documents of the packages.</param>
/// <param name="access">Who may do what.</param>
/// <param name="loader">The loader of the batches.</param>
/// <param name="sealer">The sealer of the packages.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="presenter">The presenter of the batches.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SealPreservationBatchCommandHandler(
    IRepository<PreservationBatch> batches,
    IRepository<PreservationItem> items,
    TrustAccess access,
    PreservationBatchLoader loader,
    PreservationPackageSealer sealer,
    DigitalPreservationAudit audit,
    PreservationBatchPresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SealPreservationBatchCommand, PreservationBatchDto>
{
    /// <inheritdoc/>
    public Task<PreservationBatchDto> Handle(SealPreservationBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationBatchDto> HandleCoreAsync(SealPreservationBatchCommand request, CancellationToken cancellationToken)
    {
        var userId = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var loaded = await loader.LoadAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var batch = loaded.Batch;
        if (!string.Equals(batch.Status, PreservationBatchStatuses.Draft, StringComparison.Ordinal))
        {
            throw BatchErrors.NotDraft();
        }

        var packageId = loaded.Package.Id;
        var rows = (await items.ListAsync(i => i.PackageId == packageId, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Sequence).ThenBy(i => i.Id).ToList();
        if (rows.Count == 0)
        {
            throw TrustErrors.PackageEmpty();
        }

        await sealer.SealAsync(loaded.Package, rows, userId, cancellationToken).ConfigureAwait(false);
        var batchId = batch.Id;
        var previous = (await batches.ListAsync(b => b.Id != batchId && b.PdaSha256 != null, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(b => b.SealedAt)
            .ThenByDescending(b => b.Id)
            .FirstOrDefault();
        batch.PdvSha256 = loaded.Package.PackageHash;
        batch.MerkleRootSha256 = PreservationMerkleTree.Root([.. rows.Select(r => r.Sha256)]);
        batch.PreviousBatchSha256 = previous?.PdaSha256;
        batch.PdaSha256 = PreservationMerkleTree.ArchiveHash(batch.PdvSha256!, batch.MerkleRootSha256, batch.PreviousBatchSha256);
        batch.Status = PreservationBatchStatuses.Sealed;
        batch.SealedAt = loaded.Package.ClosedAt ?? clock.UtcNow;
        batch.SealedBy = userId;
        batches.Update(batch);
        await audit.AppendBatchAsync(
            DigitalPreservationAudit.BatchSealed,
            batch,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = PreservationBatchStatuses.Draft },
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["status"] = batch.Status,
                ["items"] = rows.Count,
                ["pdv_sha256"] = batch.PdvSha256,
                ["pda_sha256"] = batch.PdaSha256,
                ["merkle_root_sha256"] = batch.MerkleRootSha256,
                ["previous_batch_sha256"] = batch.PreviousBatchSha256,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(batch, loaded.Package);
    }
}
