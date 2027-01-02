// <copyright file="SupplierSscc.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Wms.LoadUnits;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The serial shipping container codes a supplier puts on its pallets and boxes.
/// </summary>
public static class SupplierSscc
{
    private const int Length = 18;

    /// <summary>Removes separators and the "00" application identifier a GS1-128 scan adds.</summary>
    /// <param name="raw">The typed or scanned code.</param>
    /// <returns>The normalized code.</returns>
    public static string Normalize(string? raw)
    {
        var digits = string.Concat((raw ?? string.Empty).Where(c => !char.IsWhiteSpace(c) && c is not ('-' or '(' or ')')));
        return digits.Length == Length + 2 && digits.StartsWith("00", StringComparison.Ordinal) && digits.All(char.IsAsciiDigit) ? digits[2..] : digits;
    }

    /// <summary>Tells whether a normalized code has 18 digits and a right GS1 check digit.</summary>
    /// <param name="code">The normalized code.</param>
    /// <returns><see langword="true"/> when valid.</returns>
    public static bool IsValid(string code)
    {
        ArgumentNullException.ThrowIfNull(code);
        return code.Length == Length
            && code.All(char.IsAsciiDigit)
            && LoadUnitIdentifiers.CheckDigit(code[..^1]) == int.Parse(code[^1..], CultureInfo.InvariantCulture);
    }
}
