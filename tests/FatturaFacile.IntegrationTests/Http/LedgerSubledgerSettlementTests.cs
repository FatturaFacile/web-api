// <copyright file="LedgerSubledgerSettlementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Payments and reversals settle the stored open items of the customer subledger; every step is read back from the database.
/// </summary>
/// <param name="factory">The application factory.</param>
public sealed class LedgerSubledgerSettlementTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task PaymentsAndReversalsSettleTheStoredOpenItem()
    {
        var world = await factory.SeedLedgerWorldAsync("SubSettle");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var receivable = Guid.Parse((await client.CreateAccountAsync("1100")).Id());
        var revenue = Guid.Parse((await client.CreateAccountAsync("4000", type: "revenue")).Id());
        var bank = Guid.Parse((await client.CreateAccountAsync("1010")).Id());
        var year = await client.CreateFiscalYearAsync(2026);
        var march = Guid.Parse((await client.CreateFiscalPeriodAsync(year.Id(), 2026, 3)).Id());
        var partner = Guid.NewGuid();
        var invoice = (await PostAsync(world.Tenant, march, [Debit(receivable, 100m, partner), Credit(revenue, 100m)]))[0];

        // Two payments of the same invoice in one unit of work: the second one starts from what the first one left open.
        var payments = await PostAsync(
            world.Tenant,
            march,
            [Debit(bank, 30m), Credit(receivable, 30m, partner, invoice)],
            [Debit(bank, 20m), Credit(receivable, 20m, partner, invoice)]);
        var paid = await ItemAsync(partner, invoice);

        using var reversal = await client.PostAsJsonAsync($"{JournalsRoot}/{payments[1]}/reverse", new { reversal_date = "2026-03-20", reason = "Bounced" });
        var reopened = await ItemAsync(partner, invoice);

        var unpaid = (await PostAsync(world.Tenant, march, [Debit(receivable, 70m, partner), Credit(revenue, 70m)]))[0];
        using var cancellation = await client.PostAsJsonAsync($"{JournalsRoot}/{unpaid}/reverse", new { reversal_date = "2026-03-21", reason = "Wrong" });
        var cancelled = await ItemAsync(partner, unpaid);

        Assert.True(reversal.IsSuccessStatusCode, reversal.StatusCode.ToString());
        Assert.True(cancellation.IsSuccessStatusCode, cancellation.StatusCode.ToString());
        Assert.NotEqual(HttpStatusCode.Conflict, cancellation.StatusCode);
        Assert.Equal((50m, SubledgerStatuses.Partial), paid);
        Assert.Equal((70m, SubledgerStatuses.Partial), reopened);
        Assert.Equal((0m, SubledgerStatuses.Settled), cancelled);
    }

    private static JournalPostingLine Debit(Guid account, decimal amount, Guid? partner = null) =>
        new() { AccountId = account, DebitAmount = amount, PartnerType = partner is null ? null : "customer", PartnerId = partner };

    private static JournalPostingLine Credit(Guid account, decimal amount, Guid? partner = null, Guid? settles = null) =>
        new() { AccountId = account, CreditAmount = amount, PartnerType = partner is null ? null : "customer", PartnerId = partner, SettlesEntryId = settles };

    private async Task<List<Guid>> PostAsync(Guid tenant, Guid period, params IReadOnlyList<JournalPostingLine>[] journals)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenant);
        var posting = scope.ServiceProvider.GetRequiredService<JournalPostingService>();
        var ids = new List<Guid>();
        foreach (var lines in journals)
        {
            var request = new JournalPostingRequest { FiscalPeriodId = period, PostingDate = new DateOnly(2026, 3, 10), Description = "Subledger", Lines = lines };
            ids.Add((await posting.CreateAndPostAsync(request, null, CancellationToken.None)).Entry.Id);
        }

        _ = await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
        return ids;
    }

    private Task<(decimal Open, string Status)> ItemAsync(Guid partner, Guid journal) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var item = await context.Set<CustomerSubledgerItem>().IgnoreQueryFilters().SingleAsync(i => i.CustomerId == partner && i.JournalEntryId == journal);
            return (item.OpenAmount, item.Status);
        });
}
