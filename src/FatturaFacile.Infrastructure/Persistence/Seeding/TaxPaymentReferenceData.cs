// <copyright file="TaxPaymentReferenceData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>The reference data of the tax payment compliance module (Laravel "TaxPaymentReferenceData").</summary>
public static class TaxPaymentReferenceData
{
    /// <summary>Gets the codici tributo of the Modello F24 with their compilation rules.</summary>
    /// <returns>The codes.</returns>
    public static IReadOnlyList<TaxPaymentCodeRow> TaxCodes() =>
    [
        new("1001", "erario", "ritenute", "MAD", "8906"),
        new("1002", "erario", "ritenute", "MAD", "8906"),
        new("1038", "erario", "ritenute", "MAD", "8906"),
        new("1039", "erario", "ritenute", "MAD", "8906"),
        new("1040", "erario", "ritenute", "MAD", "8906"),
        new("6001", "erario", "iva", "MAD", "8904", "1991"),
        new("6002", "erario", "iva", "MAD", "8904", "1991"),
        new("6003", "erario", "iva", "MAD", "8904", "1991"),
        new("6004", "erario", "iva", "MAD", "8904", "1991"),
        new("6005", "erario", "iva", "MAD", "8904", "1991"),
        new("6006", "erario", "iva", "MAD", "8904", "1991"),
        new("6007", "erario", "iva", "MAD", "8904", "1991"),
        new("6008", "erario", "iva", "MAD", "8904", "1991"),
        new("6009", "erario", "iva", "MAD", "8904", "1991"),
        new("6010", "erario", "iva", "MAD", "8904", "1991"),
        new("6011", "erario", "iva", "MAD", "8904", "1991"),
        new("6012", "erario", "iva", "MAD", "8904", "1991"),
        new("6013", "erario", "iva", "AD", "8904", "1991"),
        new("6031", "erario", "iva", "AD", "8904", "1991"),
        new("6032", "erario", "iva", "AD", "8904", "1991"),
        new("6033", "erario", "iva", "AD", "8904", "1991"),
        new("6034", "erario", "iva", "AD", "8904", "1991"),
        new("6099", "erario", "iva", "ADC", "8904", "1991"),
        new("6036", "erario", "iva", "MAC"),
        new("4001", "erario", "irpef", "ADC", "8901", "1989"),
        new("4033", "erario", "irpef", "ADC", "8901", "1989"),
        new("4034", "erario", "irpef", "ADC", "8901", "1989"),
        new("2001", "erario", "ires", "ADC", "8918", "1990"),
        new("2002", "erario", "ires", "ADC", "8918", "1990"),
        new("2003", "erario", "ires", "ADC", "8918", "1990"),
        new("3800", "erario", "irap", "ADC", "8907", "1993"),
        new("3812", "erario", "irap", "ADC", "8907", "1993"),
        new("3813", "erario", "irap", "ADC", "8907", "1993"),
        new("6857", "erario", "credit", "AC"),
        new("3801", "regioni", "add_reg", "RAED", "8902", "1994"),
        new("3802", "regioni", "add_reg", "RAED", "8902", "1994"),
        new("3843", "imu_local", "add_com", "RAED", "8926", "1998"),
        new("3848", "imu_local", "add_com", "RAED", "8926", "1998"),
        new("3844", "imu_local", "add_com", "RAED", "8926", "1998"),
        new("3912", "imu_local", "local", "RAED", "3912", "3912"),
        new("3914", "imu_local", "local", "RAED", "3914", "3914"),
        new("3916", "imu_local", "local", "RAED", "3916", "3916"),
        new("3918", "imu_local", "local", "RAED", "3918", "3918"),
        new("3925", "imu_local", "local", "RAED", "3925", "3925"),
        new("3930", "imu_local", "local", "RAED", "3930", "3930"),
        new("DM10", "inps", "inps", "MAEXD"),
        new("C10", "inps", "inps", "MAEXD"),
        new("PXX", "inps", "inps", "MAEXD"),
        new("P", "inail", "inail", "AEXD"),
        new("8901", "erario", "ravvedimento", "D"),
        new("8902", "regioni", "ravvedimento", "D"),
        new("8904", "erario", "ravvedimento", "D"),
        new("8906", "erario", "ravvedimento", "D"),
        new("8907", "erario", "ravvedimento", "D"),
        new("8911", "erario", "ravvedimento", "D"),
        new("8918", "erario", "ravvedimento", "D"),
        new("8926", "imu_local", "ravvedimento", "D"),
        new("1989", "erario", "ravvedimento", "D"),
        new("1990", "erario", "ravvedimento", "D"),
        new("1991", "erario", "ravvedimento", "D"),
        new("1992", "erario", "ravvedimento", "D"),
        new("1993", "erario", "ravvedimento", "D"),
        new("1994", "regioni", "ravvedimento", "D"),
        new("1998", "imu_local", "ravvedimento", "D"),
    ];

