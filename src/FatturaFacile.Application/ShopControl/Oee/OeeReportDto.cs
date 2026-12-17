// <copyright file="OeeReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ShopControl.Oee;

/// <summary>Overall equipment effectiveness of a period.</summary>
public sealed record OeeReportDto
{
    /// <summary>Gets the work center.</summary>
    public Guid WorkCenterId { get; init; }

    /// <summary>Gets the machine.</summary>
    public Guid? MachineCenterId { get; init; }

    /// <summary>Gets the start.</summary>
    public DateTimeOffset From { get; init; }

    /// <summary>Gets the end.</summary>
    public DateTimeOffset To { get; init; }

    /// <summary>Gets the granularity.</summary>
    public string Granularity { get; init; } = string.Empty;

    /// <summary>Gets the figures of the whole period.</summary>
    public OeeMetricsDto Summary { get; init; } = new();

    /// <summary>Gets the targets of the work center.</summary>
    public OeeTargetsDto TargetsPercent { get; init; } = new();

    /// <summary>Gets a value indicating whether the OEE target is met.</summary>
    public bool MeetsTarget { get; init; }

    /// <summary>Gets the distance from the target in points.</summary>
    public double GapToTargetPercent { get; init; }

    /// <summary>Gets the minutes lost by category.</summary>
    public IReadOnlyDictionary<string, OeeLossDto> SixBigLosses { get; init; } = new Dictionary<string, OeeLossDto>(StringComparer.Ordinal);

    /// <summary>Gets the figures by bucket; omitted by the summary.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<OeePeriodDto>? Series { get; init; }

    /// <summary>Gets the telemetry state of the machines.</summary>
    public IReadOnlyList<OeeMachineDto> Machines { get; init; } = [];
}
