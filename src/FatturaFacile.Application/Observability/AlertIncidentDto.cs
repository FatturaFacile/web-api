// <copyright file="AlertIncidentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>An incident.</summary>
public sealed record AlertIncidentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the rule.</summary>
    public Guid? RuleId { get; init; }

    /// <summary>Gets the runbook.</summary>
    public Guid? RunbookId { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the metric.</summary>
    public string? Metric { get; init; }

    /// <summary>Gets the severity.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the component.</summary>
    public string? Component { get; init; }

    /// <summary>Gets the last observed value.</summary>
    public double? ObservedValue { get; init; }

    /// <summary>Gets the threshold.</summary>
    public double? Threshold { get; init; }

    /// <summary>Gets the breaching evaluations.</summary>
    public int Occurrences { get; init; }

    /// <summary>Gets a value indicating whether it is public.</summary>
    public bool IsPublic { get; init; }

    /// <summary>Gets the public title.</summary>
    public string? PublicTitle { get; init; }

    /// <summary>Gets the public message.</summary>
    public string? PublicMessage { get; init; }

    /// <summary>Gets who acknowledged it.</summary>
    public string? AcknowledgedBy { get; init; }

    /// <summary>Gets the opening (UTC).</summary>
    public DateTime OpenedAt { get; init; }

    /// <summary>Gets the acknowledgement (UTC).</summary>
    public DateTime? AcknowledgedAt { get; init; }

    /// <summary>Gets the resolution (UTC).</summary>
    public DateTime? ResolvedAt { get; init; }
}
