// <copyright file="FxHedgingParticipantsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The participants of a cash pool: add, change and remove, and the lifecycle of a pool that is filled through the API.</summary>
/// <param name="factory">The API host.</param>
public sealed class FxHedgingParticipantsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = FxHedgingTestSupport.Root + "/cash-pools";
    private const string MasterIban = "DE89370400440532013000";
    private const string FirstIban = "IT60X0542811101000000123456";
    private const string SecondIban = "FR1420041010050500013M02606";
    private const string SwissIban = "CH9300762011623852957";

    [Fact]
    public async Task Participant_IsAdded_WithItsBand_AndShownWithThePool()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxPartAdd");
        var holding = await factory.AddFxCompanyInAsync(world.Tenant, "HOLD", "IT");
        var subsidiary = await factory.AddFxCompanyInAsync(world.Tenant, "SUB", "DE");
        var master = await factory.AddFxBankAccountAsync(world.Tenant, MasterIban, "EUR");
        var first = await factory.AddFxBankAccountAsync(world.Tenant, FirstIban, "EUR");
        var second = await factory.AddFxBankAccountAsync(world.Tenant, SecondIban, "EUR");
        var ledger = await factory.AddFxAccountAsync(world.Tenant, "ICA1");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var pool = (await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(holding, master))).Id();
        var path = $"{Root}/{pool}/participants";

        using var added = await client.PostAsJsonAsync(path, new { subsidiary_company_id = subsidiary, subsidiary_bank_account_id = first, target_floor = 100.005m, target_ceiling = 900m });
        using var complete = await client.PostAsJsonAsync(path, new { subsidiary_company_id = subsidiary, subsidiary_bank_account_id = second, intercompany_current_account_id = ledger, jurisdiction = "ch", is_active = false });
        using var shown = await reader.GetAtAsync($"{Root}/{pool}");

        var row = (await added.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, added.StatusCode);
        Assert.Equal((pool, subsidiary.ToString(), first.ToString(), "DE", true), (Text(row, "pool_id"), Text(row, "subsidiary_company_id"), Text(row, "subsidiary_bank_account_id"), Text(row, "jurisdiction"), row.GetProperty("is_active").GetBoolean()));
        Assert.Equal((100.01m, 900m, JsonValueKind.Null), (Num(row, "target_floor"), Num(row, "target_ceiling"), row.GetProperty("intercompany_current_account_id").ValueKind));
        var other = (await complete.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, complete.StatusCode);
        Assert.Equal(("CH", false, ledger.ToString(), JsonValueKind.Null), (Text(other, "jurisdiction"), other.GetProperty("is_active").GetBoolean(), Text(other, "intercompany_current_account_id"), other.GetProperty("target_floor").ValueKind));
        var rows = (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("participants").EnumerateArray().ToList();
        Assert.Equal<IEnumerable<string>>([row.Id(), other.Id()], rows.Select(r => r.Id()));
    }

    [Fact]
    public async Task Participant_IsRefused_WhenTheReferencesOrTheFormAreWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxPartRules");
        var holding = await factory.AddFxCompanyInAsync(world.Tenant, "HOLD", "IT");
        var master = await factory.AddFxBankAccountAsync(world.Tenant, MasterIban, "EUR");
        var first = await factory.AddFxBankAccountAsync(world.Tenant, FirstIban, "EUR");
        var swiss = await factory.AddFxBankAccountAsync(world.Tenant, SwissIban, "CHF");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var pool = (await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(holding, master))).Id();
        var path = $"{Root}/{pool}/participants";

        using var unknownCompany = await client.PostAsJsonAsync(path, new { subsidiary_company_id = Guid.NewGuid(), subsidiary_bank_account_id = first });
        using var unknownAccount = await client.PostAsJsonAsync(path, new { subsidiary_company_id = holding, subsidiary_bank_account_id = Guid.NewGuid() });
        using var mismatch = await client.PostAsJsonAsync(path, new { subsidiary_company_id = holding, subsidiary_bank_account_id = swiss });
        using var masterAccount = await client.PostAsJsonAsync(path, new { subsidiary_company_id = holding, subsidiary_bank_account_id = master });
        using var band = await client.PostAsJsonAsync(path, new { subsidiary_company_id = holding, subsidiary_bank_account_id = first, target_floor = 5m, target_ceiling = 1m });
        using var first1 = await client.PostAsJsonAsync(path, new { subsidiary_company_id = holding, subsidiary_bank_account_id = first });
        using var twice = await client.PostAsJsonAsync(path, new { subsidiary_company_id = holding, subsidiary_bank_account_id = first });
        using var empty = await client.PostAsJsonAsync(path, new { });
        using var invalid = await client.PostAsJsonAsync(path, new { subsidiary_company_id = holding, subsidiary_bank_account_id = first, jurisdiction = "CHE", target_floor = "much" });
        using var wrongTypes = await client.PostAsJsonAsync(path, new { subsidiary_company_id = "nope", subsidiary_bank_account_id = "nope", intercompany_current_account_id = "nope" });
        using var unknownPool = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/participants", new { subsidiary_company_id = holding, subsidiary_bank_account_id = first });
        using var readerWrites = await reader.PostAsJsonAsync(path, new { subsidiary_company_id = holding, subsidiary_bank_account_id = first });

        await AssertRule(unknownCompany, HttpStatusCode.NotFound, "fx_hedging_company_not_found");
        await AssertRule(unknownAccount, HttpStatusCode.NotFound, "fx_hedging_bank_account_not_found");
        await AssertRule(mismatch, HttpStatusCode.UnprocessableEntity, "fx_hedging_participant_currency_mismatch");
        await AssertRule(masterAccount, HttpStatusCode.UnprocessableEntity, "fx_hedging_participant_is_master_account");
        await AssertRule(band, HttpStatusCode.UnprocessableEntity, "fx_hedging_participant_band_invalid");
        Assert.Equal(HttpStatusCode.Created, first1.StatusCode);
        await AssertRule(twice, HttpStatusCode.Conflict, "fx_hedging_participant_already_in_pool");
        (await empty.ReadJsonAsync()).AssertErrors("subsidiary_company_id", "subsidiary_bank_account_id");
        (await invalid.ReadJsonAsync()).AssertErrors("jurisdiction", "target_floor");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("subsidiary_company_id", "subsidiary_bank_account_id", "intercompany_current_account_id");
        await AssertRule(unknownPool, HttpStatusCode.NotFound, "fx_hedging_pool_not_found");
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
    }

    [Fact]
    public async Task Participant_IsChanged_KeepingWhatIsNotSent()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxPartChange");
        var holding = await factory.AddFxCompanyInAsync(world.Tenant, "HOLD", "IT");
        var master = await factory.AddFxBankAccountAsync(world.Tenant, MasterIban, "EUR");
        var first = await factory.AddFxBankAccountAsync(world.Tenant, FirstIban, "EUR");
        var ledger = await factory.AddFxAccountAsync(world.Tenant, "ICA2");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var pool = (await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(holding, master))).Id();
        var other = (await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(holding, master))).Id();
        var id = (await client.CreateAsync($"{Root}/{pool}/participants", new { subsidiary_company_id = holding, subsidiary_bank_account_id = first, target_floor = 100m, target_ceiling = 900m })).Id();
        var path = $"{Root}/{pool}/participants/{id}";

        using var changed = await client.PutAsJsonAsync(path, new { target_ceiling = 800m, is_active = false, jurisdiction = "ch", intercompany_current_account_id = ledger });
        using var untouched = await client.PutAsJsonAsync(path, new { });
        using var cleared = await client.PutAsJsonAsync(path, new { target_floor = (decimal?)null, intercompany_current_account_id = (Guid?)null, is_active = (bool?)null, jurisdiction = (string?)null });
        using var band = await client.PutAsJsonAsync(path, new { target_floor = 900m, target_ceiling = 100m });
        using var prohibited = await client.PutAsJsonAsync(path, new { subsidiary_company_id = holding, subsidiary_bank_account_id = first });
        using var invalid = await client.PutAsJsonAsync(path, new { jurisdiction = "1", target_ceiling = "high" });
        using var wrongPool = await client.PutAsJsonAsync($"{Root}/{other}/participants/{id}", new { is_active = true });
        using var unknown = await client.PutAsJsonAsync($"{Root}/{pool}/participants/{Guid.NewGuid()}", new { is_active = true });
        using var unknownPool = await client.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}/participants/{id}", new { is_active = true });
        using var readerWrites = await reader.PutAsJsonAsync(path, new { is_active = true });

        var first1 = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal((100m, 800m, "CH", false, ledger.ToString()), (Num(first1, "target_floor"), Num(first1, "target_ceiling"), Text(first1, "jurisdiction"), first1.GetProperty("is_active").GetBoolean(), Text(first1, "intercompany_current_account_id")));
        var same = (await untouched.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((100m, 800m, "CH", false), (Num(same, "target_floor"), Num(same, "target_ceiling"), Text(same, "jurisdiction"), same.GetProperty("is_active").GetBoolean()));
        var blank = (await cleared.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((JsonValueKind.Null, 800m, JsonValueKind.Null, "CH", false), (blank.GetProperty("target_floor").ValueKind, Num(blank, "target_ceiling"), blank.GetProperty("intercompany_current_account_id").ValueKind, Text(blank, "jurisdiction"), blank.GetProperty("is_active").GetBoolean()));
        await AssertRule(band, HttpStatusCode.UnprocessableEntity, "fx_hedging_participant_band_invalid");
        (await prohibited.ReadJsonAsync()).AssertErrors("subsidiary_company_id", "subsidiary_bank_account_id");
        (await invalid.ReadJsonAsync()).AssertErrors("jurisdiction", "target_ceiling");
        await AssertRule(wrongPool, HttpStatusCode.NotFound, "fx_hedging_participant_not_found");
        await AssertRule(unknown, HttpStatusCode.NotFound, "fx_hedging_participant_not_found");
        await AssertRule(unknownPool, HttpStatusCode.NotFound, "fx_hedging_pool_not_found");
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
    }

    [Fact]
    public async Task Participant_IsRemoved_UntilItHasHistory()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxPartRemove");
        var holding = await factory.AddFxCompanyInAsync(world.Tenant, "HOLD", "IT");
        var master = await factory.AddFxBankAccountAsync(world.Tenant, MasterIban, "EUR");
        var first = await factory.AddFxBankAccountAsync(world.Tenant, FirstIban, "EUR");
        var second = await factory.AddFxBankAccountAsync(world.Tenant, SecondIban, "EUR");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var pool = (await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(holding, master))).Id();
        var removable = (await client.CreateAsync($"{Root}/{pool}/participants", new { subsidiary_company_id = holding, subsidiary_bank_account_id = first })).Id();
        var withHistory = (await client.CreateAsync($"{Root}/{pool}/participants", new { subsidiary_company_id = holding, subsidiary_bank_account_id = second })).Id();
        await factory.AddFxScalarEntryAsync(world.Tenant, pool, Guid.Parse(withHistory), new DateOnly(2030, 1, 10), 100m);

        using var denied = await reader.DeleteAsync($"{Root}/{pool}/participants/{removable}");
        using var removed = await client.DeleteAsync($"{Root}/{pool}/participants/{removable}");
        using var again = await client.DeleteAsync($"{Root}/{pool}/participants/{removable}");
        using var history = await client.DeleteAsync($"{Root}/{pool}/participants/{withHistory}");
        using var unknownPool = await client.DeleteAsync($"{Root}/{Guid.NewGuid()}/participants/{withHistory}");
        using var readded = await client.PostAsJsonAsync($"{Root}/{pool}/participants", new { subsidiary_company_id = holding, subsidiary_bank_account_id = first });
        using var shown = await reader.GetAtAsync($"{Root}/{pool}");

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        await AssertRule(again, HttpStatusCode.NotFound, "fx_hedging_participant_not_found");
        await AssertRule(history, HttpStatusCode.UnprocessableEntity, "fx_hedging_participant_has_history");
        await AssertRule(unknownPool, HttpStatusCode.NotFound, "fx_hedging_pool_not_found");
        Assert.Equal(HttpStatusCode.Created, readded.StatusCode);
        Assert.Equal(2, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("participants").GetArrayLength());
    }

    [Fact]
    public async Task Pool_IsActivated_Suspended_AndClosed_WithParticipantsAddedThroughTheApi()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxPartLifecycle");
        var holding = await factory.AddFxCompanyInAsync(world.Tenant, "HOLD", "IT");
        var master = await factory.AddFxBankAccountAsync(world.Tenant, MasterIban, "EUR");
        var first = await factory.AddFxBankAccountAsync(world.Tenant, FirstIban, "EUR");
        var second = await factory.AddFxBankAccountAsync(world.Tenant, SecondIban, "EUR");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var pool = (await client.CreateAsync(Root, FxHedgingTestSupport.PoolBody(holding, master))).Id();
        var path = $"{Root}/{pool}";

        using var empty = await Post(client, path + "/activate");
        var dormant = (await client.CreateAsync(path + "/participants", new { subsidiary_company_id = holding, subsidiary_bank_account_id = first, is_active = false })).Id();
        using var onlyDormant = await Post(client, path + "/activate");
        var active = (await client.CreateAsync(path + "/participants", new { subsidiary_company_id = holding, subsidiary_bank_account_id = second })).Id();
        using var activated = await Post(client, path + "/activate");
        using var suspended = await Post(client, path + "/suspend");
        using var reactivated = await Post(client, path + "/activate");
        using var closed = await Post(client, path + "/close");

        await AssertRule(empty, HttpStatusCode.UnprocessableEntity, "fx_hedging_pool_without_participants");
        await AssertRule(onlyDormant, HttpStatusCode.UnprocessableEntity, "fx_hedging_pool_without_participants");
        var data = (await activated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, activated.StatusCode);
        Assert.Equal("active", Text(data.GetProperty("pool"), "status"));
        Assert.Equal<IEnumerable<string>>([active], data.GetProperty("compliance").EnumerateObject().Select(p => p.Name));
        Assert.NotEqual(dormant, active);
        Assert.Equal("suspended", Text((await suspended.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal("active", Text((await reactivated.ReadJsonAsync()).GetProperty("data").GetProperty("pool"), "status"));
        Assert.Equal("closed", Text((await closed.ReadJsonAsync()).GetProperty("data"), "status"));
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private static decimal Num(JsonElement row, string name) => row.GetProperty(name).AsDecimal();

    private static Task<HttpResponseMessage> Post(HttpClient client, string path) => client.PostAsync(new Uri(path, UriKind.Relative), content: null);

    private static async Task AssertRule(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }
}
