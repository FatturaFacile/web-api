// <copyright file="RetailTerminalMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The accepted payment methods of a till, stored as one text.</summary>
public static class RetailTerminalMethods
{
    /// <summary>Splits the stored text.</summary>
    /// <param name="stored">The text.</param>
    /// <returns>The methods.</returns>
    public static IReadOnlyList<string> Split(string? stored) =>
        stored?.Split(',', StringSplitOptions.RemoveEmptyEntries) ?? [];
}
