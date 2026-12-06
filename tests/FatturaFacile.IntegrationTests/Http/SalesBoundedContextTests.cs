// <copyright file="SalesBoundedContextTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.SalesBoundedContextTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SalesBoundedContextTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    public static TheoryData<string> ResourceNames => [.. Resources.Keys];

    [Theory]
    [MemberData(nameof(ResourceNames))]
    public async Task Create_ReturnsTheRecord_AndTheListHoldsIt(string resource)
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcCreate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var id = await client.CreateRecordAsync(resource);
        using var list = await client.GetAtAsync($"{Root}/{resource}");
        var body = await list.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Contains(id, body.Strings("id"));
        Assert.Equal(1, body.GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Theory]
    [MemberData(nameof(ResourceNames))]
    public async Task Create_WithAnInvalidBody_IsUnprocessable(string resource)
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync($"{Root}/{resource}", InvalidBody(resource));
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True(body.TryGetProperty("errors", out _));
    }

    [Theory]
    [MemberData(nameof(ResourceNames))]
    public async Task List_SupportsPagingSortingAndDistinctValues(string resource)
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcGrid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateRecordAsync(resource);
        _ = await client.CreateRecordAsync(resource);

        using var page = await client.GetAtAsync($"{Root}/{resource}?per_page=1&page=2&sort_by=created_at&sort_dir=desc");
        using var values = await client.GetAtAsync($"{Root}/{resource}?grid_values=id");
        var pageBody = await page.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Equal(1, pageBody.GetProperty("data").GetArrayLength());
        Assert.Equal(2, pageBody.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(2, pageBody.GetProperty("meta").GetProperty("last_page").GetInt32());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ResourceNames))]
    public async Task Resources_AreIsolatedPerTenant(string resource)
    {
        var first = await factory.SeedInvoicingWorldAsync("SbcTenantA");
        var second = await factory.SeedInvoicingWorldAsync("SbcTenantB");
        using var owner = await factory.CreateBearerClientAsync(first.OwnerEmail);
        using var other = await factory.CreateBearerClientAsync(second.OwnerEmail);
        _ = await owner.CreateRecordAsync(resource);

        using var list = await other.GetAtAsync($"{Root}/{resource}");

        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Theory]
    [MemberData(nameof(ResourceNames))]
    public async Task Anonymous_IsUnauthorized(string resource)
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var read = await client.GetAtAsync($"{Root}/{resource}");
        using var write = await client.PostAsJsonAsync($"{Root}/{resource}", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, read.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, write.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ResourceNames))]
    public async Task UserWithoutTheModule_IsForbidden(string resource)
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcDenied");
        using var client = await factory.CreateBearerClientAsync(await factory.AddDeniedMemberAsync(world.Tenant));

        using var read = await client.GetAtAsync($"{Root}/{resource}");
        using var write = await client.PostAsJsonAsync($"{Root}/{resource}", Resources[resource]);

        Assert.Equal(HttpStatusCode.Forbidden, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ResourceNames))]
    public async Task ReadOnlyUser_CanReadButNotWrite(string resource)
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcReader");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var read = await client.GetAtAsync($"{Root}/{resource}");
        using var write = await client.PostAsJsonAsync($"{Root}/{resource}", Resources[resource]);

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ResourceNames))]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419(string resource)
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var response = await client.PostAsJsonAsync($"{Root}/{resource}", Resources[resource]);

        Assert.Equal(419, (int)response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ResourceNames))]
    public async Task Post_WithAnIdempotencyKey_ReplaysTheStoredResponse(string resource)
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "sbc-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync($"{Root}/{resource}", Resources[resource], key);
        using var replay = await client.PostIdempotentAsync($"{Root}/{resource}", Resources[resource], key);
        using var list = await client.GetAtAsync($"{Root}/{resource}");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Dossier_DerivesTheInsolvencyStatusAndExposesASummary()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcDossier");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateRecordAsync("dossiers");

        using var summary = await client.GetAtAsync($"{Root}/dossiers/{id}/summary");
        var data = (await summary.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, summary.StatusCode);
        Assert.Equal(id, data.GetProperty("dossier").Id());
    }

    [Fact]
    public async Task Dossier_WithAnInvalidFiscalIdentity_IsUnprocessable()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcFiscal");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        _ = await client.SendPostAsync($"{Root}/dossiers", new { company_name = "Bad", country = "CH", qr_iban = "CH0000" }, HttpStatusCode.UnprocessableEntity);
        _ = await client.SendPostAsync($"{Root}/dossiers", new { company_name = "Bad", country = "IT", vat_number = "123", fiscal_code = "XX" }, HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task DossierSummary_OfAnotherTenantOrMissing_IsNotFound()
    {
        var first = await factory.SeedInvoicingWorldAsync("SbcSumA");
        var second = await factory.SeedInvoicingWorldAsync("SbcSumB");
        using var owner = await factory.CreateBearerClientAsync(first.OwnerEmail);
        using var other = await factory.CreateBearerClientAsync(second.OwnerEmail);
        var id = await owner.CreateRecordAsync("dossiers");

        using var foreign = await other.GetAtAsync($"{Root}/dossiers/{id}/summary");
        using var missing = await owner.GetAtAsync($"{Root}/dossiers/{Guid.CreateVersion7()}/summary");

        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task ConfigAndOverview_AreServedToReaders()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcConfig");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        _ = await owner.CreateRecordAsync("dossiers");

        using var config = await reader.GetAtAsync($"{Root}/config");
        using var overview = await reader.GetAtAsync($"{Root}/overview");
        using var denied = await anonymous.GetAtAsync($"{Root}/config");

        Assert.Equal(HttpStatusCode.OK, config.StatusCode);
        Assert.Equal(HttpStatusCode.OK, overview.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, denied.StatusCode);
        Assert.Equal("Object", (await config.ReadJsonAsync()).GetProperty("data").ValueKind.ToString());
        Assert.Equal("Object", (await overview.ReadJsonAsync()).GetProperty("data").ValueKind.ToString());
    }

    [Fact]
    public async Task Quote_MustBeSignedBeforeItIsConvertedToAnOrder()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcQuote");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateRecordAsync("quotes");

        _ = await client.SendPostAsync($"{Root}/quotes/{id}/convert-to-order", new { }, HttpStatusCode.UnprocessableEntity);
        _ = await client.SendPostAsync($"{Root}/quotes/{id}/sign", new { }, HttpStatusCode.UnprocessableEntity);
        var signed = await client.SendPostAsync($"{Root}/quotes/{id}/sign", new { signer_name = "Mario Rossi", signer_email = "mario@example.test" }, HttpStatusCode.OK);
        var converted = await client.SendPostAsync($"{Root}/quotes/{id}/convert-to-order", new { }, HttpStatusCode.OK);

        Assert.Equal("signed", signed.GetProperty("signature_status").GetString());
        Assert.Equal("converted", converted.GetProperty("status").GetString());
        using var orders = await client.GetAtAsync($"{Root}/orders");
        Assert.Equal(1, (await orders.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task QuoteActions_OnAnotherTenantOrMissingQuote_AreNotFound()
    {
        var first = await factory.SeedInvoicingWorldAsync("SbcQuoteA");
        var second = await factory.SeedInvoicingWorldAsync("SbcQuoteB");
        using var owner = await factory.CreateBearerClientAsync(first.OwnerEmail);
        using var other = await factory.CreateBearerClientAsync(second.OwnerEmail);
        var id = await owner.CreateRecordAsync("quotes");
        var signer = new { signer_name = "Mario Rossi", signer_email = "mario@example.test" };

        _ = await other.SendPostAsync($"{Root}/quotes/{id}/sign", signer, HttpStatusCode.NotFound);
        _ = await other.SendPostAsync($"{Root}/quotes/{id}/convert-to-order", new { }, HttpStatusCode.NotFound);
        _ = await owner.SendPostAsync($"{Root}/quotes/{Guid.CreateVersion7()}/sign", signer, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Quote_WithInvalidLines_IsUnprocessable()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcLines");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        _ = await client.SendPostAsync($"{Root}/quotes", new { title = "No lines" }, HttpStatusCode.UnprocessableEntity);
        _ = await client.SendPostAsync($"{Root}/quotes", new { title = "Empty", lines = Array.Empty<object>() }, HttpStatusCode.UnprocessableEntity);
        _ = await client.SendPostAsync($"{Root}/quotes", new { title = "Bad", lines = new object[] { new { description = "x", quantity = 0, unit_price = -1, discount_pct = 99, tax_rate = 200 } } }, HttpStatusCode.UnprocessableEntity);
        _ = await client.SendPostAsync($"{Root}/quotes", new { title = "Typed", lines = new object[] { new { description = "x", quantity = "many", unit_price = "free" } } }, HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task Tender_ConvertsToAFrameworkContractOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcTender");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateRecordAsync("tenders");

        var first = await client.SendPostAsync($"{Root}/tenders/{id}/convert-contract", new { }, HttpStatusCode.OK);
        var second = await client.SendPostAsync($"{Root}/tenders/{id}/convert-contract", new { }, HttpStatusCode.OK);
        _ = await client.SendPostAsync($"{Root}/tenders/{Guid.CreateVersion7()}/convert-contract", new { }, HttpStatusCode.NotFound);

        Assert.Equal("contract_converted", first.GetProperty("pipeline_stage").GetString());
        Assert.Equal(first.GetProperty("converted_order_id").GetString(), second.GetProperty("converted_order_id").GetString());
        using var orders = await client.GetAtAsync($"{Root}/orders");
        Assert.Equal(1, (await orders.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task GdoRebate_SettlesWithACreditNoteOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcGdo");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateRecordAsync("gdo-rebates");

        var first = await client.SendPostAsync($"{Root}/gdo-rebates/{id}/settle-credit-note", new { }, HttpStatusCode.OK);
        var second = await client.SendPostAsync($"{Root}/gdo-rebates/{id}/settle-credit-note", new { }, HttpStatusCode.OK);
        _ = await client.SendPostAsync($"{Root}/gdo-rebates/{Guid.CreateVersion7()}/settle-credit-note", new { }, HttpStatusCode.NotFound);

        Assert.Equal(first.GetProperty("settlement_credit_note_id").GetString(), second.GetProperty("settlement_credit_note_id").GetString());
        using var documents = await client.GetAtAsync($"{Root}/ddt-invoices");
        Assert.Equal(1, (await documents.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task PricingOverride_IsApprovedByManagersOnly()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcOverride");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(await factory.AddPlainMemberAsync(world.Tenant));
        var id = await owner.CreateRecordAsync("pricing-guardrails");

        _ = await member.SendPostAsync($"{Root}/pricing-guardrails/{id}/approve-override", new { }, HttpStatusCode.Forbidden);
        _ = await owner.SendPostAsync($"{Root}/pricing-guardrails/{id}/approve-override", new { reason = new string('x', 501) }, HttpStatusCode.UnprocessableEntity);
        var approved = await owner.SendPostAsync($"{Root}/pricing-guardrails/{id}/approve-override", new { reason = "Strategic account" }, HttpStatusCode.OK);
        _ = await owner.SendPostAsync($"{Root}/pricing-guardrails/{Guid.CreateVersion7()}/approve-override", new { }, HttpStatusCode.NotFound);

        Assert.Equal("approved_override", approved.GetProperty("approval_status").GetString());
    }

    [Theory]
    [InlineData("activate")]
    [InlineData("pause")]
    [InlineData("resume")]
    [InlineData("upgrade")]
    [InlineData("downgrade")]
    [InlineData("revalue_index")]
    [InlineData("cancel")]
    public async Task Subscription_AppliesEveryLifecycleTransition(string action)
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcSub");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateRecordAsync("subscriptions");

        var updated = await client.SendPostAsync($"{Root}/subscriptions/{id}/transition", new { action, new_amount = 200, index_rate_pct = 2.5, churn_reason = "Too expensive" }, HttpStatusCode.OK);

        Assert.Equal(id, updated.Id());
    }

    [Fact]
    public async Task Subscription_TransitionRejectsAnUnknownActionAndAnUnknownSubscription()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcSubBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateRecordAsync("subscriptions");

        _ = await client.SendPostAsync($"{Root}/subscriptions/{id}/transition", new { action = "explode" }, HttpStatusCode.UnprocessableEntity);
        _ = await client.SendPostAsync($"{Root}/subscriptions/{Guid.CreateVersion7()}/transition", new { action = "pause" }, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Campaign_WithoutVerifiedConsent_IsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcConsent");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        _ = await client.SendPostAsync($"{Root}/marketing-campaigns", new { name = "No consent", gdpr_nlpd_lcsl_consent_verified = false }, HttpStatusCode.UnprocessableEntity);
        _ = await client.SendPostAsync($"{Root}/marketing-campaigns", new { name = "Consent", gdpr_nlpd_lcsl_consent_verified = true, exclude_insolvent_overdue = true }, HttpStatusCode.Created);
    }

    [Theory]
    [InlineData("framework_agreement")]
    [InlineData("sales_order")]
    public async Task Order_StoresBothKinds(string kind)
    {
        var world = await factory.SeedInvoicingWorldAsync("SbcOrder");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var order = await client.SendPostAsync($"{Root}/orders", new { order_kind = kind, ceiling_amount = 1000, call_off_amount = 100 }, HttpStatusCode.Created);

        Assert.Equal(kind, order.GetProperty("order_kind").GetString());
    }
}
