// <copyright file="SupplierRatingResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Resolves the rating score (0 to 100) the bid scoring uses for each supplier (Laravel "SupplierScorecardRatingResolver"):
/// the score kept on the supplier, else the latest scorecard (average of the OTIF and the compliance), else the latest
/// evaluation (average of delivery, quality and price), else the middle of the band of the rating grade (default tier
/// thresholds 90, 75 and 60), else 75.
/// </summary>
/// <param name="suppliers">The supplier repository.</param>
/// <param name="scorecards">The scorecard repository.</param>
/// <param name="evaluations">The evaluation repository.</param>
public sealed class SupplierRatingResolver(IRepository<Supplier> suppliers, IRepository<SupplierScorecard> scorecards, IRepository<SupplierEvaluation> evaluations)
{
    /// <summary>
    /// The score of a supplier nothing is known about.
    /// </summary>
    public const decimal DefaultScore = 75m;

    private const decimal TierA = 90m;
    private const decimal TierB = 75m;
    private const decimal TierC = 60m;

    /// <summary>
    /// Resolves the rating scores of suppliers.
    /// </summary>
    /// <param name="supplierIds">The suppliers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The score of each supplier that exists.</returns>
    public Task<IReadOnlyDictionary<Guid, decimal>> ResolveAsync(IReadOnlyCollection<Guid> supplierIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplierIds);
        return ResolveCoreAsync([.. supplierIds.Distinct()], cancellationToken);
    }

    private static decimal Clamp(decimal score) => decimal.Round(Math.Clamp(score, 0m, 100m), 2, MidpointRounding.AwayFromZero);

    private static decimal ScoreOf(Supplier supplier, SupplierScorecard? card, SupplierEvaluation? review) => (supplier.RatingScore, card, review) switch
    {
        ({ } kept, _, _) => Clamp(kept),
        (null, { } scorecard, _) => Clamp((scorecard.OtifPercentage + scorecard.ComplianceScore) / 2m),
        (null, null, { } evaluation) => Clamp((evaluation.OnTimeDeliveryRate + evaluation.QualityAcceptanceRate + evaluation.PriceCompetitivenessScore) / 3m),
        _ => GradeScore(supplier.Rating),
    };

    private static decimal GradeScore(string? rating)
    {
        var grade = (rating ?? string.Empty).Trim().ToUpperInvariant();
        return grade switch
        {
            "A+" or "A" => decimal.Round((TierA + 100m) / 2m, 2, MidpointRounding.AwayFromZero),
            "B" => decimal.Round((TierB + TierA) / 2m, 2, MidpointRounding.AwayFromZero),
            "C" => decimal.Round((TierC + TierB) / 2m, 2, MidpointRounding.AwayFromZero),
            "D" => decimal.Round(TierC / 2m, 2, MidpointRounding.AwayFromZero),
            _ => decimal.TryParse(grade, NumberStyles.Number, CultureInfo.InvariantCulture, out var numeric) ? Clamp(numeric) : DefaultScore,
        };
    }

    private async Task<IReadOnlyDictionary<Guid, decimal>> ResolveCoreAsync(List<Guid> ids, CancellationToken cancellationToken)
    {
        var rows = (await suppliers.ListAsync(s => ids.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id);
        var cards = (await scorecards.ListAsync(c => ids.Contains(c.SupplierId), cancellationToken).ConfigureAwait(false))
            .GroupBy(c => c.SupplierId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(c => c.Year).ThenByDescending(c => c.Quarter).First());
        var reviews = (await evaluations.ListAsync(e => ids.Contains(e.SupplierId), cancellationToken).ConfigureAwait(false))
            .GroupBy(e => e.SupplierId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(e => e.EvaluationPeriodEnd).First());
        var scores = new Dictionary<Guid, decimal>();
        foreach (var id in ids.Where(rows.ContainsKey))
        {
            scores[id] = ScoreOf(rows[id], cards.GetValueOrDefault(id), reviews.GetValueOrDefault(id));
        }

        return scores;
    }
}
