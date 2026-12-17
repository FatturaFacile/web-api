// <copyright file="CadPartRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>Normalizes the parts of a CAD export and keeps them within the limits of the items.</summary>
public static class CadPartRules
{
    /// <summary>The largest number of parts of one import.</summary>
    public const int MaxParts = 500;

    private const int MaxCode = 50;

    /// <summary>Normalizes the parts, dropping those without a code.</summary>
    /// <param name="parts">The parts.</param>
    /// <returns>The normalized parts.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">No part is usable, or there are too many or too long codes.</exception>
    public static IReadOnlyList<CadPart> Normalize(IEnumerable<CadPart> parts)
    {
        ArgumentNullException.ThrowIfNull(parts);
        List<CadPart> result = [];
        foreach (var part in parts)
        {
            var code = part.ItemCode.Trim();
            if (code.Length == 0)
            {
                continue;
            }

            if (code.Length > MaxCode)
            {
                throw PlmErrors.CadCodeTooLong(code[..MaxCode]);
            }

            if (result.Count == MaxParts)
            {
                throw PlmErrors.CadTooManyParts(MaxParts);
            }

            var name = Trimmed(part.Name, 200) ?? code;
            result.Add(part with
            {
                ItemCode = code,
                Name = name,
                Uom = Trimmed(part.Uom, 20)?.ToUpperInvariant() ?? "PCS",
                Quantity = Amount(part.Quantity),
                UnitCost = Amount(part.UnitCost),
                Level = Math.Clamp(part.Level, 1, 25),
                ParentCode = Trimmed(part.ParentCode, MaxCode),
                DrawingNumber = Trimmed(part.DrawingNumber, 80),
            });
        }

        return result.Count > 0 ? result : throw PlmErrors.CadNoValidParts();
    }

    private static decimal Amount(decimal value) => MasterDataRules.Round(Math.Clamp(value, 0m, MasterDataRules.MaxAmount));

    private static string? Trimmed(string? value, int length)
    {
        var text = value?.Trim();
        return string.IsNullOrEmpty(text) ? null : text[..Math.Min(text.Length, length)];
    }
}
