// <copyright file="TraceabilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The result of a forward or backward trace; only the members of the trace kind are written.
/// </summary>
/// <param name="Direction">"forward" or "backward".</param>
public sealed record TraceabilityDto(string Direction)
{
    /// <summary>Gets or initializes the traced jar lot (backward).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TraceJarLotDto? JarLot { get; init; }

    /// <summary>Gets or initializes the batch of the jar lot (backward).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TraceBatchDto? Batch { get; init; }

    /// <summary>Gets or initializes the traced apiary (forward).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TraceApiaryDto? Apiary { get; init; }

    /// <summary>Gets or initializes the traced intake (forward).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TraceIntakeDto? Intake { get; init; }

    /// <summary>Gets or initializes the reached batches (forward).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TraceBatchDto>? Batches { get; init; }
}
