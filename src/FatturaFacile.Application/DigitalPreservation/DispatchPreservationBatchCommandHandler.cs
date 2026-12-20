// <copyright file="DispatchPreservationBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Handles <see cref="DispatchPreservationBatchCommand"/>; only owners and administrators dispatch, and a batch goes to the conservator once.</summary>
/// <param name="batches">The batches.</param>
/// <param name="access">Who may do what.</param>
/// <param name="loader">The loader of the batches.</param>
/// <param name="conservator">The external conservator.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="presenter">The presenter of the batches.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="logger">The logger.</param>
public sealed partial class DispatchPreservationBatchCommandHandler(
    IRepository<PreservationBatch> batches,
    TrustAccess access,
    PreservationBatchLoader loader,
    IPreservationConservator conservator,
    DigitalPreservationAudit audit,
    PreservationBatchPresenter presenter,
    IUnitOfWork unitOfWork,
    ILogger<DispatchPreservationBatchCommandHandler> logger)
    : IRequestHandler<DispatchPreservationBatchCommand, PreservationBatchDto>
{
    /// <inheritdoc/>
    public Task<PreservationBatchDto> Handle(DispatchPreservationBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The conservator refused the preservation batch {BatchId}.")]
    private static partial void LogDeliveryFailed(ILogger logger, Guid batchId, Exception exception);

    private async Task<PreservationBatchDto> HandleCoreAsync(DispatchPreservationBatchCommand request, CancellationToken cancellationToken)
    {
        var userId = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var loaded = (await loader.LoadAsync(request.Id, cancellationToken).ConfigureAwait(false)).RequireSealed();
        var batch = loaded.Batch;
        if (string.Equals(batch.Status, PreservationBatchStatuses.Dispatched, StringComparison.Ordinal))
        {
            throw BatchErrors.AlreadyDispatched();
        }

        ConservatorReceipt receipt;
        try
        {
            receipt = await conservator.DeliverAsync(
                new ConservatorSubmission(batch.BatchNumber, batch.Jurisdiction, batch.PdaSha256!, batch.MerkleRootSha256!, loaded.Package.ItemsCount, loaded.Package.TotalBytes),
                cancellationToken).ConfigureAwait(false);
        }
        catch (PreservationConservatorException exception)
        {
            LogDeliveryFailed(logger, batch.Id, exception);
            throw BatchErrors.ConservatorFailed();
        }

        batch.Status = PreservationBatchStatuses.Dispatched;
        batch.ExternalConservatorId = receipt.ConservatorId;
        batch.RdvReceipt = receipt.Receipt;
        batch.DispatchedAt = receipt.ReceivedAt;
        batch.DispatchedBy = userId;
        batches.Update(batch);
        await audit.AppendBatchAsync(
            DigitalPreservationAudit.BatchDispatched,
            batch,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = PreservationBatchStatuses.Sealed },
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = batch.Status, ["external_conservator_id"] = batch.ExternalConservatorId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(batch, loaded.Package);
    }
}
