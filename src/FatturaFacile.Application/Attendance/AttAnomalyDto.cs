// <copyright file="AttAnomalyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>A finding of the labour law evaluation of a day.</summary>
public sealed record AttAnomalyDto
{
    /// <summary>Gets the stable code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the severity, warning or violation.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets the numbers of the message.</summary>
    public IReadOnlyDictionary<string, object> Params { get; init; } = new Dictionary<string, object>(StringComparer.Ordinal);
}
