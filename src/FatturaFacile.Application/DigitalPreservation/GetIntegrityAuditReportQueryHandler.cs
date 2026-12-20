// <copyright file="GetIntegrityAuditReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Handles <see cref="GetIntegrityAuditReportQuery"/>: the sealed hashes, the chain and the recorded checks are compared, without reading the files; the reading is written in the access log.</summary>
/// <param name="loader">The loader of the batches.</param>
/// <param name="batches">The batches.</param>
/// <param name="items">The documents of the packages.</param>
/// <param name="checks">The periodic checks.</param>
/// <param name="accessLogs">The access log lines.</param>
/// <param name="logger">The access log.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetIntegrityAuditReportQueryHandler(
    PreservationBatchLoader loader,
    IRepository<PreservationBatch> batches,
    IRepository<PreservationItem> items,
    IRepository<PreservationPeriodicCheck> checks,
    IRepository<PreservationAccessLog> accessLogs,
    PreservationAccessLogger logger,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetIntegrityAuditReportQuery, IntegrityAuditReportDto>
{
    /// <inheritdoc/>
    public Task<IntegrityAuditReportDto> Handle(GetIntegrityAuditReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntegrityAuditReportDto> HandleCoreAsync(GetIntegrityAuditReportQuery request, CancellationToken cancellationToken)
    {
        var loaded = (await loader.LoadAsync(request.Id, cancellationToken).ConfigureAwait(false)).RequireSealed();
        var batch = loaded.Batch;
        var packageId = loaded.Package.Id;
        var batchId = batch.Id;
        var sealedAt = batch.SealedAt;
        var rows = (await items.ListAsync(i => i.PackageId == packageId, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Sequence).ThenBy(i => i.Id).ToList();
        var runs = (await checks.ListAsync(c => c.BatchId == batchId, cancellationToken).ConfigureAwait(false)).OrderByDescending(c => c.PerformedAt).ThenByDescending(c => c.Id).ToList();
        var previous = (await batches.ListAsync(b => b.Id != batchId && b.PdaSha256 != null && b.SealedAt < sealedAt, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(b => b.SealedAt)
            .ThenByDescending(b => b.Id)
            .FirstOrDefault();
        var accesses = await accessLogs.CountAsync(l => l.PackageId == packageId, cancellationToken).ConfigureAwait(false);
        var chainValid = string.Equals(previous?.PdaSha256, batch.PreviousBatchSha256, StringComparison.Ordinal)
            && string.Equals(PreservationMerkleTree.ArchiveHash(batch.PdvSha256 ?? string.Empty, batch.MerkleRootSha256 ?? string.Empty, batch.PreviousBatchSha256), batch.PdaSha256, StringComparison.Ordinal)
            && string.Equals(batch.PdvSha256, loaded.Package.PackageHash, StringComparison.Ordinal);
        await logger.RecordAsync(
            packageId,
            PreservationBatchActions.AuditReport,
            request.IpAddress,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["batch_id"] = batchId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new IntegrityAuditReportDto(
            batch.BatchNumber,
            batch.Status,
            batch.Jurisdiction,
            clock.UtcNow,
            rows.Count,
            batch.MerkleRootSha256,
            PreservationMerkleTree.Matches([.. rows.Select(r => r.Sha256)], batch.MerkleRootSha256),
            chainValid,
            loaded.Package.TimestampToken is not null,
            runs.Count,
            runs.Count(c => c.Passed),
            runs.Count(c => !c.Passed),
            runs.Count == 0 ? null : runs[0].PerformedAt,
            runs.Count == 0 ? null : runs[0].Passed,
            accesses);
    }
}
