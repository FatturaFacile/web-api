// <copyright file="GetGebuevManifestQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Handles <see cref="GetGebuevManifestQuery"/>; the reading is written in the access log.</summary>
/// <param name="loader">The loader of the batches.</param>
/// <param name="items">The documents of the packages.</param>
/// <param name="checks">The periodic checks.</param>
/// <param name="logger">The access log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetGebuevManifestQueryHandler(
    PreservationBatchLoader loader,
    IRepository<PreservationItem> items,
    IRepository<PreservationPeriodicCheck> checks,
    PreservationAccessLogger logger,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetGebuevManifestQuery, GebuevManifestDto>
{
    /// <summary>The rules the manifest answers.</summary>
    public const string Regulation = "GeBueV (SR 221.431), Art. 957a and 958f CO";

    /// <inheritdoc/>
    public Task<GebuevManifestDto> Handle(GetGebuevManifestQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GebuevManifestDto> HandleCoreAsync(GetGebuevManifestQuery request, CancellationToken cancellationToken)
    {
        var loaded = (await loader.LoadAsync(request.Id, cancellationToken).ConfigureAwait(false)).RequireSealed();
        var batch = loaded.Batch;
        var package = loaded.Package;
        if (!string.Equals(batch.Jurisdiction, PreservationJurisdictions.Switzerland, StringComparison.Ordinal))
        {
            throw BatchErrors.NotSwiss();
        }

        var packageId = package.Id;
        var batchId = batch.Id;
        var rows = (await items.ListAsync(i => i.PackageId == packageId, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Sequence).ThenBy(i => i.Id).ToList();
        var runs = await checks.ListAsync(c => c.BatchId == batchId, cancellationToken).ConfigureAwait(false);
        await logger.RecordAsync(
            packageId,
            PreservationBatchActions.Manifest,
            request.IpAddress,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["batch_id"] = batchId, ["items"] = rows.Count },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new GebuevManifestDto(
            batch.BatchNumber,
            Regulation,
            batch.Status,
            batch.DocumentCategory,
            batch.PeriodFrom,
            batch.PeriodTo,
            package.ItemsCount,
            package.TotalBytes,
            batch.SealedAt,
            package.RetentionUntil,
            batch.PdvSha256,
            batch.PdaSha256,
            batch.MerkleRootSha256,
            batch.PreviousBatchSha256,
            package.TimestampProvider,
            package.TimestampedAt,
            package.TimestampQualified,
            batch.ExternalConservatorId,
            runs.Count,
            runs.Count(c => c.Passed),
            runs.Count == 0 ? null : runs.Max(c => c.PerformedAt),
            [.. rows.Select(r => new GebuevDocumentDto(r.Sequence, r.FileName, r.MimeType, r.SizeBytes, r.Sha256, r.DocumentDate, r.DocumentNumber, r.CounterpartName))]);
    }
}
