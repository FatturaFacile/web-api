// <copyright file="VatTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the VAT settlement, VAT register and VAT code pack HTTP tests: a tenant with the VAT accounts, the VAT settings and the
/// fiscal periods of March and April 2026, and sales and purchases that carry their VAT data.
/// </summary>
public static class VatTestSupport
{
    /// <summary>
    /// The route of the VAT settlements.
    /// </summary>
    public const string TaxSettlementsRoot = Root + "/tax-settlements";

    /// <summary>
    /// The route of the annual VAT reconciliation.
    /// </summary>
    public const string VatAnnualReconciliationRoot = Root + "/vat-annual-reconciliation";

    /// <summary>
    /// The route of the VAT code packs.
    /// </summary>
    public const string VatCodePacksRoot = Root + "/vat-code-packs";

    /// <summary>
    /// The route of the VAT registers.
    /// </summary>
    public const string VatRegistersRoot = Root + "/vat-registers";

    /// <summary>
    /// Creates a tenant with its owner, the ledger accounts, the fiscal year 2026 with March and April, and the VAT settings.
    /// </summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="label">A label that keeps the data of a test apart.</param>
    /// <param name="configureSettings">Whether the VAT settings are saved.</param>
    /// <returns>The world; the caller disposes its client.</returns>
    public static Task<VatWorld> SeedVatWorldAsync(this ApiFactory factory, string label, bool configureSettings = true)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedVatWorldCoreAsync(factory, label, configureSettings);
    }

    /// <summary>
    /// Posts a sale through the API and stamps the VAT data on its output VAT line.
    /// </summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="world">The world.</param>
    /// <param name="date">The posting date.</param>
    /// <param name="net">The net amount.</param>
    /// <param name="rate">The VAT rate in percent.</param>
    /// <returns>The identifier of the journal.</returns>
    public static Task<string> PostSaleAsync(this ApiFactory factory, VatWorld world, string date, decimal net, decimal rate = 22m)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        var tax = Math.Round(net * rate / 100m, 4, MidpointRounding.AwayFromZero);
        return PostWithVatAsync(
            factory,
            world,
            date,
            "Sale",
            [
                new { account_id = world.Cash, debit_amount = net + tax },
                new { account_id = world.Revenue, credit_amount = net },
                new { account_id = world.OutputVat, credit_amount = tax },
            ],
            world.OutputVat,
            new VatStamp(net, tax, rate));
    }

    /// <summary>
    /// Posts a purchase through the API and stamps the VAT data on its input VAT line.
    /// </summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="world">The world.</param>
    /// <param name="date">The posting date.</param>
    /// <param name="net">The net amount.</param>
    /// <param name="rate">The VAT rate in percent.</param>
    /// <returns>The identifier of the journal.</returns>
    public static Task<string> PostPurchaseAsync(this ApiFactory factory, VatWorld world, string date, decimal net, decimal rate = 22m)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        var tax = Math.Round(net * rate / 100m, 4, MidpointRounding.AwayFromZero);
        return PostWithVatAsync(
            factory,
            world,
            date,
            "Purchase",
            [
                new { account_id = world.Expense, debit_amount = net },
                new { account_id = world.InputVat, debit_amount = tax },
                new { account_id = world.Bank, credit_amount = net + tax },
            ],
            world.InputVat,
            new VatStamp(net, tax, rate));
    }

    /// <summary>
    /// Calculates a monthly settlement of 2026 through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="month">The month.</param>
    /// <returns>The settlement.</returns>
    public static Task<JsonElement> CalculateMonthAsync(this HttpClient client, int month)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CalculateMonthCoreAsync(client, month);
    }

    /// <summary>
    /// Sets the country, the VAT number and the fiscal code of a tenant in the database.
    /// </summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <param name="country">The ISO country.</param>
    /// <param name="fiscalCode">The fiscal code.</param>
    /// <param name="vatNumber">The VAT number.</param>
    /// <returns>A task that completes when the tenant is saved.</returns>
    public static Task SetTenantAsync(this ApiFactory factory, Guid tenant, string country, string? fiscalCode, string? vatNumber)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<Tenant>().SingleAsync(t => t.Id == tenant);
            ctx.Entry(row).Property(nameof(Tenant.Country)).CurrentValue = country;
            row.SetFiscalIdentifiers(fiscalCode, vatNumber, null);
            return await ctx.SaveChangesAsync();
        });
    }

    private static async Task<JsonElement> CalculateMonthCoreAsync(HttpClient client, int month)
    {
        using var response = await client.PostAsJsonAsync(TaxSettlementsRoot + "/calculate", new { year = 2026, period = month });
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<VatWorld> SeedVatWorldCoreAsync(ApiFactory factory, string label, bool configureSettings)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var cash = await http.CreateAccountAsync("1100");
        var revenue = await http.CreateAccountAsync("4000", type: "revenue");
        var output = await http.CreateAccountAsync("2200", type: "liability");
        var input = await http.CreateAccountAsync("1170");
        var settlement = await http.CreateAccountAsync("2201", type: "liability");
        var interest = await http.CreateAccountAsync("6900", type: "expense");
        var bank = await http.CreateAccountAsync("1010");
        var expense = await http.CreateAccountAsync("6000", type: "expense");
        var year = await http.CreateFiscalYearAsync(2026);
        var march = await http.CreateFiscalPeriodAsync(year.Id(), 2026, 3);
        _ = await http.CreateFiscalPeriodAsync(year.Id(), 2026, 4);
        if (configureSettings)
        {
            using var saved = await http.PutAsJsonAsync(
                TaxSettingsRoot,
                new
                {
                    output_vat_account_ids = new[] { output.Id() },
                    input_vat_account_ids = new[] { input.Id() },
                    settlement_account_id = settlement.Id(),
                    interest_expense_account_id = interest.Id(),
                });
            Assert.Equal(System.Net.HttpStatusCode.OK, saved.StatusCode);
        }

        return new VatWorld(http, world, cash.Id(), revenue.Id(), output.Id(), input.Id(), settlement.Id(), interest.Id(), bank.Id(), expense.Id(), march.Id());
    }

    private static async Task<string> PostWithVatAsync(ApiFactory factory, VatWorld world, string date, string description, object[] lines, string vatAccount, VatStamp stamp)
    {
        using var response = await world.Client.PostAsJsonAsync(JournalsRoot, new { posting_date = date, description, lines });
        Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);
        var id = (await response.ReadJsonAsync()).GetProperty("data").Id();
        var entry = Guid.Parse(id, CultureInfo.InvariantCulture);
        var account = Guid.Parse(vatAccount, CultureInfo.InvariantCulture);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            foreach (var line in await ctx.Set<JournalLine>().IgnoreQueryFilters().Where(l => l.JournalEntryId == entry && l.AccountId == account).ToListAsync())
            {
                line.Vat(null, stamp.Base, stamp.Tax, stamp.Rate, "standard");
            }

            return await ctx.SaveChangesAsync();
        });
        return id;
    }

    private sealed record VatStamp(decimal Base, decimal Tax, decimal Rate);
}
