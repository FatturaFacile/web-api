// <copyright file="QrBillPerforations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// The perforation line styles printed around a Swiss QR-bill payment part.
/// </summary>
public static class QrBillPerforations
{
    /// <summary>
    /// No perforation line.
    /// </summary>
    public const string None = "NONE";

    /// <summary>
    /// Dashed line.
    /// </summary>
    public const string DashedLine = "DASHED_LINE";

    /// <summary>
    /// Dashed line with scissor symbols (default).
    /// </summary>
    public const string DashedLineWithScissors = "DASHED_LINE_WITH_SCISSORS";

    /// <summary>
    /// Gets the supported styles.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [None, DashedLine, DashedLineWithScissors];

    /// <summary>
    /// Determines whether a style is supported (case-sensitive).
    /// </summary>
    /// <param name="style">The style.</param>
    /// <returns><see langword="true"/> for a style of <see cref="All"/>.</returns>
    public static bool IsValid(string? style) => style is not null && All.Contains(style, StringComparer.Ordinal);
}
