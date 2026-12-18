// <copyright file="AttLaborAnomaly.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>A finding of the labour law evaluation: the stable code, the severity and the numbers the message needs.</summary>
/// <param name="Code">The code, one of <see cref="AttAnomalyCodes"/>.</param>
/// <param name="IsViolation">Whether the finding is a violation (otherwise a warning).</param>
/// <param name="Params">The numbers of the message.</param>
public sealed record AttLaborAnomaly(string Code, bool IsViolation, IReadOnlyDictionary<string, object> Params)
{
    /// <summary>Gets the severity, "violation" or "warning".</summary>
    public string Severity => IsViolation ? "violation" : "warning";
}
