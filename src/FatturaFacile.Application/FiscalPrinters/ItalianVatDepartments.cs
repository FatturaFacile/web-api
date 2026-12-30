// <copyright file="ItalianVatDepartments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The RT departments of the Italian VAT rates and natures.</summary>
public static class ItalianVatDepartments
{
    /// <summary>Gets the default mapping.</summary>
    public static IReadOnlyDictionary<string, int> Defaults { get; } = new Dictionary<string, int>(StringComparer.Ordinal)
    {
        ["22"] = 1,
        ["10"] = 2,
        ["5"] = 3,
        ["4"] = 4,
        ["N1"] = 5,
        ["N2"] = 6,
        ["N3"] = 7,
        ["N4"] = 8,
        ["N5"] = 9,
        ["N6"] = 10,
    };

    /// <summary>The defaults overridden by the valid entries of a device mapping.</summary>
    /// <param name="custom">The mapping of the device.</param>
    /// <returns>The effective mapping.</returns>
    public static IDictionary<string, int> Mapping(IReadOnlyDictionary<string, int>? custom)
    {
        var mapping = new Dictionary<string, int>(Defaults, StringComparer.Ordinal);
        foreach (var (key, department) in custom ?? new Dictionary<string, int>(StringComparer.Ordinal))
        {
            if (mapping.ContainsKey(key) && department >= 1)
            {
                mapping[key] = department;
            }
        }

        return mapping;
    }

    /// <summary>The nature of a line: N1 to N6 for a zero-rated one (exempt "N4" when not said), nothing for a taxed one.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The nature.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The nature or rate is unknown.</exception>
    public static string? NatureOf(ReceiptLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        if (line.TaxRate != 0m)
        {
            return null;
        }

        var nature = string.IsNullOrEmpty(line.VatNature) ? "N4" : line.VatNature[..Math.Min(2, line.VatNature.Length)].ToUpperInvariant();
        return Defaults.ContainsKey(nature) && nature is ['N', ..]
            ? nature
            : throw FiscalRule.Broken("lines", "unknown_vat_nature", "The VAT nature is not valid: use N1 to N6.", ("nature", line.VatNature));
    }

    /// <summary>The department of a line.</summary>
    /// <param name="line">The line.</param>
    /// <param name="mapping">The effective mapping.</param>
    /// <returns>The department.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The nature or rate is unknown.</exception>
    public static int DepartmentOf(ReceiptLine line, IDictionary<string, int> mapping)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(mapping);
        var key = NatureOf(line) ?? line.TaxRate.ToString("0.##", CultureInfo.InvariantCulture);
        return mapping.TryGetValue(key, out var department)
            ? department
            : throw FiscalRule.Broken("lines", "unknown_vat_rate", "The VAT rate has no department on this device.", ("rate", key));
    }
}
