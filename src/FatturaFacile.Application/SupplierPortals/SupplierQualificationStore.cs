// <copyright file="SupplierQualificationStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The tables of the supplier qualification.</summary>
/// <param name="Criteria">The criteria.</param>
/// <param name="Assessments">The assessments.</param>
/// <param name="Scores">The scores.</param>
public sealed record SupplierQualificationStore(
    IRepository<SupplierQualificationCriterion> Criteria,
    IRepository<SupplierQualificationAssessment> Assessments,
    IRepository<SupplierQualificationScore> Scores)
{
    /// <summary>The newest completed assessment of a supplier.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assessment, if any.</returns>
    public async Task<SupplierQualificationAssessment?> LatestCompletedAsync(Guid supplierId, CancellationToken cancellationToken)
    {
        var rows = await Assessments.ListAsync(a => a.SupplierId == supplierId && a.Status == SupplierPortalVocabulary.Completed, cancellationToken).ConfigureAwait(false);
        return rows.OrderByDescending(a => a.CompletedAt).ThenByDescending(a => a.Id).FirstOrDefault();
    }

    /// <summary>Presents assessments with their scores.</summary>
    /// <param name="assessments">The assessments.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<QualificationAssessmentDto>> PresentAsync(IReadOnlyList<SupplierQualificationAssessment> assessments, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(assessments);
        return PresentCoreAsync(assessments, cancellationToken);
    }

    private async Task<IReadOnlyList<QualificationAssessmentDto>> PresentCoreAsync(IReadOnlyList<SupplierQualificationAssessment> assessments, CancellationToken cancellationToken)
    {
        var ids = assessments.Select(a => a.Id).ToList();
        var scores = await Scores.ListAsync(s => ids.Contains(s.AssessmentId), cancellationToken).ConfigureAwait(false);
        var criteria = await Criteria.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. assessments.Select(a => SupplierQualificationScoring.ToDto(a, scores.Where(s => s.AssessmentId == a.Id), criteria))];
    }
}
