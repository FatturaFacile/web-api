// <copyright file="AccountingFxRevaluationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The period-end revaluation of the foreign currency positions: simulate, show, post once, reverse, guards.</summary>
/// <param name="factory">The API host.</param>
public sealed class AccountingFxRevaluationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/accounting/fx-revaluations";
    private const string Settings = "/api/v1/settings/currencies";
    private const string Iban = "CH9300762011623852957";

    [Fact]
    public async Task Revaluation_IsSimulatedPostedOnceAndReversed()
    {
        var world = await factory.SeedLedgerWorldAsync("TrFxFlow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(client);
        var gain = await client.CreateAccountAsync("7010", type: "revenue");
        var loss = await client.CreateAccountAsync("7020", type: "expense", configure: new Dictionary<string, object?>(StringComparer.Ordinal) { ["normal_balance"] = "debit" });
        using var configured = await client.PutAsJsonAsync(Settings, new
        {
            active_currencies = new[] { "USD" },
            unrealized_gain_treatment = "recognise",
            revaluation_accounts = new { unrealized_gain = gain.Id(), unrealized_loss = loss.Id() },
        });
        var functional = (await (await client.GetAtAsync(Settings)).ReadJsonAsync()).GetProperty("data").GetProperty("functional_currency").GetString();
        using var bank = await client.PostAsJsonAsync("/api/v1/treasury/bank-accounts", new { bank_name = "Bank", iban = Iban, currency = "USD", gl_account_id = accounts.Debit });
        // A manual journal only takes accounting-currency amounts, so the foreign balance is booked as a source posting would
        await PostDollarsAsync(world.Tenant, accounts);
        using var rate = await client.PostAsJsonAsync("/api/v1/currencies/rates", new { @base = "USD", quote = functional, rate = 0.95m, valid_on = "2026-03-31" });
        var key = "fx-" + Guid.NewGuid().ToString("N");

        using var created = await client.PostAsJsonAsync(Root, new { period_end = "2026-03-31", period_type = "monthly", currencies = new[] { "usd" } });
        var draft = (await created.ReadJsonAsync()).GetProperty("data");
        var path = $"{Root}/{draft.Id()}";
        using var noKey = await client.PostEmptyAsync(path + "/post");
        using var early = await client.PostAsJsonAsync(path + "/reverse", new { });
        using var posted = await client.PostIdempotentAsync(path + "/post", new { }, key);
        using var replay = await client.PostIdempotentAsync(path + "/post", new { }, key);
        using var other = await client.PostIdempotentAsync(path + "/post", new { }, "other-" + key);
        using var tooEarly = await client.PostAsJsonAsync(path + "/reverse", new { reversal_date = "2026-03-31" });
        using var reversed = await client.PostAsJsonAsync(path + "/reverse", new { reversal_date = "2026-04-02" });
        using var again = await client.PostAsJsonAsync(path + "/reverse", new { });
        using var shown = await client.GetAtAsync(path);
        using var listed = await client.GetAtAsync(Root);
        var line = (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("lines")[0];

        Assert.Equal(HttpStatusCode.OK, configured.StatusCode);
        Assert.Equal(HttpStatusCode.Created, bank.StatusCode);
        Assert.Equal(HttpStatusCode.Created, rate.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("draft", "5.00"), (draft.GetProperty("status").GetString(), draft.GetProperty("total_gain").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noKey.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal("posted", (await posted.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, other.StatusCode);
        Assert.Equal("currency_reversal_date_invalid", (await tooEarly.ReadJsonAsync()).RuleCode());
        Assert.Equal("reversed", (await reversed.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(("USD", "gain"), (line.GetProperty("currency").GetString(), line.GetProperty("result").GetString()));
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Simulation_RefusesBadInput_AndAnEmptyPeriod()
    {
        var world = await factory.SeedLedgerWorldAsync("TrFxBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var bad = await client.PostAsJsonAsync(Root, new { period_end = "2026-03-31", period_type = "weekly", currencies = new[] { "US" } });
        using var types = await client.PostAsJsonAsync(Root, new { period_end = "soon", period_type = 5 });
        using var midMonth = await client.PostAsJsonAsync(Root, new { period_end = "2026-03-30", period_type = "monthly" });
        using var nothing = await client.PostAsJsonAsync(Root, new { period_end = "2026-03-31", period_type = "monthly" });

        (await empty.ReadJsonAsync()).AssertErrors("period_end", "period_type");
        (await bad.ReadJsonAsync()).AssertErrors("period_type");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
        Assert.Equal("currency_period_end_invalid", (await midMonth.ReadJsonAsync()).RuleCode());
        Assert.Equal("currency_nothing_to_revalue", (await nothing.ReadJsonAsync()).RuleCode());
    }

    [Fact]
    public async Task UnknownRevaluations_AnswerNotFound_AndTheRoutesAreGuarded()
    {
        var world = await factory.SeedLedgerWorldAsync("TrFxGuard");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateClient();
        var id = Guid.NewGuid();

        using var show = await client.GetAtAsync($"{Root}/{id}");
        using var post = await client.PostIdempotentAsync($"{Root}/{id}/post", new { }, "key-" + id.ToString("N"));
        using var reverse = await client.PostAsJsonAsync($"{Root}/{id}/reverse", new { });
        using var badDate = await client.PostAsJsonAsync($"{Root}/{id}/reverse", new { reversal_date = "soon" });
        using var list = await client.GetAtAsync(Root);
        using var readerList = await reader.GetAtAsync(Root);
        using var readerWrite = await reader.PostAsJsonAsync(Root, new { });
        using var deniedList = await denied.GetAtAsync(Root);
        using var anonymousList = await anonymous.GetAtAsync(Root);

        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.NotFound, HttpStatusCode.NotFound), (show.StatusCode, post.StatusCode, reverse.StatusCode));
        (await badDate.ReadJsonAsync()).AssertErrors("reversal_date");
        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (list.StatusCode, readerList.StatusCode));
        Assert.Equal((HttpStatusCode.Forbidden, HttpStatusCode.Forbidden), (readerWrite.StatusCode, deniedList.StatusCode));
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private async Task PostDollarsAsync(Guid tenant, LedgerJournalsTests.JournalAccounts accounts)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenant);
        var request = new JournalPostingRequest
        {
            FiscalPeriodId = Guid.Parse(accounts.MarchPeriod),
            PostingDate = new DateOnly(2026, 3, 10),
            Description = "Activity",
            Lines =
            [
                new() { AccountId = Guid.Parse(accounts.Debit), DebitAmount = 100m, Currency = "USD", ExchangeRate = 0.9m },
                new() { AccountId = Guid.Parse(accounts.Credit), CreditAmount = 90m },
            ],
        };
        _ = await scope.ServiceProvider.GetRequiredService<JournalPostingService>().CreateAndPostAsync(request, null, CancellationToken.None);
        _ = await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
    }
}
