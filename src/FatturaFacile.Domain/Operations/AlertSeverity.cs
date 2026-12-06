// <copyright file="AlertSeverity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Operations;

/// <summary>
/// Severity codes of an <see cref="Alert"/>, stored and exchanged as lower-case strings (Laravel parity).
/// </summary>
public static class AlertSeverity
{
    /// <summary>
    /// Informational alert (default).
    /// </summary>
    public const string Info = "info";

    /// <summary>
    /// Alert that needs attention.
    /// </summary>
    public const string Warning = "warning";

    /// <summary>
    /// Alert that needs immediate action.
    /// </summary>
    public const string Critical = "critical";

    /// <summary>
    /// Gets the supported codes, most severe last.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Info, Warning, Critical];

    /// <summary>
    /// Determines whether a code is supported (case-sensitive, like Laravel "Rule::in").
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> for "info", "warning" and "critical".</returns>
    public static bool IsValid(string? code) => code is not null && All.Contains(code, StringComparer.Ordinal);
}
