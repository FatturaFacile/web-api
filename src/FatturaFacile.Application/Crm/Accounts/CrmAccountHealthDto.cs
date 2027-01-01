// <copyright file="CrmAccountHealthDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>The health evaluation of an account.</summary>
public sealed class CrmAccountHealthDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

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
    public string ChurnRiskIndicator { get; set; } = string.Empty;

    /// <summary>Gets or sets the health index.</summary>
    public decimal HealthIndex { get; set; }

    /// <summary>Gets or sets the last interaction at.</summary>
    public DateTime? LastInteractionAt { get; set; }

    /// <summary>Gets or sets the open receivable amount.</summary>
    public decimal OpenReceivableAmount { get; set; }

    /// <summary>Gets or sets the overdue receivable amount.</summary>
    public decimal OverdueReceivableAmount { get; set; }

    /// <summary>Gets or sets the evaluation metrics.</summary>
    public IReadOnlyDictionary<string, object?>? EvaluationMetrics { get; set; } = null;

    /// <summary>Gets or sets the updated at.</summary>
    public DateTime? UpdatedAt { get; set; }
}
