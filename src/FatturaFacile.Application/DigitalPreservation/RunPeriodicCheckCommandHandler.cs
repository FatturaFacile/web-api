// <copyright file="RunPeriodicCheckCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Handles <see cref="RunPeriodicCheckCommand"/>; only owners and administrators run the checks.</summary>
/// <param name="checks">The periodic checks.</param>
/// <param name="access">Who may do what.</param>
/// <param name="loader">The loader of the batches.</param>
/// <param name="inspector">The inspector of the batches.</param>
/// <param name="logger">The access log.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RunPeriodicCheckCommandHandler(
    IRepository<PreservationPeriodicCheck> checks,
    TrustAccess access,
    PreservationBatchLoader loader,
    PreservationBatchInspector inspector,
    PreservationAccessLogger logger,
    DigitalPreservationAudit audit,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RunPeriodicCheckCommand, PreservationPeriodicCheckDto>
{
    /// <inheritdoc/>
    public Task<PreservationPeriodicCheckDto> Handle(RunPeriodicCheckCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationPeriodicCheckDto> HandleCoreAsync(RunPeriodicCheckCommand request, CancellationToken cancellationToken)
    {
        var userId = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var loaded = (await loader.LoadAsync(request.BatchId, cancellationToken).ConfigureAwait(false)).RequireSealed();
        var inspection = await inspector.InspectAsync(loaded, cancellationToken).ConfigureAwait(false);
        _ = await inspector.RecordAsync(loaded, inspection, PreservationVerificationTriggers.Periodic, cancellationToken).ConfigureAwait(false);
        var failedFiles = inspection.Inspection.Failures.Count(f => f.Sequence is not null);
        var check = new PreservationPeriodicCheck
        {
            BatchId = loaded.Batch.Id,
            CheckType = PreservationCheckTypes.Integrity,
            Passed = inspection.IsIntact,
            FilesChecked = inspection.Inspection.CheckedItems,
            FilesFailed = failedFiles,
            DetailsJson = PreservationJson.Write(new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["manifest_ok"] = inspection.Inspection.ManifestOk,
                ["merkle_ok"] = inspection.MerkleOk,
                ["failures"] = inspection.Inspection.Failures,
            }),
            PerformedAt = clock.UtcNow,
            PerformedBy = userId,
        };
        await checks.AddAsync(check, cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["batch_id"] = loaded.Batch.Id,
            ["passed"] = check.Passed,
            ["files_failed"] = failedFiles,
        };
        await logger.RecordAsync(loaded.Package.Id, PreservationBatchActions.PeriodicCheck, request.IpAddress, details, cancellationToken).ConfigureAwait(false);
        await audit.AppendBatchAsync(DigitalPreservationAudit.PeriodicCheckRun, loaded.Batch, before: null, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PreservationPeriodicCheckDto>(check);
    }
}
