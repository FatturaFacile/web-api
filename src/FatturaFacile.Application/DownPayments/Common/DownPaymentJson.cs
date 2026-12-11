// <copyright file="DownPaymentJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.DownPayments;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// Reads and writes the JSON columns of the down payments tables (the net per VAT rate of a chain, the supply of a contract, the split
/// of an installment), in the shape of the Laravel columns.
/// </summary>
public static class DownPaymentJson
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Writes the net per VAT rate as a JSON object keyed by the rate ("22.00": 1000.00).</summary>
    /// <param name="bases">The bases.</param>
    /// <returns>The JSON.</returns>
    public static string WriteBases(IReadOnlyList<VatBase> bases)
    {
        ArgumentNullException.ThrowIfNull(bases);
        return JsonSerializer.Serialize(bases.ToDictionary(b => b.Rate.ToString("0.00", CultureInfo.InvariantCulture), b => b.Net, StringComparer.Ordinal), Options);
    }

    /// <summary>Reads the net per VAT rate of a chain.</summary>
    /// <param name="chain">The chain.</param>
    /// <returns>The bases, by rate.</returns>
    public static IReadOnlyList<VatBase> ReadBases(DownPaymentChain chain)
    {
        ArgumentNullException.ThrowIfNull(chain);
        if (string.IsNullOrEmpty(chain.VatBasesJson))
        {
            return [];
        }

        var map = JsonSerializer.Deserialize<Dictionary<string, decimal>>(chain.VatBasesJson, Options);
        return map is null ? [] : [.. map.Select(pair => new VatBase(decimal.Parse(pair.Key, CultureInfo.InvariantCulture), pair.Value)).OrderBy(b => b.Rate)];
    }

    /// <summary>Writes the supply of a contract.</summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The JSON.</returns>
    public static string WriteSupply(IReadOnlyList<SupplyLine> lines) => JsonSerializer.Serialize(lines, Options);

    /// <summary>Reads the supply of a contract chain.</summary>
    /// <param name="chain">The chain.</param>
    /// <returns>The lines, empty when the chain has none.</returns>
    public static IReadOnlyList<SupplyLine> ReadSupply(DownPaymentChain chain)
    {
        ArgumentNullException.ThrowIfNull(chain);
        return string.IsNullOrEmpty(chain.SupplyLinesJson) ? [] : JsonSerializer.Deserialize<List<SupplyLine>>(chain.SupplyLinesJson, Options) ?? [];
    }

    /// <summary>Writes the split of an installment over the VAT rates.</summary>
    /// <param name="slices">The slices.</param>
    /// <returns>The JSON.</returns>
    public static string WriteSlices(IReadOnlyList<VatSlice> slices) => JsonSerializer.Serialize(slices, Options);

    /// <summary>Reads the split of an installment over the VAT rates.</summary>
    /// <param name="json">The JSON column.</param>
    /// <returns>The slices, empty when there are none.</returns>
    public static IReadOnlyList<VatSlice> ReadSlices(string? json) =>
        string.IsNullOrEmpty(json) ? [] : JsonSerializer.Deserialize<List<VatSlice>>(json, Options) ?? [];
}
