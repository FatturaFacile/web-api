// <copyright file="NotificationAlertRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>A threshold that notifies members when it is crossed (table "notification_alert_rules").</summary>
public sealed class NotificationAlertRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name, used as title of the notification.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the figure, see <see cref="NotificationAlertMetrics"/>.</summary>
    public string Metric { get; set; } = string.Empty;

    /// <summary>Gets or sets the limit; a value above it raises the alert.</summary>
    public decimal Threshold { get; set; }

    /// <summary>Gets or sets the currency of the amounts.</summary>
    public string? Currency { get; set; }

    /// <summary>Gets or sets the notification category.</summary>
    public string Category { get; set; } = "general";

    /// <summary>Gets or sets the recipients as a JSON array; empty for owners and administrators.</summary>
    public string RecipientsJson { get; set; } = "[]";

    /// <summary>Gets or sets a value indicating whether it is evaluated.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
