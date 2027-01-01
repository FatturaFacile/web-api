// <copyright file="CrmAccountHealthProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>The last health evaluation of an account (table "crm_customer_health_profiles").</summary>
public sealed class CrmAccountHealthProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the account id.</summary>
    public Guid AccountId { get; set; }

    /// <summary>Gets or sets the activity score.</summary>
    public decimal ActivityScore { get; set; }

    /// <summary>Gets or sets the engagement score.</summary>
    public decimal EngagementScore { get; set; }

    /// <summary>Gets or sets the revenue score.</summary>
    public decimal RevenueScore { get; set; }

    /// <summary>Gets or sets the risk score.</summary>
    public decimal RiskScore { get; set; }

    /// <summary>Gets or sets the churn risk indicator.</summary>
    public string ChurnRiskIndicator { get; set; } = CrmRiskLevels.Low;

    /// <summary>Gets or sets the health index.</summary>
    public decimal HealthIndex { get; set; }

    /// <summary>Gets or sets the last interaction at.</summary>
    public DateTime? LastInteractionAt { get; set; }

    /// <summary>Gets or sets the open receivable amount.</summary>
    public decimal OpenReceivableAmount { get; set; }

    /// <summary>Gets or sets the overdue receivable amount.</summary>
    public decimal OverdueReceivableAmount { get; set; }

    /// <summary>Gets or sets the evaluation metrics.</summary>
    public string? EvaluationMetrics { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
