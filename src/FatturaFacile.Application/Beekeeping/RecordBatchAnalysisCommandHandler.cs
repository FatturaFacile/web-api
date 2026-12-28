// <copyright file="RecordBatchAnalysisCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="RecordBatchAnalysisCommand"/>.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="reader">The batch views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordBatchAnalysisCommandHandler(
    IRepository<ExtractionBatch> batches,
    ExtractionBatchReader reader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordBatchAnalysisCommand, ExtractionBatchDto>
{
    /// <inheritdoc/>
    public Task<ExtractionBatchDto> Handle(RecordBatchAnalysisCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExtractionBatchDto> HandleCoreAsync(RecordBatchAnalysisCommand request, CancellationToken cancellationToken)
    {
        var batch = await batches.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.BatchNotFound();
        batch.TankCode = request.TankCode.Or(batch.TankCode);
        batch.DecantedOn = request.DecantedOn.Or(batch.DecantedOn);
        batch.MoisturePct = request.MoisturePct.Or(batch.MoisturePct);
        batch.HmfMgKg = request.HmfMgKg.Or(batch.HmfMgKg);
        batch.OrganolepticNotes = request.OrganolepticNotes.Or(batch.OrganolepticNotes);
        batches.Update(batch);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(batch, cancellationToken).ConfigureAwait(false);
    }
}
