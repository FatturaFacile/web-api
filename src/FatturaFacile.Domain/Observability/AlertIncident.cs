// <copyright file="AlertIncident.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Observability;

/// <summary>A breach of an alert rule (table "observability_alert_incidents"). Platform record: not filtered by tenant.</summary>
public sealed class AlertIncident : IEntity
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Gets or sets the company concerned, if only one.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the rule.</summary>
    public Guid? RuleId { get; set; }

    /// <summary>Gets or sets the runbook.</summary>
    public Guid? RunbookId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the metric.</summary>
    public string? Metric { get; set; }

    /// <summary>Gets or sets the severity, one of <see cref="AlertSeverities"/>.</summary>
    public string Severity { get; set; } = AlertSeverities.Warning;

    /// <summary>Gets or sets the status, one of <see cref="IncidentStatuses"/>.</summary>
    public string Status { get; set; } = IncidentStatuses.Open;

    /// <summary>Gets or sets the status component.</summary>
    public string? Component { get; set; }

    /// <summary>Gets or sets the last observed value.</summary>
    public double? ObservedValue { get; set; }

    /// <summary>Gets or sets the threshold.</summary>
    public double? Threshold { get; set; }

    /// <summary>Gets or sets a value indicating whether the public status page shows it.</summary>
    public bool IsPublic { get; set; }

    /// <summary>Gets or sets the public title.</summary>
    public string? PublicTitle { get; set; }

    /// <summary>Gets or sets the public message.</summary>
    public string? PublicMessage { get; set; }

    /// <summary>Gets or sets the breaching evaluations.</summary>
    public int Occurrences { get; set; } = 1;

    /// <summary>Gets or sets who acknowledged it.</summary>
    public string? AcknowledgedBy { get; set; }

    /// <summary>Gets or sets the opening instant (UTC).</summary>
    public DateTime OpenedAt { get; set; }

    /// <summary>Gets or sets the acknowledgement instant (UTC).</summary>
    public DateTime? AcknowledgedAt { get; set; }

    /// <summary>Gets or sets the resolution instant (UTC).</summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>Gets or sets the last notification (UTC).</summary>
    public DateTime? LastNotifiedAt { get; set; }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }
}
