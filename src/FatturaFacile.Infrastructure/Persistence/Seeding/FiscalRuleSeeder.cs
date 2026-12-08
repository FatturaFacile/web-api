// <copyright file="FiscalRuleSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalEngine;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the shared statutory rows of the fiscal engine (Laravel "FiscalRulesReferenceSeeder"). A row is found by country, kind,
/// code and start date and refreshed; company rows are never touched.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class FiscalRuleSeeder(ApplicationDbContext context) : IDataSeeder
{
    private static readonly DateOnly SwissEpoch2011 = new(2011, 1, 1);
    private static readonly DateOnly SwissEpoch2018 = new(2018, 1, 1);
    private static readonly DateOnly SwissEpoch2024 = new(2024, 1, 1);

    /// <inheritdoc/>
    public int Order => 60;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<FiscalRule>()
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == null && r.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var row in Definitions())
        {
            var rule = existing.Find(r => string.Equals(r.Country, row.Country, StringComparison.Ordinal)
                && string.Equals(r.RuleType, row.Type, StringComparison.Ordinal)
                && string.Equals(r.Code, row.Code, StringComparison.Ordinal)
                && r.ValidFrom == row.From);
            if (rule is null)
            {
                rule = new FiscalRule(row.Country, row.Type, row.Code);
                _ = context.Set<FiscalRule>().Add(rule);
            }

            rule.SetValue(row.Value, row.Json);
            rule.SetPeriod(row.From, row.To, isActive: true);
            rule.Annotate(row.Reference, notes: null);
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static IEnumerable<(string Country, string Type, string Code, DateOnly From, DateOnly? To, decimal? Value, string? Json, string Reference)> Definitions() =>
    [
        .. SwissRates(SwissEpoch2011, SwissEpoch2018.AddDays(-1), 8.0m, 2.5m, 3.8m, "MWSTG (AS 2009 5203), Steuersatz 8.0 / 2.5 / 3.8 bis 31.12.2017"),
        .. SwissRates(SwissEpoch2018, SwissEpoch2024.AddDays(-1), 7.7m, 2.5m, 3.7m, "Art. 25 MWSTG, Steuersatz 7.7 / 2.5 / 3.7 vom 01.01.2018 bis 31.12.2023"),
        .. SwissRates(SwissEpoch2024, to: null, 8.1m, 2.6m, 3.8m, "Art. 25 MWSTG (AHV 21), Steuersatz 8.1 / 2.6 / 3.8 ab 01.01.2024"),
        .. SwissBoxes(SwissEpoch2011, SwissEpoch2018.AddDays(-1), ["301", "311", "341", "381", "321", "331"]),
        .. SwissBoxes(SwissEpoch2018, SwissEpoch2024.AddDays(-1), ["302", "312", "342", "382", "322", "332"]),
        .. SwissBoxes(SwissEpoch2024, to: null, ["303", "313", "343", "383", "323", "333"]),
        ItalianRate("standard", 22.0m),
        ItalianRate("reduced", 10.0m),
        ItalianRate("super_reduced", 5.0m),
        ItalianRate("minimum", 4.0m),
        ("IT", FiscalRuleTypes.StampDuty, "invoice_amount", new DateOnly(2014, 1, 1), null, 2.00m, null, "DPR 642/1972, tariffa parte I art. 13 c. 1: EUR 2,00 sulle fatture senza IVA"),
        ("IT", FiscalRuleTypes.StampDuty, "invoice_threshold", new DateOnly(2014, 1, 1), null, 77.47m, null, "DPR 642/1972, tariffa parte I art. 13 nota 2: dovuta oltre EUR 77,47 (esattamente 77,47 non e soggetto)"),
        ("IT", FiscalRuleTypes.WithholdingTax, "ritenuta_professionisti", new DateOnly(1998, 1, 1), null, 20.00m, null, "DPR 600/1973, art. 25: ritenuta d'acconto del 20% sui compensi di lavoro autonomo"),
        ("CH", FiscalRuleTypes.WithholdingTax, "verrechnungssteuer", new DateOnly(1976, 1, 1), null, 35.00m, null, "Art. 13 VStG: Verrechnungssteuer 35% auf Dividenden und anderen Kapitalertraegen"),
        ("CH", FiscalRuleTypes.Deadline, "verrechnungssteuer_declaration_days", new DateOnly(1976, 1, 1), null, 30m, null, "Art. 16 VStG: Deklaration und Zahlung innerhalb von 30 Tagen nach Faelligkeit der steuerbaren Leistung"),
        ("CH", FiscalRuleTypes.Deadline, "verrechnungssteuer_refund_years", new DateOnly(1976, 1, 1), null, 3m, null, "Art. 32 VStG: Rueckerstattungsanspruch erlischt drei Jahre nach Ende des Kalenderjahres der Faelligkeit der Leistung"),
    ];

    private static IEnumerable<(string Country, string Type, string Code, DateOnly From, DateOnly? To, decimal? Value, string? Json, string Reference)> SwissRates(
        DateOnly from, DateOnly? to, decimal standard, decimal reduced, decimal accommodation, string reference) =>
    [
        ("CH", FiscalRuleTypes.VatRate, "standard", from, to, standard, null, reference),
        ("CH", FiscalRuleTypes.VatRate, "reduced", from, to, reduced, null, reference),
        ("CH", FiscalRuleTypes.VatRate, "accommodation", from, to, accommodation, null, reference),
    ];

    private static IEnumerable<(string Country, string Type, string Code, DateOnly From, DateOnly? To, decimal? Value, string? Json, string Reference)> SwissBoxes(
        DateOnly from, DateOnly? to, string[] boxes) =>
        new[] { "standard", "reduced", "accommodation", "bezugsteuer", "sss1", "sss2" }.Select((code, index) => (
            "CH",
            FiscalRuleTypes.VatBox,
            code,
            from,
            to,
            (decimal?)null,
            (string?)$"{{\"box\":\"{boxes[index]}\"}}",
            "ESTV Formular 050 / 051 / 052 (Ziffern der MWST-Abrechnung)"));

    private static (string Country, string Type, string Code, DateOnly From, DateOnly? To, decimal? Value, string? Json, string Reference) ItalianRate(string code, decimal rate) =>
        ("IT", FiscalRuleTypes.VatRate, code, new DateOnly(2013, 10, 1), null, rate, null, "DPR 633/1972, art. 16 e tabelle A e B");
}
