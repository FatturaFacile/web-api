// <copyright file="QuadraturaCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissVat;

/// <summary>
/// Single accounting quadratura invariant check result.
/// </summary>
/// <param name="Code">Check code (Q1..Q9).</param>
/// <param name="Severity">Severity ("blocker" or "warning").</param>
/// <param name="Passed">True if check passed.</param>
/// <param name="Expected">Expected value.</param>
/// <param name="Actual">Actual value.</param>
/// <param name="Difference">Absolute difference.</param>
/// <param name="MessageKey">Localization resource key.</param>
public sealed record QuadraturaCheckDto(
    string Code,
    string Severity,
    bool Passed,
    string Expected,
    string Actual,
    string Difference,
    string MessageKey)
{
    /// <summary>
    /// Gets the localized description of the check.
    /// </summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>
    /// Gets the values of the placeholders of the description.
    /// </summary>
    public IReadOnlyDictionary<string, object?> Params { get; init; } = new Dictionary<string, object?>(StringComparer.Ordinal);
}
