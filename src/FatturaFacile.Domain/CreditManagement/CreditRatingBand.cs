// <copyright file="CreditRatingBand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>A rating band of the credit scorecard, the Laravel table "credit_rating_bands".</summary>
public sealed class CreditRatingBand : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the rating, unique in the company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the lowest score of the band.</summary>
    public decimal MinScore { get; set; }

    /// <summary>Gets or sets the highest score of the band.</summary>
    public decimal MaxScore { get; set; }

    /// <summary>Gets or sets the risk level, one of <see cref="CreditRiskLevels"/>.</summary>
    public string RiskLevel { get; set; } = CreditRiskLevels.Medium;

    /// <summary>Gets or sets the share of the quarterly turnover the proposed limit starts from.</summary>
    public decimal LimitMultiplier { get; set; }

    /// <summary>Gets or sets the highest limit the band proposes; zero proposes no credit.</summary>
    public decimal LimitCeiling { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