    /// <summary>Gets the statutory legal interest rates (Art. 1284 c.c.) by decree of the Ministry of Economy and Finance.</summary>
    /// <returns>The rates.</returns>
    public static IReadOnlyList<(DateOnly From, DateOnly? To, decimal Percent, string Reference)> LegalInterestRates() =>
    [
        (new DateOnly(2015, 1, 1), new DateOnly(2015, 12, 31), 0.5m, "Art. 1284 c.c. — DM 11/12/2014"),
        (new DateOnly(2016, 1, 1), new DateOnly(2016, 12, 31), 0.2m, "Art. 1284 c.c. — DM 11/12/2015"),
        (new DateOnly(2017, 1, 1), new DateOnly(2017, 12, 31), 0.1m, "Art. 1284 c.c. — DM 07/12/2016"),
        (new DateOnly(2018, 1, 1), new DateOnly(2018, 12, 31), 0.3m, "Art. 1284 c.c. — DM 13/12/2017"),
        (new DateOnly(2019, 1, 1), new DateOnly(2019, 12, 31), 0.8m, "Art. 1284 c.c. — DM 12/12/2018"),
        (new DateOnly(2020, 1, 1), new DateOnly(2020, 12, 31), 0.05m, "Art. 1284 c.c. — DM 12/12/2019"),
        (new DateOnly(2021, 1, 1), new DateOnly(2021, 12, 31), 0.01m, "Art. 1284 c.c. — DM 11/12/2020"),
        (new DateOnly(2022, 1, 1), new DateOnly(2022, 12, 31), 1.25m, "Art. 1284 c.c. — DM 13/12/2021"),
        (new DateOnly(2023, 1, 1), new DateOnly(2023, 12, 31), 5.0m, "Art. 1284 c.c. — DM 13/12/2022"),
        (new DateOnly(2024, 1, 1), new DateOnly(2024, 12, 31), 2.5m, "Art. 1284 c.c. — DM 29/11/2023"),
        (new DateOnly(2025, 1, 1), new DateOnly(2025, 12, 31), 2.0m, "Art. 1284 c.c. — DM 10/12/2024"),
        (new DateOnly(2026, 1, 1), null, 1.6m, "Art. 1284 c.c. — DM 2025"),
    ];

