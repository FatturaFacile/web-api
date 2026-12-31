// <copyright file="SaveAlertRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Creates a rule, or replaces the one named by the route; omitted optional values are kept.</summary>
public sealed record SaveAlertRuleCommand : IRequest<AlertRuleDto>
{
    /// <summary>Gets the rule to change, from the route.</summary>
    [JsonIgnore]
    public Guid? Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the metric.</summary>
    public string? Metric { get; init; }

    /// <summary>Gets the component.</summary>
    public string? Component { get; init; }

    /// <summary>Gets the comparison.</summary>
    public string? Operator { get; init; }

    /// <summary>Gets the threshold.</summary>
    public double? Threshold { get; init; }

    /// <summary>Gets the window in minutes.</summary>
    public int? WindowMinutes { get; init; }

    /// <summary>Gets the severity.</summary>
    public string? Severity { get; init; }

    /// <summary>Gets the cooldown in minutes.</summary>
    public int? CooldownMinutes { get; init; }

    /// <summary>Gets the breaching evaluations that open an incident.</summary>
    public int? ConsecutiveBreaches { get; init; }

    /// <summary>Gets whether it is evaluated.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets the runbook.</summary>
    public Guid? RunbookId { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the channels.</summary>
    public IReadOnlyList<AlertChannelDto>? Channels { get; init; }
}
