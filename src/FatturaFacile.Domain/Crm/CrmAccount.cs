// <copyright file="CrmAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A company the sales team works with (table "crm_accounts"); master data lives on the linked contact.</summary>
public sealed class CrmAccount : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the contact id.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the parent account id.</summary>
    public Guid? ParentAccountId { get; set; }

    /// <summary>Gets or sets the account number.</summary>
    public string AccountNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the industry.</summary>
    public string? Industry { get; set; }

    /// <summary>Gets or sets the tier.</summary>
    public string Tier { get; set; } = CrmAccountTiers.Standard;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = CrmAccountStatuses.Active;

    /// <summary>Gets or sets the annual revenue.</summary>
    public decimal? AnnualRevenue { get; set; }

    /// <summary>Gets or sets the employee count.</summary>
    public int? EmployeeCount { get; set; }

    /// <summary>Gets or sets the website.</summary>
    public string? Website { get; set; }

    /// <summary>Gets or sets the owner user id.</summary>
    public Guid? OwnerUserId { get; set; }

    /// <summary>Gets or sets the customer health index.</summary>
    public decimal CustomerHealthIndex { get; set; } = 100m;

    /// <summary>Gets or sets the churn risk.</summary>
    public string ChurnRisk { get; set; } = CrmRiskLevels.Low;

    /// <summary>Gets or sets the lifecycle stage.</summary>
    public string LifecycleStage { get; set; } = "prospect";

    /// <summary>Gets or sets the last activity at.</summary>
    public DateTime? LastActivityAt { get; set; }

    /// <summary>Gets or sets the tags.</summary>
    public string? Tags { get; set; }

    /// <summary>Gets or sets the sales territory.</summary>
    public Guid? TerritoryId { get; set; }

    /// <summary>Gets or sets how the territory was chosen: "manual" or "rule".</summary>
    public string? TerritorySource { get; set; }

    /// <summary>Gets or sets when the territory was chosen.</summary>
    public DateTime? TerritoryAssignedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
