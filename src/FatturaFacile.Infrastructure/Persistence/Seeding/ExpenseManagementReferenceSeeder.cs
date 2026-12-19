// <copyright file="ExpenseManagementReferenceSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The shared reference data of expense management (Laravel "ExpenseManagementReferenceSeeder"): the expense categories, the
/// Italian and Swiss expense policies with their limits and a sample of the ACI and TCS cost-per-kilometre tables, as global rows.
/// A row that exists is refreshed, so a new release reaches every database; the limits and rates are reference values to be
/// checked against the current tables.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class ExpenseManagementReferenceSeeder(ApplicationDbContext context) : IDataSeeder
{
    private static readonly DateOnly CurrentFrom = new(2028, 1, 1);
    private static readonly DateOnly EarlierFrom = new(2024, 1, 1);
    private static readonly DateOnly EarlierTo = new(2027, 6, 30);
    private static readonly DateOnly LaterFrom = new(2027, 7, 1);
    private static readonly DateOnly LaterTo = new(2027, 12, 31);

    /// <inheritdoc/>
    public int Order => 83;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        await SeedCategoriesAsync(cancellationToken).ConfigureAwait(false);
        await SeedPoliciesAsync(cancellationToken).ConfigureAwait(false);
        await SeedVehicleRatesAsync(cancellationToken).ConfigureAwait(false);
        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task SeedCategoriesAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<ExpenseCategory>().IgnoreQueryFilters()
            .Where(c => c.TenantId == null && c.DeletedAt == null)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        (string Code, bool Meal, bool Lodging, bool Transport, bool Mileage, bool VatRecoverable, bool Receipt, string? Gl, string? Vat, decimal Rate, int Sort)[] definitions =
        [
            ("meals", true, false, false, false, true, true, "6420", "IVA22", 10m, 10),
            ("lodging", false, true, false, false, true, true, "6430", "IVA10", 10m, 20),
            ("local_transport", false, false, true, false, true, true, "6440", "IVA10", 10m, 30),
            ("fuel", false, false, false, false, true, true, "6450", "IVA22", 22m, 40),
            ("mileage", false, false, false, true, false, false, "6460", null, 0m, 50),
            ("tolls_parking", false, false, true, false, true, true, "6470", "IVA22", 22m, 60),
            ("supplies", false, false, false, false, true, true, "6480", "IVA22", 22m, 70),
            ("representation", false, false, false, false, false, true, "6490", "IVA22", 22m, 80),
            ("other", false, false, false, false, false, true, "6900", null, 0m, 90),
        ];
        foreach (var (code, meal, lodging, transport, mileage, vatRecoverable, receipt, gl, vat, rate, sort) in definitions)
        {
            var row = existing.Find(c => string.Equals(c.Code, code, StringComparison.Ordinal));
            if (row is null)
            {
                row = new ExpenseCategory { Code = code };
                _ = context.Set<ExpenseCategory>().Add(row);
            }

            row.IsMeal = meal;
            row.IsLodging = lodging;
            row.IsTransport = transport;
            row.IsMileage = mileage;
            row.VatRecoverable = vatRecoverable;
            row.RequiresReceipt = receipt;
            row.DefaultGlAccountCode = gl;
            row.DefaultVatCode = vat;
            row.DefaultVatRate = rate;
            row.SortOrder = sort;
            row.IsActive = true;
        }
    }

    private async Task SeedPoliciesAsync(CancellationToken cancellationToken)
    {
        var policies = await context.Set<ExpensePolicy>().IgnoreQueryFilters()
            .Where(p => p.TenantId == null && p.DeletedAt == null)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        var rules = await context.Set<ExpensePolicyRule>().IgnoreQueryFilters()
            .Where(r => r.TenantId == null && r.DeletedAt == null)
            .ToListAsync(cancellationToken).ConfigureAwait(false);

        var italy = Policy(policies, "IT_STANDARD", "Italy â€” standard expense policy", ExpenseJurisdictions.Italy, receiptThreshold: 0m, mileageRate: null, perDiemLimit: null);
        Rule(rules, italy, "meals", ExpensePolicyRuleTypes.MaxPerItem, 60m, ExpenseSeverities.Warning);
        Rule(rules, italy, "lodging", ExpensePolicyRuleTypes.MaxPerItem, 180m, ExpenseSeverities.Warning);
        Rule(rules, italy, "meals", ExpensePolicyRuleTypes.MaxPerDay, 90m, ExpenseSeverities.Warning);
        Rule(rules, italy, category: null, ExpensePolicyRuleTypes.MaxPerItem, 2000m, ExpenseSeverities.Blocking);

        var swiss = Policy(policies, "CH_STANDARD", "Switzerland â€” expense regulation (Spesenreglement)", ExpenseJurisdictions.Switzerland, receiptThreshold: 25m, mileageRate: 0.7m, perDiemLimit: 120m);
        Rule(rules, swiss, "meals", ExpensePolicyRuleTypes.MaxPerItem, 70m, ExpenseSeverities.Warning);
        Rule(rules, swiss, "lodging", ExpensePolicyRuleTypes.MaxPerItem, 220m, ExpenseSeverities.Warning);
        Rule(rules, swiss, "meals", ExpensePolicyRuleTypes.MaxPerDay, 100m, ExpenseSeverities.Warning);
        Rule(rules, swiss, category: null, ExpensePolicyRuleTypes.MaxPerItem, 2500m, ExpenseSeverities.Blocking);
    }

    private ExpensePolicy Policy(List<ExpensePolicy> existing, string code, string name, string jurisdiction, decimal receiptThreshold, decimal? mileageRate, decimal? perDiemLimit)
    {
        var row = existing.Find(p => string.Equals(p.Code, code, StringComparison.Ordinal));
        if (row is null)
        {
            row = new ExpensePolicy { Code = code };
            existing.Add(row);
            _ = context.Set<ExpensePolicy>().Add(row);
        }

        row.Name = name;
        row.Jurisdiction = jurisdiction;
        row.IsActive = true;
        row.DuplicateDetection = true;
        row.BlockNonTraceable = false;
        row.ReceiptThreshold = receiptThreshold;
        row.MileageRatePerKm = mileageRate;
        row.PerDiemDailyLimit = perDiemLimit;
        row.MaxAgeDays = 90;
        return row;
    }

    private void Rule(List<ExpensePolicyRule> existing, ExpensePolicy policy, string? category, string type, decimal limit, string severity)
    {
        var row = existing.Find(r => r.PolicyId == policy.Id
            && string.Equals(r.CategoryCode, category, StringComparison.Ordinal)
            && string.Equals(r.RuleType, type, StringComparison.Ordinal));
        if (row is null)
        {
            row = new ExpensePolicyRule { PolicyId = policy.Id, CategoryCode = category, RuleType = type };
            existing.Add(row);
            _ = context.Set<ExpensePolicyRule>().Add(row);
        }

        row.LimitAmount = limit;
        row.Severity = severity;
    }

    private async Task SeedVehicleRatesAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<ExpenseAciVehicleRate>().IgnoreQueryFilters()
            .Where(r => r.TenantId == null && r.DeletedAt == null)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        (string Code, string Model, string Fuel, string Class, decimal Low, decimal High)[] aci =
        [
            ("FIAT-PANDA-HYBRID", "Fiat Panda 1.0 Hybrid", "hybrid", "city", 0.3962m, 0.3105m),
            ("VW-GOLF-TDI", "Volkswagen Golf 2.0 TDI", "diesel", "compact", 0.5481m, 0.4297m),
            ("TOYOTA-COROLLA-HYBRID", "Toyota Corolla 1.8 Hybrid", "hybrid", "compact", 0.5127m, 0.4034m),
            ("TESLA-MODEL-3", "Tesla Model 3", "electric", "executive", 0.4758m, 0.3811m),
        ];
        foreach (var (code, model, fuel, vehicleClass, low, high) in aci)
        {
            foreach (var (bracket, value) in new[] { (15000, low), (30000, high) })
            {
                var template = new RateSeed(ExpenseCalculationSources.ItAciTable, code, model, fuel, vehicleClass, bracket, "EUR");
                Apply(existing, template, CurrentFrom, validTo: null, value, "2028-H1");
                Apply(existing, template, EarlierFrom, EarlierTo, value - 0.01m, "2024-2027H1");
                Apply(existing, template, LaterFrom, LaterTo, value + 0.01m, "2027-H2");
            }
        }

        (string Code, string Model, string Class, decimal Value)[] tcs =
        [
            ("TCS-COMPACT", "TCS compact car (up to 1.6 l)", "compact", 0.68m),
            ("TCS-MIDSIZE", "TCS mid-size car", "midsize", 0.76m),
        ];
        foreach (var (code, model, vehicleClass, value) in tcs)
        {
            Apply(existing, new RateSeed(ExpenseCalculationSources.ChTcs, code, model, "petrol", vehicleClass, 15000, "CHF"), EarlierFrom, validTo: null, value, "2024");
        }
    }

    private void Apply(List<ExpenseAciVehicleRate> existing, RateSeed seed, DateOnly validFrom, DateOnly? validTo, decimal perKm, string period)
    {
        var row = existing.Find(r => string.Equals(r.Source, seed.Source, StringComparison.Ordinal)
            && string.Equals(r.VehicleCode, seed.Code, StringComparison.Ordinal)
            && r.AnnualKmBracket == seed.Bracket
            && r.ValidFrom == validFrom);
        if (row is null)
        {
            row = new ExpenseAciVehicleRate { Source = seed.Source, VehicleCode = seed.Code, AnnualKmBracket = seed.Bracket, ValidFrom = validFrom };
            existing.Add(row);
            _ = context.Set<ExpenseAciVehicleRate>().Add(row);
        }

        row.MakeModel = seed.Model;
        row.Fuel = seed.Fuel;
        row.VehicleClass = seed.Class;
        row.RatePerKm = perKm;
        row.Currency = seed.Currency;
        row.RatePeriod = period;
        row.ValidTo = validTo;
    }

    private sealed record RateSeed(string Source, string Code, string Model, string Fuel, string Class, int Bracket, string Currency);
}
