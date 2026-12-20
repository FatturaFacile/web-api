// <copyright file="VerifyPreservationItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Checks one document of a sealed batch. The check is written in the access log and in the audit ledger; a failed check is a result, not an error.</summary>
/// <param name="access">The access rules.</param>
/// <param name="loader">The loader of the documents.</param>
/// <param name="reader">The reader of the files.</param>
/// <param name="logger">The access log.</param>
/// <param name="audit">The audit of the module.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VerifyPreservationItemCommandHandler(
    TrustAccess access,
    PreservationItemLoader loader,
    PreservationItemReader reader,
    PreservationAccessLogger logger,
    DigitalPreservationAudit audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<VerifyPreservationItemCommand, PreservationItemVerificationDto>
{
    /// <inheritdoc/>
    public Task<PreservationItemVerificationDto> Handle(VerifyPreservationItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationItemVerificationDto> HandleCoreAsync(VerifyPreservationItemCommand request, CancellationToken cancellationToken)
    {
        _ = access.RequireUser();
        var loaded = await loader.LoadAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var batch = loaded.Batch.RequireSealed().Batch;
        var file = await reader.ReadAsync(loaded.Item, cancellationToken).ConfigureAwait(false);
        var proof = await loader.ProveAsync(loaded, cancellationToken).ConfigureAwait(false);
        var merkleOk = PreservationMerkleTree.VerifyProof(loaded.Item.Sha256, proof.Steps, batch.MerkleRootSha256);
        var result = file.IsIntact && merkleOk ? PreservationVerificationResults.Passed : PreservationVerificationResults.Failed;
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["batch_id"] = batch.Id,
            ["item_id"] = loaded.Item.Id,
            ["result"] = result,
            ["file_ok"] = file.IsIntact,
            ["merkle_ok"] = merkleOk,
            ["failure"] = file.Failure,
        };
        await logger.RecordAsync(loaded.Item.PackageId, PreservationAccessLogger.VerifyAction, request.IpAddress, details, cancellationToken).ConfigureAwait(false);
        await audit.AppendBatchAsync(DigitalPreservationAudit.ItemVerified, batch, before: null, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PreservationItemVerificationDto(loaded.Item.Id, batch.Id, result, file.IsIntact, merkleOk, file.Failure, clock.UtcNow);
    }
}
