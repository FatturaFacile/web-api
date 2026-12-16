// <copyright file="FxHedgingReferenceSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The global reference data of the FX hedging module (Laravel "FxHedgingReferenceDataSeeder"), idempotent: the baseline ECB / SNB spot rates
/// and forward curve of EUR/CHF, USD/CHF, GBP/CHF and EUR/USD, and the OIC 32 / Swiss GAAP FER 27 account templates of the posting roles. The
/// rates are reference values to be checked against the market feed of the day: a company overrides them with rows of its own, and a company
/// maps the roles to the accounts of its own chart (the suggested codes are only a guide).
/// </summary>
/// <param name="context">The database context.</param>
public sealed class FxHedgingReferenceSeeder(ApplicationDbContext context) : IDataSeeder
{
    private static readonly DateOnly BaselineDate = new(2026, 1, 2);

    private static readonly int[] Tenors = [30, 90, 180, 365];

    private static readonly (string Base, string Quote, string Source, decimal Spot)[] Pairs =
    [
        ("EUR", "CHF", FxRateSources.Snb, 0.93500000m),
        ("USD", "CHF", FxRateSources.Snb, 0.79500000m),
        ("GBP", "CHF", FxRateSources.Snb, 1.07500000m),
        ("EUR", "USD", FxRateSources.Ecb, 1.17600000m),
    ];

    private static readonly (int Year, string Currency, decimal Minimum, decimal Maximum)[] SafeHarbourLimits =
    [
        (2025, "CHF", 1.2500m, 3.5000m),
        (2025, "EUR", 3.2500m, 4.5000m),
        (2025, "USD", 4.5000m, 6.0000m),
        (2026, "CHF", 0.7500m, 2.5000m),
        (2026, "EUR", 2.5000m, 3.7500m),
        (2026, "USD", 3.7500m, 5.2500m),
    ];

    /// <inheritdoc/>
    public int Order => 80;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        await SeedRatesAsync(cancellationToken).ConfigureAwait(false);
        await SeedTemplatesAsync(cancellationToken).ConfigureAwait(false);
        await SeedSafeHarbourAsync(cancellationToken).ConfigureAwait(false);
        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static decimal Outright(decimal spot, string baseCurrency, string quoteCurrency, int days)
    {
        var time = days / 365m;
        var quoteGrowth = 1m + (FxHedgingDefaults.InterestRate(quoteCurrency) / 100m * time);
        var baseGrowth = 1m + (FxHedgingDefaults.InterestRate(baseCurrency) / 100m * time);
        return Math.Round(spot * quoteGrowth / baseGrowth, 8, MidpointRounding.AwayFromZero);
    }

    private static IEnumerable<(string Jurisdiction, string Role, string Reference, string Code)> Templates()
    {
        yield return ("IT", "derivative_asset", "SP C.III.5 — strumenti finanziari derivati attivi", "1380");
        yield return ("IT", "derivative_liability", "SP B.3 — strumenti finanziari derivati passivi", "2480");
        yield return ("IT", "cash_flow_hedge_reserve", "SP A.VII — riserva per operazioni di copertura dei flussi finanziari attesi", "2180");
        yield return ("IT", "deferred_tax_liability", "SP B.2 — fondo imposte differite", "2470");
        yield return ("IT", "derivative_gain", "CE D.18.d — rivalutazioni di strumenti finanziari derivati", "4890");
        yield return ("IT", "derivative_loss", "CE D.19.d — svalutazioni di strumenti finanziari derivati", "6890");
        yield return ("IT", "hedged_item_adjustment", "Rettifica della voce coperta (OIC 32, copertura di fair value)", "1385");
        yield return ("IT", "realized_fx_result", "CE C.17-bis — utili e perdite su cambi", "6895");
        yield return ("IT", "bank_clearing", "SP C.IV.1 — depositi bancari", "1001");
        yield return ("IT", "interest_income_intercompany", "CE C.16.d — proventi finanziari da imprese del gruppo", "4810");
        yield return ("IT", "interest_expense_intercompany", "CE C.17 — interessi passivi verso imprese del gruppo", "6510");
        yield return ("IT", "withholding_tax_receivable", "SP C.II.5-bis — crediti tributari (ritenute subite)", "1340");
        yield return ("IT", "withholding_tax_payable", "SP D.12 — debiti tributari (ritenute operate)", "2640");
        yield return ("CH", "derivative_asset", "Positive Wiederbeschaffungswerte (Art. 960b OR)", "1180");
        yield return ("CH", "derivative_liability", "Negative Wiederbeschaffungswerte (Art. 960b OR)", "2380");
        yield return ("CH", "deferred_hedge_result", "Abgegrenztes Sicherungsergebnis (Swiss GAAP FER 27)", "1399");
        yield return ("CH", "deferred_tax_liability", "Latente Steuerverbindlichkeiten", "2600");
        yield return ("CH", "derivative_gain", "Finanzertrag (Art. 959b OR)", "6890");
        yield return ("CH", "derivative_loss", "Finanzaufwand (Art. 959b OR)", "6990");
        yield return ("CH", "hedged_item_adjustment", "Anpassung des Grundgeschäfts (Swiss GAAP FER 27)", "1185");
        yield return ("CH", "realized_fx_result", "Finanzergebnis aus Fremdwährungen (Art. 959b OR)", "6895");
        yield return ("CH", "bank_clearing", "Flüssige Mittel (Art. 959a OR)", "1020");
        yield return ("CH", "interest_income_intercompany", "Finanzertrag Konzerngesellschaften", "6850");
        yield return ("CH", "interest_expense_intercompany", "Finanzaufwand Konzerngesellschaften", "6950");
        yield return ("CH", "withholding_tax_receivable", "Guthaben Verrechnungssteuer", "1176");
        yield return ("CH", "withholding_tax_payable", "Verbindlichkeit Verrechnungssteuer", "2206");
    }

