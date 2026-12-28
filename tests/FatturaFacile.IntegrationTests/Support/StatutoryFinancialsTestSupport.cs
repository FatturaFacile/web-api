// <copyright file="StatutoryFinancialsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

internal static class StatutoryFinancialsTestSupport
{
    private static readonly string[] DebitTypes = ["asset", "expense"];

    /// <summary>Capital of 10000, a sale of 1000.60 on credit and 400 of services paid by bank in 2026.</summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="label">The label of the world.</param>
    /// <returns>The client of the owner and the fiscal years by code.</returns>
    public static async Task<(HttpClient Client, IReadOnlyDictionary<string, Guid> Years)> SeedStatutoryWorldAsync(this ApiFactory factory, string label)
    {
        var world = await factory.SeedInvoicingWorldAsync(label);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, 2025, 2026);
        var years = await factory.InGlobalScopeAsync<IReadOnlyDictionary<string, Guid>>(async ctx =>
        {
            var found = await ctx.Set<FiscalYear>().IgnoreQueryFilters().Where(y => y.TenantId == world.Tenant).ToListAsync();
            var byCode = found.ToDictionary(y => y.YearCode, y => y.Id, StringComparer.Ordinal);
            var period = await ctx.Set<FiscalPeriod>().IgnoreQueryFilters().SingleAsync(p => p.FiscalYearId == byCode["FY2026"] && p.PeriodNumber == 1);

            LedgerAccount Account(string code, string type, string? statutoryCode = null)
            {
                var account = new LedgerAccount(code, "Account " + code, type, DebitTypes.Contains(type, StringComparer.Ordinal) ? NormalBalances.Debit : NormalBalances.Credit);
                account.AssignTenant(world.Tenant);
                account.SetStatutoryCode(statutoryCode);
                _ = ctx.Set<LedgerAccount>().Add(account);
                return account;
            }

            var bank = Account("2200-S", "asset");
            var receivable = Account("2100-S", "asset");
            var capital = Account("3000-S", "equity", "it.bs.pn.i");
            var revenue = Account("4000-S", "revenue");
            var services = Account("5100-S", "expense");
            var number = 0;
            foreach (var (debit, credit, amount) in new[] { (bank, capital, 10000m), (receivable, revenue, 1000.60m), (services, bank, 400m) })
            {
                var date = new DateOnly(2026, 1, 15);
                var entry = new JournalEntry(period.Id, "SFS-" + (++number).ToString(System.Globalization.CultureInfo.InvariantCulture), date, date, "Statutory", "statutory", "general");
                entry.AssignTenant(world.Tenant);
                entry.Post(DateTime.UtcNow, null);
                _ = ctx.Set<JournalEntry>().Add(entry);
                foreach (var (account, line, debited) in new[] { (debit, 1, true), (credit, 2, false) })
                {
                    var journalLine = new JournalLine(entry.Id, date, line, account.Id, "Line", debited ? amount : 0m, debited ? 0m : amount, "EUR", 1m, null, null);
                    journalLine.AssignTenant(world.Tenant);
                    _ = ctx.Set<JournalLine>().Add(journalLine);
                }
            }

            _ = await ctx.SaveChangesAsync();
            return byCode;
        });
        return (await factory.CreateBearerClientAsync(world.OwnerEmail), years);
    }
}
