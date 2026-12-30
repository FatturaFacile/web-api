// <copyright file="AlertRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>An alert rule.</summary>
public sealed record AlertRuleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the runbook.</summary>
    public Guid? RunbookId { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the metric.</summary>
    public string Metric { get; init; } = string.Empty;

    /// <summary>Gets the component.</summary>
    public string? Component { get; init; }

    /// <summary>Gets the comparison.</summary>
    public string Operator { get; init; } = string.Empty;

    /// <summary>Gets the threshold.</summary>
    public double Threshold { get; init; }

    /// <summary>Gets the window in minutes.</summary>
    public int WindowMinutes { get; init; }

    /// <summary>Gets the severity.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets the cooldown in minutes.</summary>
    public int CooldownMinutes { get; init; }

    /// <summary>Gets the breaching evaluations that open an incident.</summary>
    public int ConsecutiveBreaches { get; init; }

    /// <summary>Gets the channels.</summary>
    public IReadOnlyList<AlertChannelDto> Channels { get; init; } = [];

    /// <summary>Gets a value indicating whether it is evaluated.</summary>
    public bool Enabled { get; init; }

    /// <summary>Gets the unresolved incidents.</summary>
    public int OpenIncidents { get; init; }

    /// <summary>Gets the last evaluation (UTC).</summary>
    public DateTime? LastEvaluatedAt { get; init; }

    /// <summary>Gets the last opened incident (UTC).</summary>
    public DateTime? LastTriggeredAt { get; init; }
}
