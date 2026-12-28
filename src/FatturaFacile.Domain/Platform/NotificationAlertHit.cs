// <copyright file="NotificationAlertHit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>A subject that already raised a rule and is still above it (table "notification_alert_hits").</summary>
public sealed class NotificationAlertHit : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the rule.</summary>
    public Guid RuleId { get; set; }

    /// <summary>Gets or sets the customer, or the company for company-wide figures.</summary>
    public Guid SubjectId { get; set; }

    /// <summary>Gets or sets when the alert was raised.</summary>
    public DateTime FiredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
