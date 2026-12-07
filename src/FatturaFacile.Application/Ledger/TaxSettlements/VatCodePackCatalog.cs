// <copyright file="VatCodePackCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// The VAT code packs the ledger ships (Laravel "VatCodeService::packs"): Italy, Germany, France, Spain and Switzerland, with their
/// standard, reduced and zero rates, the reverse charge and the Swiss ESTV boxes. No Laravel data was available: the packs are
/// designed from the countries the product serves.
/// </summary>
public static class VatCodePackCatalog
{
    /// <summary>
    /// Gets every pack.
    /// </summary>
    public static IReadOnlyList<VatCodePack> All { get; } =
    [
        new(
            "IT",
            "Italy",
            [
                new("IT-22", "Standard rate 22%", 22m),
                new("IT-10", "Reduced rate 10%", 10m),
                new("IT-5", "Reduced rate 5%", 5m),
                new("IT-4", "Super-reduced rate 4%", 4m),
                new("IT-N4", "Exempt operation (art. 10)", 0m, Nature: "N4"),
                new("IT-RC", "Reverse charge 22%", 22m, Nature: "N6.9", IsReverseCharge: true),
                new("IT-SP", "Split payment 22%", 22m, IsSplitPayment: true),
            ]),
        new(
            "DE",
            "Germany",
            [
                new("DE-19", "Standard rate 19%", 19m),
                new("DE-7", "Reduced rate 7%", 7m),
                new("DE-0", "Zero rate", 0m),
                new("DE-RC", "Reverse charge 19%", 19m, IsReverseCharge: true),
            ]),
        new(
            "FR",
            "France",
            [
                new("FR-20", "Standard rate 20%", 20m),
                new("FR-10", "Reduced rate 10%", 10m),
                new("FR-5_5", "Reduced rate 5.5%", 5.5m),
                new("FR-2_1", "Super-reduced rate 2.1%", 2.1m),
                new("FR-0", "Zero rate", 0m),
            ]),
        new(
            "ES",
            "Spain",
            [
                new("ES-21", "Standard rate 21%", 21m),
                new("ES-10", "Reduced rate 10%", 10m),
                new("ES-4", "Super-reduced rate 4%", 4m),
                new("ES-0", "Zero rate", 0m),
            ]),
        new(
            "CH",
            "Switzerland",
            [
                new("CH-8_1", "Standard rate 8.1%", 8.1m, EstvBox: "302"),
                new("CH-3_8", "Accommodation rate 3.8%", 3.8m, EstvBox: "342"),
                new("CH-2_6", "Reduced rate 2.6%", 2.6m, EstvBox: "312"),
                new("CH-0", "Exempt operation", 0m, EstvBox: "230"),
            ]),
    ];

    /// <summary>
    /// Finds the pack of a country.
    /// </summary>
    /// <param name="country">The ISO country code, in any case.</param>
    /// <returns>The pack, or <see langword="null"/> when the country has none.</returns>
    public static VatCodePack? Find(string? country) =>
        All.FirstOrDefault(p => string.Equals(p.Country, country?.Trim(), StringComparison.OrdinalIgnoreCase));
}
