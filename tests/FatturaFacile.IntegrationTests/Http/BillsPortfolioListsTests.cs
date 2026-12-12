// <copyright file="BillsPortfolioListsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Discount lists, castelletto, cheque deposits and dashboard of the bills portfolio.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class BillsPortfolioListsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/bills-portfolio";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task DiscountList_IsQuotedCreatedPresentedCreditedAndCollected()
    {
        var (world, client, bank) = await StartAsync("BpDiscount");
        using var owner = client;
        var first = await RegisterAsync(client, world, "PAGHERO", "D-1", 1000m);
        var second = await RegisterAsync(client, world, "TRATTA_ACCETTATA", "D-2", 500m);
        var terms = new { list_type = "DISTINTA_SCONTO", company_bank_account_id = bank, effect_ids = new[] { first, second }, discount_rate_percentage = 6m, commission_fixed_per_effect = 2m };

        var quoted = await OkAsync(() => client.PostAsJsonAsync($"{Root}/lists/quote", terms));
        Assert.Equal((false, 1500m), (quoted.GetProperty("castelletto").GetProperty("fits").GetBoolean(), quoted.GetProperty("totals").GetProperty("exposure").AsDecimal()));

        using var draft = await client.PostAsJsonAsync($"{Root}/lists", terms);
        Assert.Equal(HttpStatusCode.Created, draft.StatusCode);
        var listId = (await draft.DataAsync()).GetProperty("id").GetString();
        using var reserved = await client.PostAsJsonAsync($"{Root}/lists", terms);
        (await reserved.ReadJsonAsync()).AssertErrors("effect_ids");
        using var tooSmall = await client.PostAsync(Path($"lists/{listId}/present"), null);
        (await tooSmall.ReadJsonAsync()).AssertErrors("company_bank_account_id");

        var ceiling = await OkAsync(() => client.PutAsJsonAsync($"{Root}/castelletto/{bank}", new { fido_castelletto_sbf_sconto = 2000m }));
        Assert.Equal(2000m, ceiling.GetProperty("available_amount").AsDecimal());
        var presented = await OkAsync(() => client.PostAsync(Path($"lists/{listId}/present"), null));
        Assert.Equal(("PRESENTATA", 2), (presented.GetProperty("status").GetString(), presented.GetProperty("items").GetArrayLength()));
        Assert.Equal(1, await factory.CountEntriesAsync(world.Tenant, JournalTypes.PortfolioPresentationSource));
        using var again = await client.PostAsync(Path($"lists/{listId}/present"), null);
        (await again.ReadJsonAsync()).AssertErrors("status");
        using var locked = await client.DeleteAsync(Path($"lists/{listId}"));
        (await locked.ReadJsonAsync()).AssertErrors("status");
        using var direct = await client.PostAsJsonAsync($"{Root}/effects/{first}/settle", new { bank_account_id = bank });
        (await direct.ReadJsonAsync()).AssertErrors("status");

        var drawn = (await DataAsync(client, "castelletto"))[0];
        Assert.Equal((1500m, 500m, "AMBER"), (drawn.GetProperty("used_amount").AsDecimal(), drawn.GetProperty("available_amount").AsDecimal(), drawn.GetProperty("traffic_light").GetString()));
        using var below = await client.PutAsJsonAsync($"{Root}/castelletto/{bank}", new { fido_castelletto_sbf_sconto = 100m });
        (await below.ReadJsonAsync()).AssertErrors("fido_castelletto_sbf_sconto");

        var credited = await OkAsync(() => client.PostAsJsonAsync($"{Root}/lists/{listId}/credit", new { }));
        Assert.Equal("ACCREDITATA", credited.GetProperty("status").GetString());
        using var early = await client.PostAsJsonAsync($"{Root}/lists/{listId}/settle", new { });
        (await early.ReadJsonAsync()).AssertErrors("effect_ids");

        var partial = await OkAsync(() => client.PostAsJsonAsync($"{Root}/lists/{listId}/settle", new { effect_ids = new[] { first } }));
        Assert.Equal("ACCREDITATA", partial.GetProperty("status").GetString());
        var closed = await OkAsync(() => client.PostAsJsonAsync($"{Root}/lists/{listId}/settle", new { settled_at = Day(Today.AddDays(31)) }));
        Assert.Equal("CHIUSA", closed.GetProperty("status").GetString());
        Assert.Equal(2, await factory.CountEntriesAsync(world.Tenant, JournalTypes.PortfolioListSettlementSource));
        Assert.Equal("INCASSATO", (await DataAsync(client, $"effects/{second}")).GetProperty("status").GetString());
        Assert.Equal(0m, (await DataAsync(client, "castelletto"))[0].GetProperty("used_amount").AsDecimal());

        using var pdf = await client.GetAsync(Path($"lists/{listId}/pdf?language=fr"));
        using var csv = await client.GetAsync(Path($"lists/{listId}/export"));
        Assert.Equal(("application/pdf", "text/csv"), (pdf.Content.Headers.ContentType?.MediaType, csv.Content.Headers.ContentType?.MediaType));
        Assert.Contains("D-2", await csv.Content.ReadAsStringAsync(), StringComparison.Ordinal);

        var page = await DataAsync(client, $"lists?list_type=DISTINTA_SCONTO&status=CHIUSA&bank_account_id={bank}");
        Assert.Equal(1, page.GetArrayLength());
        Assert.Equal(0, (await DataAsync(client, "lists?bank_account_id=nope")).GetArrayLength());
    }

    [Fact]
    public async Task SbfReturn_ReleasesTheCastelletto_AndClosesTheList()
    {
        var (world, client, bank) = await StartAsync("BpSbf");
        using var owner = client;
        var id = await RegisterAsync(client, world, "PAGHERO", "B-1", 1000m);
        _ = await OkAsync(() => client.PutAsJsonAsync($"{Root}/castelletto/{bank}", new { fido_castelletto_sbf_sconto = 5000m }));
        using var draft = await client.PostAsJsonAsync($"{Root}/lists", new { list_type = "DISTINTA_SBF", company_bank_account_id = bank, effect_ids = new[] { id } });
        var listId = (await draft.DataAsync()).GetProperty("id").GetString();
        _ = await OkAsync(() => client.PostAsync(Path($"lists/{listId}/present"), null));

        var preview = await OkAsync(() => client.PostAsJsonAsync($"{Root}/effects/{id}/return-preview", new { kind = "INSOLUTO" }));
        Assert.Equal(800m, preview.GetProperty("castelletto_released_amount").AsDecimal());
        Assert.True(preview.GetProperty("accounting").GetProperty("balanced").GetBoolean());
        using var returned = await client.PostAsJsonAsync($"{Root}/effects/{id}/return", new { kind = "INSOLUTO", bank_fees_amount = 5m });
        Assert.Equal(HttpStatusCode.Created, returned.StatusCode);

        Assert.Equal("CHIUSA", (await DataAsync(client, $"lists/{listId}")).GetProperty("status").GetString());
        Assert.Equal(0m, (await DataAsync(client, "castelletto"))[0].GetProperty("used_amount").AsDecimal());
        var dashboard = await DataAsync(client, "dashboard");
        Assert.Equal(1, dashboard.GetProperty("dishonored_protested").GetProperty("count").GetInt32());
        Assert.Equal(1, dashboard.GetProperty("cases").GetProperty("open_cases").GetInt32());
        Assert.Equal(5000m, dashboard.GetProperty("castelletto").GetProperty("ceiling_amount").AsDecimal());
        Assert.Equal(0, dashboard.GetProperty("maturing_30_days").GetProperty("count").GetInt32());
    }

    [Fact]
    public async Task Checks_AreDeposited_CreditedAtTheValueDate_AndAfterCollectionListsHaveNoCredit()
    {
        var (world, client, bank) = await StartAsync("BpDeposit");
        using var owner = client;
        var cheque = await RegisterAsync(client, world, "ASSEGNO_BANCARIO", "C-1", 100m);
        var bill = await RegisterAsync(client, world, "PAGHERO", "C-2", 200m);

        using var wrongType = await client.PostAsJsonAsync($"{Root}/check-deposits", new { company_bank_account_id = bank, effect_ids = new[] { bill } });
        (await wrongType.ReadJsonAsync()).AssertErrors("effect_ids");
        using var deposited = await client.PostAsJsonAsync($"{Root}/check-deposits", new { company_bank_account_id = bank, effect_ids = new[] { cheque }, value_days = 3 });
        Assert.Equal(HttpStatusCode.Created, deposited.StatusCode);
        var list = await deposited.DataAsync();
        var listId = list.GetProperty("id").GetString();
        Assert.Equal(("PRESENTATA", Day(Today.AddDays(3))), (list.GetProperty("status").GetString(), list.GetProperty("value_date").GetString()));

        using var credit = await client.PostAsJsonAsync($"{Root}/lists/{listId}/credit", new { });
        (await credit.ReadJsonAsync()).AssertErrors("status");
        using var early = await client.PostAsJsonAsync($"{Root}/lists/{listId}/settle", new { });
        (await early.ReadJsonAsync()).AssertErrors("settled_at");
        var settled = await OkAsync(() => client.PostAsJsonAsync($"{Root}/lists/{listId}/settle", new { settled_at = Day(Today.AddDays(3)) }));
        Assert.Equal(("CHIUSA", Day(Today.AddDays(3))), (settled.GetProperty("status").GetString(), settled.GetProperty("credited_at").GetString()));

        using var after = await client.PostAsJsonAsync($"{Root}/lists", new { list_type = "DISTINTA_DOPO_INCASSO", company_bank_account_id = bank, effect_ids = new[] { bill } });
        var afterId = (await after.DataAsync()).GetProperty("id").GetString();
        using var removed = await client.DeleteAsync(Path($"lists/{afterId}"));
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        using var gone = await client.GetAsync(Path($"lists/{afterId}"));
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        using var recreated = await client.PostAsJsonAsync($"{Root}/lists", new { list_type = "DISTINTA_DOPO_INCASSO", company_bank_account_id = bank, effect_ids = new[] { bill } });
        var second = await recreated.DataAsync();
        Assert.EndsWith("-0002", second.GetProperty("list_number").GetString(), StringComparison.Ordinal);
        var presented = await OkAsync(() => client.PostAsync(Path($"lists/{second.GetProperty("id").GetString()}/present"), null));
        Assert.Equal("PRESENTATA", presented.GetProperty("status").GetString());
    }

    [Fact]
    public async Task InvalidLists_AreRefused()
    {
        var (world, client, bank) = await StartAsync("BpInvalid");
        using var owner = client;
        var id = await RegisterAsync(client, world, "PAGHERO", "I-1", 10m);

        using var empty = await client.PostAsJsonAsync($"{Root}/lists", new { });
        using var ranges = await client.PostAsJsonAsync($"{Root}/lists/quote", new { list_type = "X", company_bank_account_id = Guid.NewGuid(), effect_ids = new[] { id, id }, discount_rate_percentage = 101m, advance_percentage = 0m, value_days = 31, commission_percentage = -1m, commission_fixed_per_effect = 100_001m });
        using var unknown = await client.PostAsJsonAsync($"{Root}/check-deposits", new { company_bank_account_id = bank, effect_ids = new[] { Guid.NewGuid() } });
        using var matured = await client.PostAsJsonAsync($"{Root}/lists/quote", new { list_type = "DISTINTA_SCONTO", company_bank_account_id = bank, effect_ids = new[] { id }, presentation_date = Day(Today.AddDays(31)) });
        using var missing = await client.PostAsync(Path($"lists/{Guid.NewGuid()}/present"), null);
        using var noBank = await client.PutAsJsonAsync($"{Root}/castelletto/{Guid.NewGuid()}", new { fido_castelletto_sbf_sconto = 1m });
        using var noCeiling = await client.PutAsJsonAsync($"{Root}/castelletto/{bank}", new { });

        (await empty.ReadJsonAsync()).AssertErrors("list_type", "company_bank_account_id", "effect_ids");
        (await ranges.ReadJsonAsync()).AssertErrors("list_type", "company_bank_account_id", "effect_ids", "discount_rate_percentage", "advance_percentage", "value_days", "commission_percentage", "commission_fixed_per_effect");
        (await unknown.ReadJsonAsync()).AssertErrors("effect_ids");
        (await matured.ReadJsonAsync()).AssertErrors("effect_ids");
        (await noCeiling.ReadJsonAsync()).AssertErrors("fido_castelletto_sbf_sconto");
        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.NotFound), (missing.StatusCode, noBank.StatusCode));
    }

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static Uri Path(string relative) => new($"{Root}/{relative}", UriKind.Relative);

    private static async Task<JsonElement> OkAsync(Func<Task<HttpResponseMessage>> send)
    {
        using var response = await send();
        Assert.True(response.StatusCode == HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
        return await response.DataAsync();
    }

    private static async Task<JsonElement> DataAsync(HttpClient client, string path) => await OkAsync(() => client.GetAtAsync($"{Root}/{path}"));

    private async Task<string> RegisterAsync(HttpClient client, CatalogWorld world, string type, string number, decimal amount)
    {
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente " + number, ContactTypes.Customer);
        using var created = await client.PostAsJsonAsync($"{Root}/effects", new { effect_type = type, effect_number = number, issue_date = Day(Today), due_date = Day(Today.AddDays(30)), amount, customer_id = customer });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        return (await created.DataAsync()).GetProperty("id").GetString()!;
    }

    private async Task<(CatalogWorld World, HttpClient Client, Guid Bank)> StartAsync(string label)
    {
        var world = await factory.SeedInvoicingWorldAsync(label);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, DateTime.UtcNow.Year - 1, DateTime.UtcNow.Year + 1);
        var bank = await factory.AddBankAccountAsync(world.Tenant, null);
        return (world, await factory.CreateBearerClientAsync(world.OwnerEmail), bank);
    }
}
