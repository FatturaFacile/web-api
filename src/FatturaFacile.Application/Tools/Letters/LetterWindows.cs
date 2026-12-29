// <copyright file="LetterWindows.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>The side of the envelope window the recipient is printed on.</summary>
public static class LetterWindows
{
    /// <summary>The window on the left.</summary>
    public const string Left = "left";

    /// <summary>The window on the right, the Swiss default.</summary>
    public const string Right = "right";

    /// <summary>Gets both sides.</summary>
    public static IReadOnlyList<string> All { get; } = [Left, Right];
}
