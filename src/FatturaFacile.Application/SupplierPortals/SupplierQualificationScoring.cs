// <copyright file="SupplierQualificationScoring.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The weighted score, band and outcome of a qualification, and the views of assessments.</summary>
public static class SupplierQualificationScoring
{
    /// <summary>The lowest score that qualifies a supplier (band A).</summary>
    public const decimal QualifiedMinimum = 80m;

    /// <summary>The lowest score that qualifies a supplier with conditions (band B).</summary>
    public const decimal ConditionalMinimum = 60m;

    /// <summary>100 x sum(weight x score / max score) / sum(weight), two decimals.</summary>
    /// <param name="criteria">The active criteria.</param>
    /// <param name="scores">The scores by criterion.</param>
    /// <returns>The score from 0 to 100.</returns>
    public static decimal WeightedScore(IReadOnlyList<SupplierQualificationCriterion> criteria, IReadOnlyDictionary<Guid, decimal> scores)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        ArgumentNullException.ThrowIfNull(scores);
        var totalWeight = criteria.Sum(c => c.Weight);
        if (totalWeight <= 0)
        {
            return 0m;
        }

        var weighted = criteria.Sum(c => c.Weight * scores.GetValueOrDefault(c.Id) / Math.Max(1, c.MaxScore));
        return Math.Round(weighted / totalWeight * 100m, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>The band and outcome of a score.</summary>
    /// <param name="total">The weighted score.</param>
    /// <returns>The band and the outcome.</returns>
    public static (string Band, string Outcome) BandOf(decimal total) => total switch
    {
        >= QualifiedMinimum => ("A", SupplierPortalVocabulary.Qualified),
        >= ConditionalMinimum => ("B", SupplierPortalVocabulary.Conditional),
        _ => ("C", SupplierPortalVocabulary.NotQualified),
    };

    /// <summary>Writes an amount with two decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text.</returns>
    public static string Text(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>Presents a criterion.</summary>
    /// <param name="criterion">The criterion.</param>
    /// <returns>The view.</returns>
    public static QualificationCriterionDto ToDto(SupplierQualificationCriterion criterion)
    {
        ArgumentNullException.ThrowIfNull(criterion);
        return new QualificationCriterionDto(criterion.Id, criterion.Code, criterion.Name, criterion.Description, Text(criterion.Weight), criterion.MaxScore, criterion.IsActive, criterion.SortOrder);
    }

    /// <summary>Presents an assessment.</summary>
    /// <param name="assessment">The assessment.</param>
    /// <param name="scores">Its scores.</param>
    /// <param name="criteria">The criteria the scores refer to.</param>
    /// <returns>The view.</returns>
    public static QualificationAssessmentDto ToDto(
        SupplierQualificationAssessment assessment,
        IEnumerable<SupplierQualificationScore> scores,
        IReadOnlyList<SupplierQualificationCriterion> criteria)
    {
        ArgumentNullException.ThrowIfNull(assessment);
        ArgumentNullException.ThrowIfNull(scores);
        ArgumentNullException.ThrowIfNull(criteria);
        var known = criteria.ToDictionary(c => c.Id);
        var lines = scores
            .Select(s => (Score: s, Criterion: known.GetValueOrDefault(s.CriterionId)))
            .OrderBy(x => x.Criterion?.SortOrder ?? int.MaxValue)
            .ThenBy(x => x.Criterion?.Code, StringComparer.Ordinal)
            .Select(x => new QualificationScoreDto(
                x.Score.CriterionId,
                x.Criterion?.Code,
                x.Criterion?.Name,
                x.Criterion is null ? null : Text(x.Criterion.Weight),
                x.Criterion?.MaxScore,
                Text(x.Score.Score),
                x.Score.Notes));
        return new QualificationAssessmentDto(
            assessment.Id,
            assessment.SupplierId,
            assessment.OnboardingId,
            assessment.Status,
            assessment.TotalScore is { } total ? Text(total) : null,
            assessment.Band,
            assessment.Outcome,
            assessment.AssessedBy,
            assessment.CompletedAt,
            assessment.Notes,
            [.. lines],
            assessment.CreatedAt);
    }
}
