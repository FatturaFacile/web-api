// <copyright file="DmsFlags.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Reads the true and false flags of query strings.</summary>
public static class DmsFlags
{
    /// <summary>Gets the spellings of a flag.</summary>
    public static IReadOnlyList<string> All { get; } = ["1", "0", "true", "false"];

    /// <summary>Tells whether a flag is on.</summary>
    /// <param name="flag">The flag.</param>
    /// <returns>True for 1 and true.</returns>
    public static bool IsTrue(string? flag) =>
        string.Equals(flag, "1", StringComparison.Ordinal) || string.Equals(flag, "true", StringComparison.OrdinalIgnoreCase);
}