    /// <summary>Gets the ravvedimento operoso bands of both sanction regimes (Art. 13 D.Lgs. 472/1997 before and after D.Lgs. 87/2024).</summary>
    /// <returns>The bands.</returns>
    public static IReadOnlyList<TaxRavvedimentoTierRule> RavvedimentoTiers() =>
    [
        Tier("legacy_472_1997", from: null, new DateOnly(2024, 8, 31), 30m, "Art. 13 D.Lgs. 472/1997 (violations until 31/08/2024)", ("sprint", "sprint_within_14_days", 1, 14, 0.1m, null)),
        Tier("legacy_472_1997", from: null, new DateOnly(2024, 8, 31), 30m, "Art. 13 D.Lgs. 472/1997 (violations until 31/08/2024)", ("breve", "breve_15_30_days", 15, 30, null, 1.5m)),
        Tier("legacy_472_1997", from: null, new DateOnly(2024, 8, 31), 30m, "Art. 13 D.Lgs. 472/1997 (violations until 31/08/2024)", ("intermedio", "intermedio_31_90_days", 31, 90, null, 1.6667m)),
        Tier("legacy_472_1997", from: null, new DateOnly(2024, 8, 31), 30m, "Art. 13 D.Lgs. 472/1997 (violations until 31/08/2024)", ("lungo", "lungo_within_1_year", 91, 365, null, 3.75m)),
        Tier("legacy_472_1997", from: null, new DateOnly(2024, 8, 31), 30m, "Art. 13 D.Lgs. 472/1997 (violations until 31/08/2024)", ("lunghissimo_2y", "lunghissimo_over_1_year", 366, 730, null, 4.2857m)),
        Tier("legacy_472_1997", from: null, new DateOnly(2024, 8, 31), 30m, "Art. 13 D.Lgs. 472/1997 (violations until 31/08/2024)", ("lunghissimo_over_2y", "lunghissimo_over_1_year", 731, null, null, 5.0m)),
        Tier("dlgs_87_2024", new DateOnly(2024, 9, 1), to: null, 25m, "Art. 13 D.Lgs. 472/1997 as amended by D.Lgs. 87/2024 (violations from 01/09/2024)", ("sprint", "sprint_within_14_days", 1, 14, 0.0833m, null)),
        Tier("dlgs_87_2024", new DateOnly(2024, 9, 1), to: null, 25m, "Art. 13 D.Lgs. 472/1997 as amended by D.Lgs. 87/2024 (violations from 01/09/2024)", ("breve", "breve_15_30_days", 15, 30, null, 1.25m)),
        Tier("dlgs_87_2024", new DateOnly(2024, 9, 1), to: null, 25m, "Art. 13 D.Lgs. 472/1997 as amended by D.Lgs. 87/2024 (violations from 01/09/2024)", ("intermedio", "intermedio_31_90_days", 31, 90, null, 1.3889m)),
        Tier("dlgs_87_2024", new DateOnly(2024, 9, 1), to: null, 25m, "Art. 13 D.Lgs. 472/1997 as amended by D.Lgs. 87/2024 (violations from 01/09/2024)", ("lungo", "lungo_within_1_year", 91, 365, null, 3.125m)),
        Tier("dlgs_87_2024", new DateOnly(2024, 9, 1), to: null, 25m, "Art. 13 D.Lgs. 472/1997 as amended by D.Lgs. 87/2024 (violations from 01/09/2024)", ("lunghissimo_2y", "lunghissimo_over_1_year", 366, 730, null, 3.5714m)),
        Tier("dlgs_87_2024", new DateOnly(2024, 9, 1), to: null, 25m, "Art. 13 D.Lgs. 472/1997 as amended by D.Lgs. 87/2024 (violations from 01/09/2024)", ("lunghissimo_over_2y", "lunghissimo_over_1_year", 731, null, null, 4.1667m)),
    ];

