// <copyright file="SupplierIntegrationDetector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Sdi.Integration;

/// <summary>
/// Decides which integration self-invoice a received invoice needs: TD16 domestic reverse charge (nature N6.x), TD17
/// services from abroad, TD18 intra-EU goods, TD19 goods of a non-EU supplier already in Italy.
/// </summary>
public static class SupplierIntegrationDetector
{
    private const string Italy = "IT";

    private static readonly string[] EuropeanUnion =
        ["AT", "BE", "BG", "HR", "CY", "CZ", "DK", "EE", "FI", "FR", "DE", "GR", "HU", "IE", "IT", "LV", "LT", "LU", "MT", "NL", "PL", "PT", "RO", "SK", "SI", "ES", "SE"];

    /// <summary>
    /// Finds the document type.
    /// </summary>
    /// <param name="supplierCountry">The country of the supplier, Italy when unknown.</param>
    /// <param name="lines">The lines of the received invoice.</param>
    /// <param name="supplyKind">"goods" or "services", needed for a foreign supplier.</param>
    /// <returns>The type, or <see langword="null"/> when none can be decided.</returns>
    public static string? Detect(string? supplierCountry, IReadOnlyList<PassiveInvoiceLine> lines, string? supplyKind)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var country = Normalize(supplierCountry);
        var goods = EuropeanUnion.Contains(country, StringComparer.Ordinal) ? "TD18" : "TD19";
        var abroad = supplyKind switch
        {
            "services" => "TD17",
            "goods" => goods,
            _ => null,
        };
        var domestic = IsReverseCharge(lines) ? "TD16" : null;
        return string.Equals(country, Italy, StringComparison.Ordinal) ? domestic : abroad;
    }

    /// <summary>
    /// Tells whether an integration could be due: a foreign supplier or a reverse-charge nature.
    /// </summary>
    /// <param name="supplierCountry">The country of the supplier.</param>
    /// <param name="lines">The lines of the received invoice.</param>
    /// <returns><see langword="true"/> for a candidate.</returns>
    public static bool IsCandidate(string? supplierCountry, IReadOnlyList<PassiveInvoiceLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return !string.Equals(Normalize(supplierCountry), Italy, StringComparison.Ordinal) || IsReverseCharge(lines);
    }

    private static string Normalize(string? country) => string.IsNullOrWhiteSpace(country) ? Italy : country.ToUpperInvariant();

    private static bool IsReverseCharge(IReadOnlyList<PassiveInvoiceLine> lines) =>
        lines.Any(l => l.VatNature?.StartsWith("N6", StringComparison.Ordinal) == true);
}
