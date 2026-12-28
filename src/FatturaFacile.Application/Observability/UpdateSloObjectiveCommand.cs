// <copyright file="UpdateSloObjectiveCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Sets the objective of a component.</summary>
public sealed record UpdateSloObjectiveCommand : IRequest<SloReportDto>
{
    /// <summary>Gets the component, from the route.</summary>
    [JsonIgnore]
    public string Component { get; init; } = string.Empty;

    /// <summary>Gets the availability target in percent.</summary>
    public double? AvailabilityTarget { get; init; }

    /// <summary>Gets the latency target in milliseconds.</summary>
    public int? LatencyTargetMs { get; init; }

    /// <summary>Gets the share of requests that must meet the latency, in percent.</summary>
    public double? LatencyComplianceTarget { get; init; }

    /// <summary>Gets the window in days.</summary>
    public int? WindowDays { get; init; }
}
