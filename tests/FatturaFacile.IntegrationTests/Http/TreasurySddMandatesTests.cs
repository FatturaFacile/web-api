// <copyright file="TreasurySddMandatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Treasury;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The SEPA Direct Debit mandates: signature, amendment, suspension, revocation, expiry and signed document.</summary>
/// <param name="factory">The API host.</param>
public sealed class TreasurySddMandatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Mandates = "/api/v1/treasury/sdd/mandates";
    private const string Iban = "IT60X0542811101000000123456";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Mandate_FollowsItsLifecycleAndKeepsTheLog()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrSddLife");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = Guid.NewGuid();

        using var created = await client.PostAsJsonAsync(Mandates, Form(customer, " rum-1 "));
        var mandate = (await created.ReadJsonAsync()).GetProperty("data");
        var path = $"{Mandates}/{mandate.Id()}";
        using var duplicate = await client.PostAsJsonAsync(Mandates, Form(customer, "RUM-1"));
        using var other = await client.PostAsJsonAsync(Mandates, Form(customer, "RUM-2", scheme: "B2B"));
        using var unchanged = await client.PutAtAsync(path, new { debtor_name = "Debtor" });
        using var taken = await client.PutAtAsync(path, new { mandate_reference = "RUM-2" });
        using var amended = await client.PutAtAsync(path, new { mandate_reference = "RUM-9", debtor_iban = "CH93 0076 2011 6238 5295 7" });
        using var badIban = await client.PutAtAsync(path, new { debtor_iban = "IT00" });
        using var notSuspended = await client.PostEmptyAsync(path + "/reactivate");
        using var suspended = await client.PostAsJsonAsync(path + "/suspend", new { reason = "Dispute" });
        using var twice = await client.PostAsJsonAsync(path + "/suspend", new { reason = "Dispute" });
        using var reactivated = await client.PostEmptyAsync(path + "/reactivate");
        using var revoked = await client.PostAsJsonAsync(path + "/revoke", new { reason = "Closed" });
        using var after = await client.PostAsJsonAsync(path + "/revoke", new { reason = "Closed" });
        using var amendRevoked = await client.PutAtAsync(path, new { debtor_name = "X" });
        using var shown = await client.GetAtAsync(path);
        using var listed = await client.GetAtAsync($"{Mandates}?status=active&scheme=B2B&customer_id={customer}");
        using var nobody = await client.GetAtAsync(Mandates + "?customer_id=nope");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("RUM-1", "active", "FRST", 14), (Text(mandate, "mandate_reference"), Text(mandate, "status"), Text(mandate, "next_sequence_type"), mandate.GetProperty("notice_days").GetInt32()));
        Assert.Equal("treasury_sdd_reference_taken", (await duplicate.ReadJsonAsync()).RuleCode());
        Assert.Equal(0, (await unchanged.ReadJsonAsync()).GetProperty("data").GetProperty("amendment_count").GetInt32());
        Assert.Equal("treasury_sdd_reference_taken", (await taken.ReadJsonAsync()).RuleCode());
        var changed = (await amended.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("RUM-9", "RUM-1", Iban), (Text(changed, "mandate_reference"), Text(changed, "previous_mandate_reference"), Text(changed, "previous_debtor_iban")));
        Assert.Equal("treasury_sdd_iban_invalid", (await badIban.ReadJsonAsync()).RuleCode());
        Assert.Equal("treasury_sdd_not_suspended", (await notSuspended.ReadJsonAsync()).RuleCode());
        Assert.Equal("suspended", Text((await suspended.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal("treasury_sdd_not_active", (await twice.ReadJsonAsync()).RuleCode());
        Assert.Equal("active", Text((await reactivated.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal("Closed", Text((await revoked.ReadJsonAsync()).GetProperty("data"), "revocation_reason"));
        Assert.Equal("treasury_sdd_not_in_force", (await after.ReadJsonAsync()).RuleCode());
        Assert.Equal("treasury_sdd_not_in_force", (await amendRevoked.ReadJsonAsync()).RuleCode());
        Assert.Equal(
            ["consent", "amended", "suspended", "reactivated", "revoked"],
            (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("events").EnumerateArray().Select(e => Text(e, "event")));
        Assert.Equal("RUM-2", Text(Assert.Single((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray()), "mandate_reference"));
        Assert.Empty((await nobody.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Forms_AreRefusedWithTheFieldErrors()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrSddForms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, Form(Guid.NewGuid(), "OK-1"));

        using var empty = await client.PostAsJsonAsync(Mandates, new { });
        using var invalid = await client.PostAsJsonAsync(Mandates, new
        {
            customer_id = Guid.NewGuid(),
            mandate_reference = "bad_ref",
            scheme = "X",
            sequence_mode = "Y",
            signature_date = Today.AddDays(1).Day(),
            valid_until = Today.Day(),
            debtor_name = new string('n', 71),
            debtor_iban = Iban,
            debtor_bic = "1",
            notice_days = 61,
        });
        using var badIban = await client.PostAsJsonAsync(Mandates, Form(Guid.NewGuid(), "OK-2", iban: "IT00X"));
        using var noReason = await client.PostAsJsonAsync($"{Mandates}/{id}/suspend", new { });
        using var longReason = await client.PostAsJsonAsync($"{Mandates}/{id}/revoke", new { reason = new string('r', 256) });
        using var missing = await client.GetAtAsync($"{Mandates}/{Guid.NewGuid()}");

        (await empty.ReadJsonAsync()).AssertErrors("customer_id", "mandate_reference", "scheme", "signature_date", "debtor_name", "debtor_iban");
        (await invalid.ReadJsonAsync()).AssertErrors("mandate_reference", "scheme", "sequence_mode", "signature_date", "valid_until", "debtor_name", "debtor_bic", "notice_days");
        Assert.Equal("treasury_sdd_iban_invalid", (await badIban.ReadJsonAsync()).RuleCode());
        (await noReason.ReadJsonAsync()).AssertErrors("reason");
        (await longReason.ReadJsonAsync()).AssertErrors("reason");
        Assert.Equal("treasury_sdd_mandate_not_found", (await missing.ReadJsonAsync()).RuleCode());
    }

    [Fact]
    public async Task Expire_ClosesTheStaleMandates_AndTheDocumentIsAttached()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrSddExpire");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var stale = await CreateAsync(client, Form(Guid.NewGuid(), "OLD-1", signed: Today.AddYears(-4)));
        var live = await CreateAsync(client, Form(Guid.NewGuid(), "NEW-1"));

        using var expired = await client.PostEmptyAsync(Mandates + "/expire");
        using var none = await client.PostAsync(new Uri($"{Mandates}/{live}/document", UriKind.Relative), new MultipartFormDataContent { { new StringContent("x"), "other" } });
        using var wrong = await UploadAsync(client, live, "mandate.exe");
        using var attached = await UploadAsync(client, live, "mandate.pdf");
        using var shown = await client.GetAtAsync($"{Mandates}/{stale}");

        Assert.Equal(1, (await expired.ReadJsonAsync()).GetProperty("data").GetProperty("expired").GetInt32());
        (await none.ReadJsonAsync()).AssertErrors("document");
        (await wrong.ReadJsonAsync()).AssertErrors("document");
        var document = (await attached.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("mandate.pdf", true), (Text(document, "document_name"), document.GetProperty("has_document").GetBoolean()));
        Assert.Equal("expired", Text((await shown.ReadJsonAsync()).GetProperty("data"), "status"));
    }

    [Fact]
    public async Task Mandates_AreGuardedByModuleAndTenant()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrSddScopeA");
        var other = await factory.SeedPurchasesWorldAsync("TrSddScopeB");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await CreateAsync(owner, Form(Guid.NewGuid(), "SC-1"));

        using var cross = await stranger.GetAtAsync($"{Mandates}/{id}");
        using var list = await stranger.GetAtAsync(Mandates);
        using var deniedList = await denied.GetAtAsync(Mandates);
        using var readerStore = await reader.PostAsJsonAsync(Mandates, Form(Guid.NewGuid(), "SC-2"));

        Assert.Equal(HttpStatusCode.NotFound, cross.StatusCode);
        Assert.Empty((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal((HttpStatusCode.Forbidden, HttpStatusCode.Forbidden), (deniedList.StatusCode, readerStore.StatusCode));
        var owned = await factory.InGlobalScopeAsync(ctx => ctx.Set<SddMandate>().IgnoreQueryFilters().Where(m => m.TenantId == world.Tenant).CountAsync());
        Assert.Equal(1, owned);
    }

    private static string? Text(JsonElement row, string name) => row.GetProperty(name).GetString();

    private static object Form(Guid customer, string reference, string scheme = "CORE", string iban = Iban, DateOnly? signed = null) => new
    {
        customer_id = customer,
        mandate_reference = reference,
        scheme,
        signature_date = (signed ?? Today).Day(),
        debtor_name = "Debtor",
        debtor_iban = iban,
        debtor_bic = "BPPIITRRXXX",
    };

    private static async Task<string> CreateAsync(HttpClient client, object form)
    {
        using var response = await client.PostAsJsonAsync(Mandates, form);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<HttpResponseMessage> UploadAsync(HttpClient client, string id, string name)
    {
        using var form = new MultipartFormDataContent { { new ByteArrayContent("%PDF-test"u8.ToArray()), "document", name } };
        return await client.PostAsync(new Uri($"{Mandates}/{id}/document", UriKind.Relative), form);
    }
}
