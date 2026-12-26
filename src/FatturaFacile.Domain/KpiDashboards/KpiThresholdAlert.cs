// <copyright file="KpiThresholdAlert.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.KpiDashboards;

/// <summary>A threshold breach.</summary>
public sealed class KpiThresholdAlert : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (tenant).</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the breached rule.</summary>
    public Guid RuleId { get; set; }

    /// <summary>Gets or sets the indicator.</summary>
    public string KpiCode { get; set; } = string.Empty;

    /// <summary>Gets or sets "warning" or "critical".</summary>
    public string Severity { get; set; } = string.Empty;

    /// <summary>Gets or sets the value observed.</summary>
    public decimal ObservedValue { get; set; }

    /// <summary>Gets or sets the boundary crossed.</summary>
    public decimal ThresholdValue { get; set; }

    /// <summary>Gets or sets "open" or "acknowledged".</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the channels as a JSON array.</summary>
    public string ChannelsJson { get; set; } = "[]";

    /// <summary>Gets or sets when the breach was seen (UTC).</summary>
    public DateTime TriggeredAt { get; set; }

    /// <summary>Gets or sets until when a repeated breach stays silent (UTC).</summary>
    public DateTime CooldownUntil { get; set; }

    /// <summary>Gets or sets when the alert was acknowledged (UTC).</summary>
    public DateTime? AcknowledgedAt { get; set; }

    /// <summary>Gets or sets who acknowledged it.</summary>
    public Guid? AcknowledgedBy { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
