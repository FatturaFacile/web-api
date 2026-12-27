// <copyright file="CollectionMandatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The direct debit mandates of the collection remittances: rules, lifecycle, signed document and printable form.</summary>
/// <param name="factory">The API host.</param>
public sealed class CollectionMandatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Mandates = "/api/v1/collection-remittances/mandates";
    private const string ItIban = "IT60X0542811101000000123456";
    private const string ChIban = "CH9300762011623852957";
    private const string CreditorId = "DE98ZZZ09999999999";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Mandate_NeedsTheSignedDocument_AndFollowsItsLifecycle()
    {
        var world = await factory.SeedPurchasesWorldAsync("CrMandateLife");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Debitore Uno", country: "IT");

        using var created = await client.PostAsJsonAsync(Mandates, Form(customer));
        var mandate = (await created.ReadJsonAsync()).GetProperty("data");
        var path = $"{Mandates}/{mandate.Id()}";
        using var early = await client.PostEmptyAsync(path + "/activate");
        using var notActive = await client.PostEmptyAsync(path + "/suspend");
        using var changed = await client.PutAtAsync(path, new { debtor_name = "Debitore Nuovo" });
        using var wrong = await UploadAsync(client, path, "mandate.exe");
        using var attached = await UploadAsync(client, path, "mandate.pdf");
        using var activated = await client.PostEmptyAsync(path + "/activate");
        using var locked = await client.PutAtAsync(path, new { debtor_name = "Altro" });
        using var suspended = await client.PostEmptyAsync(path + "/suspend");
        using var reactivated = await client.PostEmptyAsync(path + "/activate");
        using var noReason = await client.PostAsJsonAsync(path + "/revoke", new { });
        using var revoked = await client.PostAsJsonAsync(path + "/revoke", new { reason = "Closed" });
        using var again = await client.PostAsJsonAsync(path + "/revoke", new { reason = "Closed" });
        using var lateDocument = await UploadAsync(client, path, "mandate.pdf");
        using var lateActivation = await client.PostEmptyAsync(path + "/activate");
        using var printed = await client.GetAtAsync(path + "/pdf");
        using var shown = await client.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("DRAFT", "FRST", "Debitore Uno"), (Text(mandate, "status"), Text(mandate, "sequence_type"), Text(mandate, "customer_name")));
        Assert.Equal(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"UMR-{Today.Year}-000001"), Text(mandate, "unique_mandate_reference"));
        Assert.Equal("collection_remittances_mandate_document_required", (await early.ReadJsonAsync()).RuleCode());
        Assert.Equal("collection_remittances_mandate_not_suspendable", (await notActive.ReadJsonAsync()).RuleCode());
        Assert.Equal("Debitore Nuovo", Text((await changed.ReadJsonAsync()).GetProperty("data"), "debtor_name"));
        (await wrong.ReadJsonAsync()).AssertErrors("document");
        var signed = (await attached.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("PENDING_SIGNATURE", true), (Text(signed, "status"), signed.GetProperty("has_signed_document").GetBoolean()));
        var active = (await activated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("ACTIVE", true), (Text(active, "status"), active.GetProperty("is_collectable").GetBoolean()));
        Assert.Equal("collection_remittances_mandate_not_editable", (await locked.ReadJsonAsync()).RuleCode());
        Assert.Equal("SUSPENDED", Text((await suspended.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal("ACTIVE", Text((await reactivated.ReadJsonAsync()).GetProperty("data"), "status"));
        (await noReason.ReadJsonAsync()).AssertErrors("reason");
        Assert.Equal("Closed", Text((await revoked.ReadJsonAsync()).GetProperty("data"), "revocation_reason"));
        Assert.Equal("collection_remittances_mandate_not_revocable", (await again.ReadJsonAsync()).RuleCode());
        Assert.Equal("collection_remittances_mandate_not_editable", (await lateDocument.ReadJsonAsync()).RuleCode());
        Assert.Equal("collection_remittances_mandate_not_activatable", (await lateActivation.ReadJsonAsync()).RuleCode());
        Assert.Equal("application/pdf", printed.Content.Headers.ContentType?.MediaType);
        Assert.Equal("REVOKED", Text((await shown.ReadJsonAsync()).GetProperty("data"), "status"));
    }

    [Fact]
    public async Task Mandate_RefusesInvalidData()
    {
        var world = await factory.SeedPurchasesWorldAsync("CrMandateRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Debitore Due", country: "IT");
        using var first = await client.PostAsJsonAsync(Mandates, Form(customer, reference: "RIF-1"));

        using var empty = await client.PostAsJsonAsync(Mandates, new { });
        using var invalid = await client.PostAsJsonAsync(Mandates, new
        {
            customer_id = customer,
            scheme_type = "X",
            creditor_identifier = CreditorId,
            debtor_iban = ItIban,
            debtor_name = "D",
            sequence_type = "Y",
            signed_at = Today.AddDays(1).Day(),
            esr_qrr_reference_prefix = "A1",
            ebill_transition_status = "Z",
        });
        using var taken = await client.PostAsJsonAsync(Mandates, Form(customer, reference: "RIF-1"));
        using var stranger = await client.PostAsJsonAsync(Mandates, Form(Guid.NewGuid()));
        using var noAccount = await client.PostAsJsonAsync(Mandates, new { customer_id = customer, company_bank_account_id = Guid.NewGuid(), scheme_type = "SEPA_SDD_CORE", creditor_identifier = CreditorId, debtor_iban = ItIban, debtor_name = "D" });
        using var badIban = await client.PostAsJsonAsync(Mandates, Form(customer, iban: "IT00X"));
        using var badCreditor = await client.PostAsJsonAsync(Mandates, Form(customer, creditor: "DE00ZZZ09999999999"));
        using var swiss = await client.PostAsJsonAsync(Mandates, Form(customer, scheme: "CH_LSV_PLUS", creditor: "NAB01"));
        using var prohibited = await client.PutAtAsync($"{Mandates}/{(await first.ReadJsonAsync()).GetProperty("data").Id()}", new { unique_mandate_reference = "X" });
        using var missing = await client.GetAtAsync($"{Mandates}/{Guid.NewGuid()}");

        (await empty.ReadJsonAsync()).AssertErrors("customer_id", "scheme_type", "creditor_identifier", "debtor_iban", "debtor_name");
        (await invalid.ReadJsonAsync()).AssertErrors("scheme_type", "sequence_type", "signed_at", "esr_qrr_reference_prefix", "ebill_transition_status");
        Assert.Equal("collection_remittances_reference_taken", (await taken.ReadJsonAsync()).RuleCode());
        Assert.Equal("collection_remittances_customer_not_found", (await stranger.ReadJsonAsync()).RuleCode());
        Assert.Equal("collection_remittances_bank_account_not_found", (await noAccount.ReadJsonAsync()).RuleCode());
        Assert.Equal("collection_remittances_invalid_iban", (await badIban.ReadJsonAsync()).RuleCode());
        Assert.Equal("collection_remittances_invalid_creditor_identifier", (await badCreditor.ReadJsonAsync()).RuleCode());
        Assert.Equal("collection_remittances_swiss_debtor_iban_required", (await swiss.ReadJsonAsync()).RuleCode());
        (await prohibited.ReadJsonAsync()).AssertErrors("unique_mandate_reference");
        Assert.Equal("collection_remittances_mandate_not_found", (await missing.ReadJsonAsync()).RuleCode());
    }

    [Fact]
    public async Task Mandates_AreFilteredAndGuardedByTenantAndLevel()
    {
        var world = await factory.SeedPurchasesWorldAsync("CrMandateScopeA");
        var other = await factory.SeedPurchasesWorldAsync("CrMandateScopeB");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Debitore Tre", country: "CH");
        var account = await factory.InGlobalScopeAsync(async ctx =>
        {
            var bank = new BankAccount("Bank", ChIban);
            bank.AssignTenant(world.Tenant);
            _ = ctx.Set<BankAccount>().Add(bank);
            _ = await ctx.SaveChangesAsync();
            return bank.Id;
        });
        using var created = await owner.PostAsJsonAsync(Mandates, new { customer_id = customer, company_bank_account_id = account, scheme_type = "CH_LSV_PLUS", creditor_identifier = "nab 01", debtor_iban = ChIban, debtor_name = "Muster AG", debtor_bic = " pofichbe ", unique_mandate_reference = "LSV-1" });
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();

        using var listed = await owner.GetAtAsync($"{Mandates}?q=muster&scheme_type=CH_LSV_PLUS&status=DRAFT&sequence_type=FRST&customer_id={customer}");
        using var none = await owner.GetAtAsync($"{Mandates}?customer_id=nope");
        using var values = await owner.GetAtAsync($"{Mandates}?grid_values=status");
        using var cross = await stranger.GetAtAsync($"{Mandates}/{id}");
        using var foreignList = await stranger.GetAtAsync(Mandates);
        using var denied = await reader.PostAsJsonAsync(Mandates, Form(customer));

        var row = Assert.Single((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(("NAB01", "POFICHBE"), (Text(row, "creditor_identifier"), Text(row, "debtor_bic")));
        Assert.Empty((await none.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, cross.StatusCode);
        Assert.Empty((await foreignList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        var owned = await factory.InGlobalScopeAsync(ctx => ctx.Set<DirectDebitMandate>().IgnoreQueryFilters().Where(m => m.TenantId == world.Tenant).CountAsync());
        Assert.Equal(1, owned);
    }

    private static string? Text(JsonElement row, string name) => row.GetProperty(name).GetString();

    private static object Form(Guid customer, string? reference = null, string scheme = "SEPA_SDD_CORE", string iban = ItIban, string creditor = CreditorId) => new
    {
        customer_id = customer,
        unique_mandate_reference = reference,
        scheme_type = scheme,
        creditor_identifier = creditor,
        debtor_iban = iban,
        debtor_name = "Debitore Uno",
    };

    private static async Task<HttpResponseMessage> UploadAsync(HttpClient client, string path, string name)
    {
        using var form = new MultipartFormDataContent { { new ByteArrayContent("%PDF-test"u8.ToArray()), "document", name } };
        return await client.PostAsync(new Uri(path + "/document", UriKind.Relative), form);
    }
}
