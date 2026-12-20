// <copyright file="VerifyPreservationBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Handles <see cref="VerifyPreservationBatchCommand"/>; a failed check is an answer, not an error.</summary>
/// <param name="access">Who may do what.</param>
/// <param name="loader">The loader of the batches.</param>
/// <param name="inspector">The inspector of the batches.</param>
/// <param name="logger">The access log.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VerifyPreservationBatchCommandHandler(
    TrustAccess access,
    PreservationBatchLoader loader,
    PreservationBatchInspector inspector,
    PreservationAccessLogger logger,
    DigitalPreservationAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<VerifyPreservationBatchCommand, PreservationBatchVerificationDto>
{
    /// <inheritdoc/>
    public Task<PreservationBatchVerificationDto> Handle(VerifyPreservationBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationBatchVerificationDto> HandleCoreAsync(VerifyPreservationBatchCommand request, CancellationToken cancellationToken)
    {
        _ = access.RequireUser();
        var loaded = (await loader.LoadAsync(request.Id, cancellationToken).ConfigureAwait(false)).RequireSealed();
        var inspection = await inspector.InspectAsync(loaded, cancellationToken).ConfigureAwait(false);
        var verification = await inspector.RecordAsync(loaded, inspection, PreservationVerificationTriggers.Manual, cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["batch_id"] = loaded.Batch.Id,
            ["result"] = inspection.IsIntact ? PreservationVerificationResults.Passed : PreservationVerificationResults.Failed,
            ["merkle_ok"] = inspection.MerkleOk,
            ["failed_items"] = verification.FailedItems,
        };
        await logger.RecordAsync(loaded.Package.Id, PreservationAccessLogger.VerifyAction, request.IpAddress, details, cancellationToken).ConfigureAwait(false);
        await audit.AppendBatchAsync(DigitalPreservationAudit.BatchVerified, loaded.Batch, before: null, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PreservationBatchVerificationDto(
            loaded.Batch.Id,
            inspection.IsIntact ? PreservationVerificationResults.Passed : PreservationVerificationResults.Failed,
            inspection.Inspection.ManifestOk,
            inspection.MerkleOk,
            inspection.Inspection.CheckedItems,
            verification.FailedItems,
            inspection.Inspection.Failures,
            verification.VerifiedAt);
    }
}