    /// <summary>Gets the due dates, interest rates and estimate rates of the Swiss authorities.</summary>
    /// <returns>The rules.</returns>
    public static IReadOnlyList<TaxSwissAuthorityRule> SwissRules() =>
    [
        Swiss(TaxSwissAuthorityLevels.FederalDirectTax, canton: null, vatMethod: null, "+1:03-31", (0.25m, 3.0m, 360), (8.5m, 0m)),
        Swiss(TaxSwissAuthorityLevels.WithholdingTax, canton: null, vatMethod: null, "+1:01-30", (0m, 5.0m, 365), (0m, 0m)),
        Swiss(TaxSwissAuthorityLevels.EstvMwSt, canton: null, TaxpayerSwissVatMethods.EffectiveQuarterly, "+0:05-31,+0:08-31,+0:11-30,+1:02-28", (0.25m, 4.0m, 365), (0m, 0m)),
        Swiss(TaxSwissAuthorityLevels.EstvMwSt, canton: null, TaxpayerSwissVatMethods.SaldoNetTaxRateSemiAnnual, "+0:08-31,+1:02-28", (0.25m, 4.0m, 365), (0m, 0m)),
        Swiss(TaxSwissAuthorityLevels.CantonalAndMunicipalTax, "TI", vatMethod: null, "+0:06-30,+0:12-31", (0.5m, 3.0m, 365), (9.0m, 1.5m)),
        Swiss(TaxSwissAuthorityLevels.CantonalAndMunicipalTax, "ZH", vatMethod: null, "+0:06-30,+0:12-31", (0.5m, 3.0m, 365), (8.0m, 0.75m)),
        Swiss(TaxSwissAuthorityLevels.CantonalAndMunicipalTax, "GE", vatMethod: null, "+0:06-30,+0:12-31", (0.25m, 3.0m, 365), (10.0m, 1.0m)),
        Swiss(TaxSwissAuthorityLevels.CantonalAndMunicipalTax, "VD", vatMethod: null, "+0:06-30,+0:12-31", (0.25m, 3.5m, 365), (9.5m, 1.0m)),
        Swiss(TaxSwissAuthorityLevels.CantonalAndMunicipalTax, "ZG", vatMethod: null, "+0:06-30,+0:12-31", (0.25m, 3.0m, 365), (3.0m, 0.5m)),
        Swiss(TaxSwissAuthorityLevels.CantonalAndMunicipalTax, "BS", vatMethod: null, "+0:06-30,+0:12-31", (0.25m, 3.0m, 365), (6.5m, 0.5m)),
        Swiss(TaxSwissAuthorityLevels.CantonalAndMunicipalTax, "BE", vatMethod: null, "+0:06-30,+0:12-31", (0.25m, 3.0m, 365), (10.0m, 1.2m)),
        Swiss(TaxSwissAuthorityLevels.CantonalAndMunicipalTax, "LU", vatMethod: null, "+0:06-30,+0:12-31", (0.25m, 3.0m, 365), (3.5m, 0.75m)),
        Swiss(TaxSwissAuthorityLevels.CantonalAndMunicipalTax, "SG", vatMethod: null, "+0:06-30,+0:12-31", (0.25m, 3.0m, 365), (6.0m, 0.75m)),
        Swiss(TaxSwissAuthorityLevels.CantonalAndMunicipalTax, "AG", vatMethod: null, "+0:06-30,+0:12-31", (0.25m, 3.0m, 365), (6.5m, 0.8m)),
    ];

    private static TaxRavvedimentoTierRule Tier(
        string regime,
        DateOnly? from,
        DateOnly? to,
        decimal basePercent,
        string reference,
        (string Code, string Tier, int MinDays, int? MaxDays, decimal? PerDay, decimal? Fixed) band) => new()
        {
            Regime = regime,
            ViolationFrom = from,
            ViolationTo = to,
            BaseSanctionPercent = basePercent,
            LegalReference = reference,
            Code = band.Code,
            Tier = band.Tier,
            MinDays = band.MinDays,
            MaxDays = band.MaxDays,
            PercentPerDay = band.PerDay,
            FixedPercent = band.Fixed,
        };

    private static TaxSwissAuthorityRule Swiss(
        string level,
        string? canton,
        string? vatMethod,
        string dueDates,
        (decimal Remunerative, decimal Late, int DayBasis) interest,
        (decimal Profit, decimal Capital) estimate) => new()
        {
            AuthorityLevel = level,
            CantonCode = canton,
            VatMethod = vatMethod,
            TaxYearFrom = 2020,
            DueDates = dueDates,
            RemunerativeRate = interest.Remunerative,
            DefaultRate = interest.Late,
            DayBasis = interest.DayBasis,
            ProfitTaxRate = estimate.Profit,
            CapitalTaxPermille = estimate.Capital,
        };
}
