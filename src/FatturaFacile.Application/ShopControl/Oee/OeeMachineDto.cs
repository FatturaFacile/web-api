// <copyright file="OeeMachineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ShopControl.Oee;

/// <summary>The telemetry state of a machine.</summary>
public sealed record OeeMachineDto
{
    /// <summary>Gets the machine.</summary>
    public Guid MachineCenterId { get; init; }

    /// <summary>Gets the code.</summary>
    public string MachineCode { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether Industria 4.0 applies.</summary>
    [JsonPropertyName("industria_40")]
    public bool Industria40 { get; init; }

    /// <summary>Gets a value indicating whether Transizione 5.0 applies.</summary>
    [JsonPropertyName("transizione_50")]
    public bool Transizione50 { get; init; }

    /// <summary>Gets never, stale or online.</summary>
    public string TelemetryStatus { get; init; } = string.Empty;

    /// <summary>Gets the last signal.</summary>
    public DateTime? TelemetryLastSeenAt { get; init; }
}
