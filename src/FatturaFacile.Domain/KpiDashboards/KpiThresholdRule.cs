// <copyright file="KpiThresholdRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.KpiDashboards;

/// <summary>An alert rule such as "cash runway below 3 months"; both boundaries share the operator.</summary>
public sealed class KpiThresholdRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (tenant).</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the indicator.</summary>
    public string KpiCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the comparison operator.</summary>
    public string Operator { get; set; } = string.Empty;

    /// <summary>Gets or sets the warning boundary.</summary>
    public decimal? WarningValue { get; set; }

    /// <summary>Gets or sets the critical boundary.</summary>
    public decimal? CriticalValue { get; set; }

    /// <summary>Gets or sets the notification channels as a JSON array.</summary>
    public string ChannelsJson { get; set; } = "[]";

    /// <summary>Gets or sets how long a repeated breach stays silent.</summary>
    public int CooldownMinutes { get; set; }

    /// <summary>Gets or sets a value indicating whether the rule is evaluated.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
