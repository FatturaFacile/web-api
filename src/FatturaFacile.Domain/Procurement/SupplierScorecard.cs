// <copyright file="SupplierScorecard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The quarterly scorecard of a supplier (table "supplier_scorecards"): one row per supplier, year and quarter.
/// </summary>
/// <param name="supplierId">The supplier.</param>
/// <param name="year">The year of the scorecard.</param>
/// <param name="quarter">The quarter of the scorecard, as the client sent it.</param>
public sealed class SupplierScorecard(Guid supplierId, int year, int quarter) : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The risk level of a supplier that delivers on time.
    /// </summary>
    public const string LowRisk = "low";

    /// <summary>
    /// The risk level of a supplier with a few late deliveries.
    /// </summary>
    public const string MediumRisk = "medium";

    /// <summary>
    /// The risk level of a supplier with many late deliveries.
    /// </summary>
    public const string HighRisk = "high";

    /// <summary>
    /// The empty JSON object, the value of the free-form data of a scorecard.
    /// </summary>
    public const string EmptyData = "{}";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the supplier.
    /// </summary>
    public Guid SupplierId { get; } = supplierId;

    /// <summary>
    /// Gets the year.
    /// </summary>
    public int Year { get; } = year;

    /// <summary>
    /// Gets the quarter.
    /// </summary>
    public int Quarter { get; } = quarter;

    /// <summary>
    /// Gets the on-time-in-full percentage.
    /// </summary>
    public decimal OtifPercentage { get; private set; } = 100m;

    /// <summary>
    /// Gets the defects per million parts.
    /// </summary>
    public int DefectPpm { get; private set; }

    /// <summary>
    /// Gets the cost savings achieved with the supplier.
    /// </summary>
    public decimal CostSavingsAmount { get; private set; }

    /// <summary>
    /// Gets the compliance score from 0 to 100.
    /// </summary>
    public decimal ComplianceScore { get; private set; } = 100m;

    /// <summary>
    /// Gets the risk level (low, medium or high).
    /// </summary>
    public string RiskLevel { get; private set; } = LowRisk;

    /// <summary>
    /// Gets a value indicating whether the supplier was on the approved vendor list.
    /// </summary>
    public bool IsAvlActive { get; private set; } = true;

    /// <summary>
    /// Gets the detail figures of the scorecard as a JSON object.
    /// </summary>
    public string ScorecardData { get; private set; } = EmptyData;

    /// <summary>
    /// Maps an on-time percentage to a risk level.
    /// </summary>
    /// <param name="otifPercentage">The on-time-in-full percentage.</param>
    /// <returns>High below 80, medium below 95, low otherwise.</returns>
    public static string RiskFor(decimal otifPercentage) => otifPercentage switch
    {
        < 80m => HighRisk,
        < 95m => MediumRisk,
        _ => LowRisk,
    };

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Records the computed figures of the quarter.
    /// </summary>
    /// <param name="otifPercentage">The on-time-in-full percentage (the risk level is read before the rounding).</param>
    /// <param name="isAvlActive">Whether the supplier is on the approved vendor list.</param>
    /// <param name="scorecardData">The detail figures as a JSON object.</param>
    public void Record(decimal otifPercentage, bool isAvlActive, string scorecardData)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scorecardData);
        OtifPercentage = decimal.Round(otifPercentage, 2, MidpointRounding.AwayFromZero);
        DefectPpm = 0;
        CostSavingsAmount = 0m;
        ComplianceScore = 100m;
        RiskLevel = RiskFor(otifPercentage);
        IsAvlActive = isAvlActive;
        ScorecardData = scorecardData;
    }
}
