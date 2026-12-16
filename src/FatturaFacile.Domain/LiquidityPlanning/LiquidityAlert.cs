// <copyright file="LiquidityAlert.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LiquidityPlanning;

/// <summary>
/// A crisis early-warning alert (negative bank balance, DSCR, capital loss, covenant, leverage). The texts are translation keys of
/// the seeded dictionary plus the params to fill in; the fingerprint identifies the condition so that the same one is not raised
/// twice while it lasts. The Laravel table "lp_alerts".
/// </summary>
public sealed class LiquidityAlert : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the type of condition.</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>Gets or sets the severity: info, warning or critical.</summary>
    public string Severity { get; set; } = "warning";

    /// <summary>Gets or sets the status (see <see cref="LiquidityAlertStatuses"/>).</summary>
    public string Status { get; set; } = LiquidityAlertStatuses.Open;

    /// <summary>Gets or sets the hash that identifies the condition.</summary>
    public string Fingerprint { get; set; } = string.Empty;

    /// <summary>Gets or sets the translation key of the title.</summary>
    public string TitleKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the translation key of the message.</summary>
    public string MessageKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the values that fill the message, as a JSON object.</summary>
    public string? ParamsJson { get; set; }

    /// <summary>Gets or sets when the condition was detected.</summary>
    public DateTime DetectedAt { get; set; }

    /// <summary>Gets or sets when a user took charge of the alert.</summary>
    public DateTime? AcknowledgedAt { get; set; }

    /// <summary>Gets or sets the user who took charge of the alert.</summary>
    public Guid? AcknowledgedBy { get; set; }

    /// <summary>Gets or sets when the alert was resolved.</summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>Gets or sets when the notifications were last sent.</summary>
    public DateTime? LastNotifiedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
