// <copyright file="CancelInspectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Handles <see cref="CancelInspectionCommand"/>.</summary>
/// <param name="book">The inspection book.</param>
/// <param name="holds">The lot quarantine.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelInspectionCommandHandler(InspectionBook book, InspectionLotHolds holds, IRepository<QualityInspection> inspections, IUnitOfWork unitOfWork) : IRequestHandler<CancelInspectionCommand, InspectionDto>
{
    /// <inheritdoc />
    public Task<InspectionDto> Handle(CancelInspectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InspectionDto> HandleCoreAsync(CancelInspectionCommand request, CancellationToken cancellationToken)
    {
        var inspection = await book.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        inspection.Status = QualityInspectionVocabulary.Cancelled;
        inspection.BlocksRelease = false;
        inspections.Update(inspection);
        await holds.ReleaseLotAsync(inspection, cancellationToken).ConfigureAwait(false);
        await book.AuditAsync("QI_INSPECTION_CANCELLED", inspection, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeDetailAsync(inspection, cancellationToken).ConfigureAwait(false);
    }
}
