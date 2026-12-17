// <copyright file="ConcedeInspectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Procedures;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Handles <see cref="ConcedeInspectionCommand"/>: owners, administrators or quality.approve only.</summary>
/// <param name="book">The inspection book.</param>
/// <param name="holds">The lot quarantine.</param>
/// <param name="approver">The approval permission.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="records">The non-conformities.</param>
/// <param name="currentUser">The user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConcedeInspectionCommandHandler(
    InspectionBook book,
    InspectionLotHolds holds,
    ProcedureApproverAccess approver,
    IRepository<QualityInspection> inspections,
    IRepository<QualityNonconformity> records,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<ConcedeInspectionCommand, InspectionDto>
{
    private const string UseAsIs = "use_as_is";

    /// <inheritdoc />
    public Task<InspectionDto> Handle(ConcedeInspectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InspectionDto> HandleCoreAsync(ConcedeInspectionCommand request, CancellationToken cancellationToken)
    {
        var inspection = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await approver.EnsureCanApproveAsync(cancellationToken).ConfigureAwait(false);
        if (!string.Equals(inspection.Result, QualityInspectionVocabulary.Fail, StringComparison.Ordinal))
        {
            throw InspectionErrors.OnlyFailedConceded();
        }

        inspection.Result = QualityInspectionVocabulary.ConditionalPass;
        inspection.ConcessionNotes = request.ConcessionNotes.Value;
        inspection.ConcededBy = currentUser.UserId;
        inspection.BlocksRelease = false;
        inspections.Update(inspection);

        if (inspection.NonconformityId is { } recordId
            && await records.GetByIdAsync(recordId, cancellationToken).ConfigureAwait(false) is { ContainmentType: null } record
            && QualityVocabulary.OpenStatuses.Contains(record.Status, StringComparer.Ordinal))
        {
            record.ContainmentType = UseAsIs;
            record.ContainmentAction = inspection.ConcessionNotes;
            record.Disposition = UseAsIs;
            record.DispositionNotes = inspection.ConcessionNotes;
            record.DispositionedBy = currentUser.UserId;
            record.ConcessionGranted = true;
            records.Update(record);
        }

        await holds.ReleaseLotAsync(inspection, cancellationToken).ConfigureAwait(false);
        await book.AuditAsync("QI_INSPECTION_CONCEDED", inspection, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeDetailAsync(inspection, cancellationToken).ConfigureAwait(false);
    }
}
