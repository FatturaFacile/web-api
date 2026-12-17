// <copyright file="TelemetryItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>The outcome of one message of a batch.</summary>
public sealed record TelemetryItemDto
{
    /// <summary>Gets the position in the batch.</summary>
    public int Index { get; init; }

    /// <summary>Gets the outcome: accepted or rejected.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the stored reading.</summary>
    public CmmsReadingDto? Reading { get; init; }

    /// <summary>Gets the error message.</summary>
    public string? Error { get; init; }

    /// <summary>Gets the error code.</summary>
    public string? Code { get; init; }
}
