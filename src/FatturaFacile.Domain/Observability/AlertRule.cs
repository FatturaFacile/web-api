// <copyright file="AlertRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Observability;

/// <summary>A threshold watched by the alerting (table "observability_alert_rules"). Platform record: not filtered by tenant.</summary>
public sealed class AlertRule : IEntity, ISoftDeletable
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Gets or sets the company the rule is limited to; <see langword="null"/> watches the platform.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the runbook to follow.</summary>
    public Guid? RunbookId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the metric, one of <see cref="AlertMetrics"/>.</summary>
    public string Metric { get; set; } = string.Empty;

    /// <summary>Gets or sets the status component, one of <see cref="StatusComponents"/>.</summary>
    public string? Component { get; set; }

    /// <summary>Gets or sets the comparison, one of <see cref="AlertOperators"/>.</summary>
    public string Operator { get; set; } = ">";

    /// <summary>Gets or sets the threshold.</summary>
    public double Threshold { get; set; }

    /// <summary>Gets or sets the evaluation window in minutes.</summary>
    public int WindowMinutes { get; set; } = 5;

    /// <summary>Gets or sets the severity, one of <see cref="AlertSeverities"/>.</summary>
    public string Severity { get; set; } = AlertSeverities.Warning;

    /// <summary>Gets or sets the minutes between two notifications.</summary>
    public int CooldownMinutes { get; set; } = 15;

    /// <summary>Gets or sets the breaching evaluations that open an incident.</summary>
    public int ConsecutiveBreaches { get; set; } = 1;

    /// <summary>Gets or sets the notification channels as a JSON array.</summary>
    public string ChannelsJson { get; set; } = "[]";

    /// <summary>Gets or sets a value indicating whether the rule is evaluated.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Gets or sets the breaching evaluations so far.</summary>
    public int BreachCount { get; set; }

    /// <summary>Gets or sets the last evaluation (UTC).</summary>
    public DateTime? LastEvaluatedAt { get; set; }

    /// <summary>Gets or sets the last time an incident was opened (UTC).</summary>
    public DateTime? LastTriggeredAt { get; set; }

    /// <summary>Gets or sets the creation instant (UTC).</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Gets or sets the last change (UTC).</summary>
    public DateTime UpdatedAt { get; set; }

    /// <inheritdoc/>
    public DateTime? DeletedAt { get; set; }

    /// <inheritdoc/>
    public Guid? DeletedBy { get; set; }

    /// <inheritdoc/>
    public bool IsDeleted => DeletedAt is not null;

    /// <inheritdoc/>
    public void MarkDeleted(DateTime at, Guid? by)
    {
        DeletedAt = at;
        DeletedBy = by;
    }

    /// <inheritdoc/>
    public void Restore()
    {
        DeletedAt = null;
        DeletedBy = null;
    }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }
}