    private static IEnumerable<(int Year, string Currency, string Direction, string Category, decimal? Min, decimal? Max)> SafeHarbourRows()
    {
        foreach (var (year, currency, minimum, maximum) in SafeHarbourLimits)
        {
            yield return (year, currency, FxSafeHarbourDirections.AdvanceToRelated, FxFinancingCategories.Operational, minimum, null);
            yield return (year, currency, FxSafeHarbourDirections.LoanFromRelated, FxFinancingCategories.Operational, null, maximum);
        }

        yield return (2025, "CHF", FxSafeHarbourDirections.LoanFromRelated, FxFinancingCategories.RealEstate, null, 3.0000m);
        yield return (2026, "CHF", FxSafeHarbourDirections.LoanFromRelated, FxFinancingCategories.RealEstate, null, 2.2500m);
    }

    private async Task SeedSafeHarbourAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<FxSafeHarbourRate>()
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == null && r.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        foreach (var (year, currency, direction, category, minimum, maximum) in SafeHarbourRows())
        {
            var row = existing.Find(r => r.FiscalYear == year
                && string.Equals(r.Currency, currency, StringComparison.Ordinal)
                && string.Equals(r.Direction, direction, StringComparison.Ordinal)
                && string.Equals(r.Category, category, StringComparison.Ordinal));
            if (row is null)
            {
                row = new FxSafeHarbourRate { FiscalYear = year, Currency = currency, Direction = direction, Category = category };
                _ = context.Set<FxSafeHarbourRate>().Add(row);
            }

            row.MinLendingRate = minimum;
            row.MaxBorrowingRate = maximum;
            row.CircularReference = "ESTV circular on safe harbour interest rates " + year.ToString(System.Globalization.CultureInfo.InvariantCulture);
            row.Notes = "Reference value: verify against the circular of the year.";
        }
    }

    private async Task SeedRatesAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<FxMarketRate>()
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == null && r.DeletedAt == null && r.RateDate == BaselineDate)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        foreach (var (baseCurrency, quoteCurrency, source, spot) in Pairs)
        {
            Upsert(existing, baseCurrency, quoteCurrency, source, 0, spot, 0m);
            foreach (var days in Tenors)
            {
                var outright = Outright(spot, baseCurrency, quoteCurrency, days);
                Upsert(existing, baseCurrency, quoteCurrency, source, days, outright, outright - spot);
            }
        }
    }

    private void Upsert(List<FxMarketRate> existing, string baseCurrency, string quoteCurrency, string source, int tenor, decimal rate, decimal points)
    {
        var row = existing.Find(r => string.Equals(r.BaseCurrency, baseCurrency, StringComparison.Ordinal)
            && string.Equals(r.QuoteCurrency, quoteCurrency, StringComparison.Ordinal)
            && r.TenorDays == tenor
            && string.Equals(r.Source, source, StringComparison.Ordinal));
        if (row is null)
        {
            row = new FxMarketRate { RateDate = BaselineDate, BaseCurrency = baseCurrency, QuoteCurrency = quoteCurrency, TenorDays = tenor, Source = source };
            _ = context.Set<FxMarketRate>().Add(row);
        }

        row.Rate = rate;
        row.SwapPoints = points;
        row.IsManual = false;
    }

    private async Task SeedTemplatesAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<FxAccountTemplate>()
            .IgnoreQueryFilters()
            .Where(t => t.TenantId == null && t.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        foreach (var (jurisdiction, role, reference, code) in Templates())
        {
            var template = existing.Find(t => string.Equals(t.Jurisdiction, jurisdiction, StringComparison.Ordinal) && string.Equals(t.Role, role, StringComparison.Ordinal));
            if (template is null)
            {
                template = new FxAccountTemplate { Jurisdiction = jurisdiction, Role = role };
                _ = context.Set<FxAccountTemplate>().Add(template);
            }

            template.StatementReference = reference;
            template.SuggestedCode = code;
            template.LabelKey = "FXH.ACCOUNT_ROLE." + role;
        }
    }
}
