// <copyright file="ConsolidationCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A pre-run check.</summary>
public sealed record ConsolidationCheckDto
{
    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets error, warning or info.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether it passes.</summary>
    public bool Ok { get; init; }

    /// <summary>Gets the entity.</summary>
    public Guid? NodeId { get; init; }

    /// <summary>Gets the message parameters.</summary>
    public IReadOnlyDictionary<string, object?> Params { get; init; } = new Dictionary<string, object?>(StringComparer.Ordinal);
}
