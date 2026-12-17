// <copyright file="CompleteInspectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>
/// Completes an inspection: a failed major or critical characteristic rejects it, a failed minor one or a measure near a limit
/// approves it with reservations. A rejection raises a non-conformity unless switched off.
/// </summary>
/// <param name="book">The inspection book.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="approvers">The approval access.</param>
/// <param name="raiser">The non-conformity raiser.</param>
/// <param name="records">The non-conformity book, used for the caller, clock and ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CompleteInspectionCommandHandler(
    InspectionBook book,
    IRepository<QmcInspection> inspections,
    QmcApproverAccess approvers,
    InspectionNcrRaiser raiser,
    NonconformityBook records,
    IUnitOfWork unitOfWork) : IRequestHandler<CompleteInspectionCommand, InspectionDto>
{
    /// <inheritdoc/>
    public Task<InspectionDto> Handle(CompleteInspectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InspectionDto> HandleCoreAsync(CompleteInspectionCommand request, CancellationToken cancellationToken)
    {
        var inspection = await book.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await book.ResultsAsync(inspection.Id, cancellationToken).ConfigureAwait(false);
        var missing = rows.Where(x => x.IsMandatory && x.Outcome is null).Select(x => x.CharacteristicCode).ToList();
        if (missing.Count > 0)
        {
            throw QmcErrors.MandatoryResultsMissing(string.Join(", ", missing));
        }

        var computed = ToleranceEvaluator.Disposition(rows);
        var final = request.OverrideStatus.Value ?? computed;
        var overridden = !string.Equals(final, computed, StringComparison.Ordinal);
        if (overridden)
        {
            await approvers.EnsureCanApproveAsync(cancellationToken).ConfigureAwait(false);
            if (string.IsNullOrWhiteSpace(request.DispositionNotes.Value))
            {
                throw QmcErrors.OverrideNotesRequired();
            }
        }

        inspection.Status = final;
        inspection.ComputedStatus = computed;
        inspection.OverriddenBy = overridden ? records.UserId : null;
        inspection.DispositionNotes = request.DispositionNotes.Value ?? inspection.DispositionNotes;
        inspection.QuantityInspected = request.QuantityInspected.Value ?? inspection.QuantityInspected;
        inspection.QuantityRejected = request.QuantityRejected.Value ?? inspection.QuantityRejected;
        inspection.AutoNcr = request.AutoNcr.Value ?? inspection.AutoNcr;
        inspection.InspectedAt ??= records.UtcNow;
        inspection.CompletedAt = records.UtcNow;
        inspection.CompletedBy = records.UserId;
        inspections.Update(inspection);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = final, ["computed"] = computed };
        await records.Journal.AuditAsync("QMC_INSPECTION_COMPLETED", nameof(QmcInspection), inspection.Id, details, cancellationToken).ConfigureAwait(false);

        if (inspection.AutoNcr && string.Equals(final, QmcVocabulary.Rejected, StringComparison.Ordinal))
        {
            _ = await raiser.EnsureAsync(inspection, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(inspection, cancellationToken).ConfigureAwait(false);
    }
}
