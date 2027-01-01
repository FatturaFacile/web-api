// <copyright file="SupplierRatingSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierMaster;

/// <summary>The vendor rating and purchase block policy of a company ("supplier_rating_settings").</summary>
public sealed class SupplierRatingSettings : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the weight of on-time-in-full.</summary>
    public int WeightOtif { get; set; } = 35;

    /// <summary>Gets or sets the weight of quality.</summary>
    public int WeightQuality { get; set; } = 30;

    /// <summary>Gets or sets the weight of price.</summary>
    public int WeightPrice { get; set; } = 15;

    /// <summary>Gets or sets the weight of compliance.</summary>
    public int WeightCompliance { get; set; } = 20;

    /// <summary>Gets or sets the minimum score.</summary>
    public decimal MinimumScore { get; set; } = 50m;

    /// <summary>Gets or sets the score of tier A.</summary>
    public int TierAThreshold { get; set; } = 90;

    /// <summary>Gets or sets the score of tier B.</summary>
    public int TierBThreshold { get; set; } = 75;

    /// <summary>Gets or sets the score of tier C.</summary>
    public int TierCThreshold { get; set; } = 60;

    /// <summary>Gets or sets the mode at order creation (off, warn, block).</summary>
    public string BlockModeCreate { get; set; } = "warn";

    /// <summary>Gets or sets the mode at order approval.</summary>
    public string BlockModeApprove { get; set; } = "warn";

    /// <summary>Gets or sets the mode at order issue.</summary>
    public string BlockModeIssue { get; set; } = "warn";

    /// <summary>Gets or sets the mode at payment.</summary>
    public string BlockModePayment { get; set; } = "warn";

    /// <summary>Gets or sets a value indicating whether certificates are checked.</summary>
    public bool BlockOnCertifications { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the rating is checked.</summary>
    public bool BlockOnRating { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the qualification status is checked.</summary>
    public bool BlockOnStatus { get; set; } = true;

    /// <summary>Gets or sets the certificate alert days, comma separated.</summary>
    public string AlertDays { get; set; } = "30,15,0";

    /// <summary>Gets or sets the delivery tolerance in days.</summary>
    public int OtifToleranceDays { get; set; }

    /// <summary>Gets or sets the quantity tolerance in percent.</summary>
    public decimal OtifTolerancePercent { get; set; }

    /// <summary>Gets or sets the months the rating looks back.</summary>
    public int EvaluationMonths { get; set; } = 12;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
