// <copyright file="TelemetryBatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>The outcome of a batch.</summary>
public sealed record TelemetryBatchDto
{
    /// <summary>Gets the number of accepted messages.</summary>
    public int Accepted { get; init; }

    /// <summary>Gets the number of rejected messages.</summary>
    public int Rejected { get; init; }

    /// <summary>Gets the outcome of each message.</summary>
    public IReadOnlyList<TelemetryItemDto> Results { get; init; } = [];
}
