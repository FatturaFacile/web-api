// <copyright file="QualityKpiReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>Reads the indicators of the active company.</summary>
/// <param name="records">The non-conformities.</param>
/// <param name="actions">The actions.</param>
/// <param name="audits">The audits.</param>
/// <param name="procedures">The procedures.</param>
public sealed class QualityKpiReader(
    IRepository<QualityNonconformity> records,
    IRepository<QualityCapaAction> actions,
    IRepository<QualityAudit> audits,
    IRepository<QualityProcedure> procedures)
{
    /// <summary>Reads the indicators.</summary>
    /// <param name="today">The reference date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The indicators.</returns>
    public async Task<QualityKpisDto> ReadAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var statuses = QualityVocabulary.OpenStatuses.ToList();
        var open = await records.ListAsync(x => statuses.Contains(x.Status), cancellationToken).ConfigureAwait(false);
        var allActions = await actions.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var planned = await audits.CountAsync(x => x.Status == QualityVocabulary.Planned, cancellationToken).ConfigureAwait(false);
        var running = await audits.CountAsync(x => x.Status == QualityVocabulary.InProgress, cancellationToken).ConfigureAwait(false);
        var late = await audits.CountAsync(x => x.Status == QualityVocabulary.Planned && x.PlannedDate < today, cancellationToken).ConfigureAwait(false);
        var approved = await procedures.CountAsync(x => x.Status == QualityVocabulary.Approved, cancellationToken).ConfigureAwait(false);
        var pending = await procedures.CountAsync(x => x.Status == QualityVocabulary.PendingApproval, cancellationToken).ConfigureAwait(false);
        var review = await procedures
            .CountAsync(x => x.Status == QualityVocabulary.Approved && x.ReviewDueDate != null && x.ReviewDueDate < today, cancellationToken)
            .ConfigureAwait(false);

        return new QualityKpisDto
        {
            AsOf = today,
            OpenNonconformities = QualityKpiCalculator.Nonconformities([.. open], today),
            Capa = QualityKpiCalculator.Capa([.. allActions], today),
            Effectiveness = QualityKpiCalculator.Effectiveness([.. allActions], today),
            Audits = new QualityAuditKpiDto { Planned = planned, InProgress = running, OverduePlanned = late },
            Procedures = new QualityProcedureKpiDto { Approved = approved, PendingApproval = pending, ReviewOverdue = review },
        };
    }
}
