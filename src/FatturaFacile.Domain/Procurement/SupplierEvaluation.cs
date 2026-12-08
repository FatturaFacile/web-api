// <copyright file="SupplierEvaluation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// A formal evaluation of a supplier over a period (table "supplier_evaluations").
/// </summary>
public sealed class SupplierEvaluation
    : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The maximum length of the comments a request may send.
    /// </summary>
    public const int CommentsMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="SupplierEvaluation"/> class.
    /// </summary>
    /// <param name="supplierId">The evaluated supplier.</param>
    /// <param name="evaluatorUserId">The user who recorded the evaluation.</param>
    /// <param name="periodStart">The first day of the evaluated period.</param>
    /// <param name="periodEnd">The last day of the evaluated period.</param>
    public SupplierEvaluation(Guid supplierId, Guid evaluatorUserId, DateOnly periodStart, DateOnly periodEnd)
    {
        SupplierId = supplierId;
        EvaluatorUserId = evaluatorUserId;
        EvaluationPeriodStart = periodStart;
        EvaluationPeriodEnd = periodEnd >= periodStart
            ? periodEnd
            : throw new ArgumentOutOfRangeException(nameof(periodEnd), periodEnd, "The period cannot end before it starts.");
    }

    private SupplierEvaluation()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the evaluated supplier.
    /// </summary>
    public Guid SupplierId { get; }

    /// <summary>
    /// Gets the user who recorded the evaluation.
    /// </summary>
    public Guid EvaluatorUserId { get; }

    /// <summary>
    /// Gets the first day of the evaluated period.
    /// </summary>
    public DateOnly EvaluationPeriodStart { get; }

    /// <summary>
    /// Gets the last day of the evaluated period.
    /// </summary>
    public DateOnly EvaluationPeriodEnd { get; }

    /// <summary>
    /// Gets the share of the deliveries that arrived on time, in percent.
    /// </summary>
    public decimal OnTimeDeliveryRate { get; private set; } = 100m;

    /// <summary>
    /// Gets the share of the goods that passed the quality check, in percent.
    /// </summary>
    public decimal QualityAcceptanceRate { get; private set; } = 100m;

    /// <summary>
    /// Gets the price competitiveness score from 0 to 100.
    /// </summary>
    public decimal PriceCompetitivenessScore { get; private set; } = 100m;

    /// <summary>
    /// Gets the overall rating letter (see <see cref="SupplierRatings"/>).
    /// </summary>
    public string OverallRating { get; private set; } = SupplierRatings.A;

    /// <summary>
    /// Gets a value indicating whether the evaluation keeps the supplier on the approved vendor list.
    /// </summary>
    public bool IsApprovedVendor { get; private set; } = true;

    /// <summary>
    /// Gets the comments of the evaluator.
    /// </summary>
    public string? Comments { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Sets the outcome of the evaluation.
    /// </summary>
    /// <param name="onTimeDeliveryRate">The on-time delivery rate from 0 to 100.</param>
    /// <param name="qualityAcceptanceRate">The quality acceptance rate from 0 to 100.</param>
    /// <param name="priceCompetitivenessScore">The price competitiveness score from 0 to 100.</param>
    /// <param name="overallRating">The overall rating letter.</param>
    /// <param name="isApprovedVendor">Whether the supplier stays on the approved vendor list.</param>
    /// <param name="comments">The comments, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">A figure is outside 0 to 100 or the rating is unknown.</exception>
    public void Conclude(decimal onTimeDeliveryRate, decimal qualityAcceptanceRate, decimal priceCompetitivenessScore, string overallRating, bool isApprovedVendor, string? comments)
    {
        OnTimeDeliveryRate = Percentage(onTimeDeliveryRate, nameof(onTimeDeliveryRate));
        QualityAcceptanceRate = Percentage(qualityAcceptanceRate, nameof(qualityAcceptanceRate));
        PriceCompetitivenessScore = Percentage(priceCompetitivenessScore, nameof(priceCompetitivenessScore));
        OverallRating = SupplierRatings.IsValid(overallRating)
            ? overallRating
            : throw new ArgumentOutOfRangeException(nameof(overallRating), overallRating, "Unknown rating.");
        IsApprovedVendor = isApprovedVendor;
        Comments = CatalogText.Optional(comments, CommentsMaxLength, nameof(comments));
    }

    private static decimal Percentage(decimal value, string parameterName) =>
        value is >= 0m and <= 100m
            ? decimal.Round(value, 2, MidpointRounding.AwayFromZero)
            : throw new ArgumentOutOfRangeException(parameterName, value, "The value must be between 0 and 100.");
}
