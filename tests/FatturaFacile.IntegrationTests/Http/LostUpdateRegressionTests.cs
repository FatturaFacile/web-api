// <copyright file="LostUpdateRegressionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Settings.ExchangeRates;
using FatturaFacile.Domain.Settings;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Changes to stored records must still be there when they are read again: the repository lists are untracked, so a handler that
/// forgets to attach what it changed answers with the new value and saves nothing. Every test changes a record and reloads it.
/// </summary>
/// <param name="factory">The application factory.</param>
public sealed class LostUpdateRegressionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Journals_OfOneFiscalYearAreNumberedOneAfterTheOther()
    {
        var world = await factory.SeedLedgerWorldAsync("LuNumbers");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var debit = await client.CreateAccountAsync("1100");
        var credit = await client.CreateAccountAsync("4000", type: "revenue");
        var year = await client.CreateFiscalYearAsync(2026);
        _ = await client.CreateFiscalPeriodAsync(year.Id(), 2026, 3);
        var numbers = new List<int>();

        for (var i = 0; i < 3; i++)
        {
            var journal = await SendAsync(client, HttpMethod.Post, JournalsRoot, new
            {
                posting_date = "2026-03-31",
                description = "Numbered",
                lines = new object[] { new { account_id = debit.Id(), debit_amount = 100 }, new { account_id = credit.Id(), credit_amount = 100 } },
            });
            numbers.Add(journal.GetProperty("journal_number").GetInt32());
        }

        Assert.Equal([1, 2, 3], numbers);
    }

    [Fact]
    public async Task Settings_ChangedASecondTimeAreSaved()
    {
        var world = await factory.SeedLedgerWorldAsync("LuSettings");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await client.CreateAccountAsync("1100");
        var second = await client.CreateAccountAsync("1101");
        var salary = await client.CreateAccountAsync("6000", type: "expense");
        var other = await client.CreateAccountAsync("6001", type: "expense");
        var year = await client.CreateFiscalYearAsync(2026);
        var notes = $"{FinancialStatementsRoot}/swiss-anhang/{year.Id()}";
        const string Templates = "/api/v1/settings/document-templates";

        _ = await SendAsync(client, HttpMethod.Put, SettingsRoot, new { manual_journal_approval_threshold = 10, posting_accounts = new { receivables = first.Id() } });
        _ = await SendAsync(client, HttpMethod.Put, SettingsRoot, new { manual_journal_approval_threshold = 20, posting_accounts = new { receivables = second.Id() } });
        _ = await SendAsync(client, HttpMethod.Put, PayrollSettingsRoot, new { salary_expense_account_id = salary.Id() });
        _ = await SendAsync(client, HttpMethod.Put, PayrollSettingsRoot, new { salary_expense_account_id = other.Id() });
        _ = await SendAsync(client, HttpMethod.Put, TaxSettingsRoot, new { periodicity = "monthly", output_vat_account_ids = new[] { first.Id() } });
        _ = await SendAsync(client, HttpMethod.Put, TaxSettingsRoot, new { periodicity = "quarterly" });
        _ = await SendAsync(client, HttpMethod.Put, notes, new { subsequent_events = "first" });
        _ = await SendAsync(client, HttpMethod.Put, notes, new { subsequent_events = "second" });
        _ = await SendAsync(client, HttpMethod.Put, Templates + "/invoice", new { primary_color = "#111111" });
        _ = await SendAsync(client, HttpMethod.Put, Templates + "/invoice", new { primary_color = "#222222" });

        var ledger = await SendAsync(client, HttpMethod.Get, SettingsRoot);
        var payroll = await SendAsync(client, HttpMethod.Get, PayrollSettingsRoot);
        var tax = await SendAsync(client, HttpMethod.Get, TaxSettingsRoot);
        var note = await SendAsync(client, HttpMethod.Get, notes);
        var templates = await SendAsync(client, HttpMethod.Get, Templates);

        Assert.Equal(20m, ledger.GetProperty("manual_journal_approval_threshold").AsDecimal());
        Assert.Equal(second.Id(), ledger.GetProperty("posting_accounts").GetProperty("receivables").GetProperty("account_id").GetString());
        Assert.Equal(other.Id(), payroll.GetProperty("salary_expense_account_id").GetString());
        Assert.Equal("quarterly", tax.GetProperty("periodicity").GetString());
        Assert.Equal(first.Id(), Assert.Single(tax.GetProperty("output_vat_account_ids").EnumerateArray()).GetString());
        Assert.Contains("second", note.GetRawText(), StringComparison.Ordinal);
        Assert.Equal("#222222", templates[0].GetProperty("primary_color").GetString());
    }

    [Fact]
    public async Task Contact_TheChangedBillingAddressIsSaved()
    {
        var world = await factory.SeedCrmWorldAsync("LuContact");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await SendAsync(client, HttpMethod.Post, CrmApiExtensions.Contacts, new { type = "client", country = "CH", company_name = "Acme", address = Address("Old") });

        _ = await SendAsync(client, HttpMethod.Put, $"{CrmApiExtensions.Contacts}/{created.Id()}", new { address = Address("New") });
        var shown = await SendAsync(client, HttpMethod.Get, $"{CrmApiExtensions.Contacts}/{created.Id()}");

        Assert.Equal("New", Assert.Single(shown.GetProperty("addresses").EnumerateArray()).GetProperty("street").GetString());
    }

    [Fact]
    public async Task ExchangeRates_ASecondSyncOfTheDaySavesTheNewRate()
    {
        var provider = new Mock<IExchangeRateProvider>();
        _ = provider.SetupSequence(p => p.GetRatesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([new ExchangeRateQuote("EUR", "CHF", 0.9m)])
            .ReturnsAsync([new ExchangeRateQuote("EUR", "CHF", 0.95m), new ExchangeRateQuote("EUR", "USD", 1.1m), new ExchangeRateQuote("EUR", "USD", 1.2m)]);
        await using var host = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddSingleton(provider.Object)));
        using var client = await host.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") }).AuthorizeAsync(ApiFactory.AdminEmail);

        _ = await SendAsync(client, HttpMethod.Post, "/api/v1/settings/exchange-rates/sync", new { });
        _ = await SendAsync(client, HttpMethod.Post, "/api/v1/settings/exchange-rates/sync", new { });
        var rates = await factory.InGlobalScopeAsync(context => context.Set<ExchangeRate>().IgnoreQueryFilters().Where(r => r.Source == "EUR").ToListAsync());

        Assert.Equal([("CHF", 0.95m), ("USD", 1.2m)], rates.OrderBy(r => r.Target, StringComparer.Ordinal).Select(r => (r.Target, r.Rate)));
    }

    private static object Address(string street) => new { street, postal_code = "6900", city = "Lugano", country = "CH" };

    private static async Task<JsonElement> SendAsync(HttpClient client, HttpMethod method, string path, object? body = null)
    {
        using var request = new HttpRequestMessage(method, path);
        request.Content = body is null ? null : JsonContent.Create(body);
        using var response = await client.SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, text);
        using var document = JsonDocument.Parse(text);
        return document.RootElement.TryGetProperty("data", out var data) ? data.Clone() : document.RootElement.Clone();
    }
}
