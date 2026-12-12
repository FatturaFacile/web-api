// <copyright file="ShelfLifeCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Pure shelf-life arithmetic (the legacy "ShelfLifeCalculatorService"): the date that governs a lot, the days and the share of the
/// shelf life left, and the traffic-light class.
/// </summary>
public static class ShelfLifeCalculator
{
    /// <summary>
    /// The expiry basis of an item kept by its best-before date.
    /// </summary>
    public const string BestBeforeBasis = "best_before_date";

    /// <summary>
    /// Gets the date that governs a lot: the best-before date for an item kept by it, the expiration date otherwise; each falls back to
    /// the other when the preferred one is missing.
    /// </summary>
    /// <param name="expirationDate">The expiration date of the lot.</param>
    /// <param name="bestBeforeDate">The best-before date of the lot.</param>
    /// <param name="expiryBasis">The expiry basis of the item.</param>
    /// <returns>The governing date, or <see langword="null"/> when the lot has none.</returns>
    public static DateOnly? GoverningDate(DateOnly? expirationDate, DateOnly? bestBeforeDate, string? expiryBasis) =>
        string.Equals(expiryBasis, BestBeforeBasis, StringComparison.Ordinal) ? bestBeforeDate ?? expirationDate : expirationDate ?? bestBeforeDate;

    /// <summary>
    /// Assesses a lot on a day.
    /// </summary>
    /// <param name="governingDate">The date that governs the lot.</param>
    /// <param name="productionDate">The production date of the lot.</param>
    /// <param name="fallbackTotalDays">The shelf life of the item, used when the production date gives no total.</param>
    /// <param name="reference">The day to assess on.</param>
    /// <returns>The assessment.</returns>
    public static ShelfLifeAssessment Assess(DateOnly? governingDate, DateOnly? productionDate, int? fallbackTotalDays, DateOnly reference)
    {
        if (governingDate is not { } governing)
        {
            return new ShelfLifeAssessment(GoverningDate: null, RemainingDays: null, TotalDays: null, ResidualPercent: null, TrafficLight: null);
        }

        var remaining = governing.DayNumber - reference.DayNumber;
        int? total = productionDate is { } produced ? governing.DayNumber - produced.DayNumber : null;
        if ((total is null || total <= 0) && fallbackTotalDays is > 0)
        {
            total = fallbackTotalDays;
        }

        decimal? percent = total is > 0 ? Math.Round(remaining / (decimal)total.Value * 100m, 2, MidpointRounding.AwayFromZero) : null;
        return new ShelfLifeAssessment(governing, remaining, total is > 0 ? total : null, percent, ShelfLifeTrafficLight.FromRemainingDays(remaining));
    }

    /// <summary>
    /// Checks a lot against a requirement. A lot without a governing date, or whose total life is unknown for a percentage rule, cannot be
    /// measured on that criterion and is not failed on it.
    /// </summary>
    /// <param name="assessment">The assessment of the lot.</param>
    /// <param name="requirement">The requirement.</param>
    /// <returns>Whether the lot complies and, when it does not, the criterion it failed on.</returns>
    public static ShelfLifeComplianceResult Compliance(ShelfLifeAssessment assessment, ShelfLifeRequirement requirement)
    {
        ArgumentNullException.ThrowIfNull(assessment);
        ArgumentNullException.ThrowIfNull(requirement);
        if (assessment.RemainingDays is not { } remaining || !requirement.IsDefined)
        {
            return new ShelfLifeComplianceResult(Compliant: true, FailedOn: null);
        }

        var failedOn = (requirement.MinResidualDays is { } days && remaining < days, requirement.MinResidualPercent is { } percent && assessment.ResidualPercent is { } residual && residual < percent) switch
        {
            (true, _) => "days",
            (_, true) => "percent",
            _ => null,
        };
        return new ShelfLifeComplianceResult(failedOn is null, failedOn);
    }
}
