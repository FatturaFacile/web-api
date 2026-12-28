// <copyright file="SwissVatTaxCodeSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SwissVat;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The shared Swiss VAT tax codes (Laravel "SwissVatSeeder"): the rates in force from 2024 and the historical 2018-2023 rates, as
/// global rows. Only a missing code is added; a row that exists, deleted or not, is left as it is.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class SwissVatTaxCodeSeeder(ApplicationDbContext context) : IDataSeeder
{
    private const string Standard = "standard";
    private const string Reduced = "reduced";
    private const string Accommodation = "accommodation";
    private const string ZeroExempt = "zero_exempt";
    private const string Bezugsteuer = "bezugsteuer";
    private const string NoExemption = "none";
    private const string ExemptWithDeduction = "exempt_with_deduction";

    private static readonly DateOnly CurrentFrom = new(2024, 1, 1);
    private static readonly DateOnly HistoricalFrom = new(2018, 1, 1);
    private static readonly DateOnly HistoricalTo = new(2023, 12, 31);

    private static readonly (string Code, SwissVatTaxCodeValues Values)[] Definitions =
    [
        ("CH_STD_81", new("Standard MWST / IVA / TVA 8.1%", "Normal rate from 01.01.2024 (Art. 25(1) LIVA) - Box 303", Standard, NoExemption, 8.10m, "303", IsBezugsteuer: false, IsInputTaxDeductible: true, SssSectorCode: null, CurrentFrom, EffectiveTo: null, IsActive: true)),
        ("CH_RED_26", new("Reduced MWST / IVA / TVA 2.6%", "Essential goods, food, books, medicine from 01.01.2024 (Art. 25(2) LIVA) - Box 313", Reduced, NoExemption, 2.60m, "313", IsBezugsteuer: false, IsInputTaxDeductible: true, SssSectorCode: null, CurrentFrom, EffectiveTo: null, IsActive: true)),
        ("CH_ACC_38", new("Accommodation MWST / IVA / TVA 3.8%", "Special accommodation rate from 01.01.2024 (Art. 25(4) LIVA) - Box 343", Accommodation, NoExemption, 3.80m, "343", IsBezugsteuer: false, IsInputTaxDeductible: true, SssSectorCode: null, CurrentFrom, EffectiveTo: null, IsActive: true)),
        ("CH_EXP_WITH_DED_0", new("Exempt with Input Tax Deduction 0.0% (Art. 23 LIVA)", "Exports & tax-exempt supplies with right to input tax deduction - Box 220", ZeroExempt, ExemptWithDeduction, 0.00m, "220", IsBezugsteuer: false, IsInputTaxDeductible: true, SssSectorCode: null, HistoricalFrom, EffectiveTo: null, IsActive: true)),
        ("CH_EXP_ABROAD_0", new("Place of Supply Abroad 0.0% (Box 221)", "Supplies performed outside Switzerland with input tax deduction - Box 221", ZeroExempt, ExemptWithDeduction, 0.00m, "221", IsBezugsteuer: false, IsInputTaxDeductible: true, SssSectorCode: null, HistoricalFrom, EffectiveTo: null, IsActive: true)),
        ("CH_EXEMPT_NO_DED_0", new("Exempt without Input Tax Deduction 0.0% (Art. 21 LIVA)", "Healthcare, education, insurance, real estate exempt without credit - Box 230", ZeroExempt, "exempt_without_deduction", 0.00m, "230", IsBezugsteuer: false, IsInputTaxDeductible: false, SssSectorCode: null, HistoricalFrom, EffectiveTo: null, IsActive: true)),
        ("CH_OUT_OF_SCOPE_900", new("Out of Scope / Subsidies 0.0% (Art. 18(2) LIVA)", "Subsidies and non-remuneration flows - Box 900", ZeroExempt, "out_of_scope", 0.00m, "900", IsBezugsteuer: false, IsInputTaxDeductible: false, SssSectorCode: null, HistoricalFrom, EffectiveTo: null, IsActive: true)),
        ("CH_BEZUG_81", new("Bezugsteuer Foreign Services 8.1% (Art. 45 LIVA)", "Reverse-charge acquisition tax on foreign services from 01.01.2024 - Box 383", Bezugsteuer, NoExemption, 8.10m, "383", IsBezugsteuer: true, IsInputTaxDeductible: true, SssSectorCode: null, CurrentFrom, EffectiveTo: null, IsActive: true)),
        ("CH_STD_77", new("Standard MWST 7.7% (2018-2023)", "Historical normal rate 2018-2023 - Box 302", Standard, NoExemption, 7.70m, "302", IsBezugsteuer: false, IsInputTaxDeductible: true, SssSectorCode: null, HistoricalFrom, HistoricalTo, IsActive: true)),
        ("CH_RED_25", new("Reduced MWST 2.5% (2018-2023)", "Historical reduced rate 2018-2023 - Box 312", Reduced, NoExemption, 2.50m, "312", IsBezugsteuer: false, IsInputTaxDeductible: true, SssSectorCode: null, HistoricalFrom, HistoricalTo, IsActive: true)),
        ("CH_ACC_37", new("Accommodation MWST 3.7% (2018-2023)", "Historical accommodation rate 2018-2023 - Box 342", Accommodation, NoExemption, 3.70m, "342", IsBezugsteuer: false, IsInputTaxDeductible: true, SssSectorCode: null, HistoricalFrom, HistoricalTo, IsActive: true)),
        ("CH_BEZUG_77", new("Bezugsteuer Foreign Services 7.7% (2018-2023)", "Historical acquisition tax 2018-2023 - Box 382", Bezugsteuer, NoExemption, 7.70m, "382", IsBezugsteuer: true, IsInputTaxDeductible: true, SssSectorCode: null, HistoricalFrom, HistoricalTo, IsActive: true)),
    ];

    /// <inheritdoc/>
    public int Order => 93;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<SwissVatTaxCode>()
            .IgnoreQueryFilters()
            .Where(c => c.TenantId == null)
            .Select(c => c.Code)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var (code, values) in Definitions)
        {
            if (existing.Contains(code, StringComparer.Ordinal))
            {
                continue;
            }

            var row = new SwissVatTaxCode(code);
            row.Revise(values);
            _ = context.Set<SwissVatTaxCode>().Add(row);
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
