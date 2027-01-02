// <copyright file="SupplierSelfBillingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using FatturaFacile.Api.SupplierPortals;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.SupplierPortals;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;
using PurchaseOrderLine = FatturaFacile.Domain.Procurement.PurchaseOrderLine;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP integration tests of the self-billing of the supplier portal.</summary>
/// <param name="factory">The API factory.</param>
public sealed class SupplierSelfBillingTests(CustomerPortalTests.PortalApiFactory factory) : IClassFixture<CustomerPortalTests.PortalApiFactory>
{
    private const string Staff = "/api/v1/supplier-portal/self-billing";
    private const string Self = "/api/v1/supplier-self-service/self-billing";

    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.UtcNow);

    /// <summary>The Swiss credit procedure from the agreement to the document the supplier reads.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SwissCredit_IsAgreedGeneratedIssuedAndCancelled()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbCh");
        var supplier = await SupplierAsync(world.Tenant, "SB-CH1", "CH", "CHE-123.456.789");
        var outsider = await factory.AddSupplierAsync(world.Tenant, "SB-CH2");
        await ReceiptAsync(world.Tenant, supplier, world.Owner, 8.1m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var portal = await factory.SignInSupplierAsync(world, supplier);
        using var stranger = await factory.SignInSupplierAsync(world, outsider);

        using var forbidden = await reader.PostJsonAsync($"{Staff}/agreements", Agreement(supplier, "CH", "CHA"));
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        var agreement = await CreatedIdAsync(client, $"{Staff}/agreements", Agreement(supplier, "CH", "CHA"));
        using var samePrefix = await client.PostJsonAsync($"{Staff}/agreements", Agreement(outsider, "CH", "CHA"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, samePrefix.StatusCode);
        Assert.Equal(0, (await DataAsync(portal, $"{Self}/agreements")).GetArrayLength());

        Assert.Equal("PENDING_APPROVAL", await StepAsync(client, $"{Staff}/agreements/{agreement}/submit"));
        using var ownDecision = await client.PostJsonAsync($"{Staff}/agreements/{agreement}/approve", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, ownDecision.StatusCode);
        using var foreign = await stranger.PostJsonAsync($"{Self}/agreements/{agreement}/accept", new { accepted = true });
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        using var unconfirmed = await portal.PostJsonAsync($"{Self}/agreements/{agreement}/accept", new { accepted = false });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unconfirmed.StatusCode);
        using var accepted = await portal.PostJsonAsync($"{Self}/agreements/{agreement}/accept", new { accepted = true });
        Assert.True((await accepted.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("is_accepted").GetBoolean());
        using var twice = await portal.PostJsonAsync($"{Self}/agreements/{agreement}/accept", new { accepted = true });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        await AnotherAuthorAsync(agreement);
        Assert.Equal("ACTIVE", await StepAsync(client, $"{Staff}/agreements/{agreement}/approve"));

        var period = $"from={Day(Today.AddDays(-30))}&to={Day(Today)}";
        var sources = await DataAsync(client, $"{Staff}/sources?agreement_id={agreement}&{period}");
        Assert.Equal(1, sources[0].GetProperty("items").GetArrayLength());
        using var preview = await client.PostJsonAsync($"{Staff}/runs/preview", Run(agreement, generate: false));
        var dry = (await preview.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("50.00", dry.GetProperty("total_net").GetString());
        Assert.Equal("4.05", dry.GetProperty("total_tax").GetString());
        Assert.Equal("54.05", dry.GetProperty("total_gross").GetString());

        var run = await CreatedIdAsync(client, $"{Staff}/runs", Run(agreement, generate: true));
        var generated = await DataAsync(client, $"{Staff}/runs/{run}");
        Assert.Equal("GENERATED", generated.GetProperty("status").GetString());
        Assert.Equal(Number("CHA"), generated.GetProperty("document_number").GetString());
        Assert.False(string.IsNullOrEmpty(generated.GetProperty("payment_reference").GetString()));
        using var again = await client.PostJsonAsync($"{Staff}/runs", Run(agreement, generate: false));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        foreach (var (format, type) in new[] { ("xml", "application/xml"), ("pdf", "application/pdf"), ("json", "application/json") })
        {
            using var file = await client.GetAsync($"{Staff}/runs/{run}/download/{format}");
            Assert.Equal(type, file.Content.Headers.ContentType?.MediaType);
        }

        Assert.Equal(0, (await DataAsync(portal, $"{Self}/documents")).GetArrayLength());
        using var early = await portal.GetAsync($"{Self}/documents/{run}/download/pdf");
        Assert.Equal(HttpStatusCode.NotFound, early.StatusCode);
        Assert.Equal("ISSUED", await StepAsync(client, $"{Staff}/runs/{run}/issue"));
        Assert.Equal(1, (await DataAsync(portal, $"{Self}/documents")).GetArrayLength());
        Assert.Equal(1, (await DataAsync(portal, $"{Self}/documents/{run}")).GetProperty("lines").GetArrayLength());
        using var own = await portal.GetAsync($"{Self}/documents/{run}/download/pdf");
        Assert.Equal(HttpStatusCode.OK, own.StatusCode);
        using var other = await stranger.GetAsync($"{Self}/documents/{run}");
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        using var outcome = await client.PostJsonAsync($"{Staff}/runs/{run}/sdi-outcome", new { outcome = "DELIVERED" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outcome.StatusCode);

        using var cancelled = await client.PostJsonAsync($"{Staff}/runs/{run}/cancel", new { reason = "Wrong price" });
        var voided = (await cancelled.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("CANCELLED", voided.GetProperty("status").GetString());
        Assert.Equal(Number("CHA"), voided.GetProperty("document_number").GetString());
        Assert.NotEqual(0, (await DataAsync(client, $"{Staff}/runs/{run}/history")).GetArrayLength());
        Assert.NotEqual(0, (await DataAsync(client, $"{Staff}/agreements/{agreement}/history")).GetArrayLength());
        Assert.Equal(1, (await DataAsync(client, $"{Staff}/runs?agreement_id={agreement}")).GetArrayLength());

        Assert.Equal("SUSPENDED", await StepAsync(client, $"{Staff}/agreements/{agreement}/suspend", "Dispute"));
        Assert.Equal("ACTIVE", await StepAsync(client, $"{Staff}/agreements/{agreement}/resume"));
        Assert.Equal("TERMINATED", await StepAsync(client, $"{Staff}/agreements/{agreement}/terminate", "Ended"));
    }

    /// <summary>The Italian procedure: a released number is used again, and a document SDI holds is not cancelled.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ItalianInvoice_IsSentToSdiAndCancelledOnlyAfterRejection()
    {
        var sdi = await factory.SeedSdiWorldAsync("SbIt", "pec");
        var world = new CatalogWorld(sdi.Tenant, sdi.Foreign, Guid.NewGuid(), sdi.OwnerEmail, sdi.DeniedEmail, sdi.ReaderEmail);
        var supplier = await SupplierAsync(world.Tenant, "SB-IT1", "IT", "IT12345678903");
        await ReceiptAsync(world.Tenant, supplier, world.Owner, 22m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var draft = await CreatedIdAsync(client, $"{Staff}/agreements", Agreement(supplier, "IT", "ITB"));
        using var updated = await client.PutJsonAsync($"{Staff}/agreements/{draft}", Agreement(supplier, "IT", "ITA"));
        _ = await updated.ReadJsonExpectingAsync(HttpStatusCode.OK);
        using var removed = await client.DeleteAsync($"{Staff}/agreements/{draft}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);

        var agreement = await CreatedIdAsync(client, $"{Staff}/agreements", Agreement(supplier, "IT", "ITA"));
        using var evidence = new MultipartFormDataContent();
        using var signedOn = new StringContent(Day(Today));
        using var reference = new StringContent("Signed copy");
        using var scan = new ByteArrayContent("%PDF-1.4 signed"u8.ToArray());
        scan.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        evidence.Add(signedOn, "signed_on");
        evidence.Add(reference, "reference");
        evidence.Add(scan, "document", "signed.pdf");
        using var recorded = await client.PostAsync(new Uri($"{Staff}/agreements/{agreement}/acceptance", UriKind.Relative), evidence);
        _ = await recorded.ReadJsonExpectingAsync(HttpStatusCode.OK);
        using var signed = await client.GetAsync($"{Staff}/agreements/{agreement}/acceptance-document");
        Assert.Equal("application/pdf", signed.Content.Headers.ContentType?.MediaType);
        _ = await StepAsync(client, $"{Staff}/agreements/{agreement}/submit");
        await AnotherAuthorAsync(agreement);
        _ = await StepAsync(client, $"{Staff}/agreements/{agreement}/approve");

        var first = await CreatedIdAsync(client, $"{Staff}/runs", Run(agreement, generate: false));
        Assert.Equal("GENERATED", await StepAsync(client, $"{Staff}/runs/{first}/generate"));
        Assert.Equal("GENERATED", await StepAsync(client, $"{Staff}/runs/{first}/regenerate"));
        using var released = await client.PostJsonAsync($"{Staff}/runs/{first}/cancel", new { reason = "Too early" });
        Assert.Equal(JsonValueKind.Null, (await released.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("document_number").ValueKind);

        var run = await CreatedIdAsync(client, $"{Staff}/runs", Run(agreement, generate: true));
        var numbered = await DataAsync(client, $"{Staff}/runs/{run}");
        Assert.Equal(Number("ITA"), numbered.GetProperty("document_number").GetString());
        Assert.EndsWith(".xml", numbered.GetProperty("sdi").GetProperty("file_name").GetString(), StringComparison.Ordinal);

        using var refused = await client.PostJsonAsync($"{Staff}/runs/{run}/issue", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("FAILED", (await DataAsync(client, $"{Staff}/runs/{run}")).GetProperty("sdi").GetProperty("status").GetString());
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await ctx.Tenants.SingleAsync(t => t.Id == world.Tenant);
            tenant.ChooseSdiChannel("manual");
            return await ctx.SaveChangesAsync();
        });
        Assert.Equal("ISSUED", await StepAsync(client, $"{Staff}/runs/{run}/issue"));
        using var held = await client.PostJsonAsync($"{Staff}/runs/{run}/cancel", new { reason = "Mistake" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, held.StatusCode);
        using var unexplained = await client.PostJsonAsync($"{Staff}/runs/{run}/sdi-outcome", new { outcome = "REJECTED" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unexplained.StatusCode);
        using var rejected = await client.PostJsonAsync($"{Staff}/runs/{run}/sdi-outcome", new { outcome = "REJECTED", message = "00404" });
        _ = await rejected.ReadJsonExpectingAsync(HttpStatusCode.OK);
        Assert.Equal("CANCELLED", await StepAsync(client, $"{Staff}/runs/{run}/cancel", "Rejected by SDI"));
    }

    /// <summary>The daily pass bills a due agreement once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Scheduler_BillsADueAgreement()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbJob");
        var supplier = await SupplierAsync(world.Tenant, "SB-JOB", "CH", "CHE-123.456.789");
        await ReceiptAsync(world.Tenant, supplier, world.Owner, 8.1m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var portal = await factory.SignInSupplierAsync(world, supplier);
        var agreement = await CreatedIdAsync(client, $"{Staff}/agreements", Agreement(supplier, "CH", "JOB"));
        _ = await StepAsync(client, $"{Staff}/agreements/{agreement}/submit");
        using var accepted = await portal.PostJsonAsync($"{Self}/agreements/{agreement}/accept", new { accepted = true });
        _ = await accepted.ReadJsonExpectingAsync(HttpStatusCode.OK);
        await AnotherAuthorAsync(agreement);
        _ = await StepAsync(client, $"{Staff}/agreements/{agreement}/approve");

        var runner = factory.Services.GetRequiredService<SelfBillingRunner>();
        Assert.Equal(1, (await runner.RunAsync(CancellationToken.None))[world.Tenant]);
        Assert.Equal(0, (await runner.RunAsync(CancellationToken.None))[world.Tenant]);

        var runs = await DataAsync(client, $"{Staff}/runs?agreement_id={agreement}");
        Assert.Equal("SCHEDULED", runs[0].GetProperty("trigger").GetString());
        Assert.Equal("GENERATED", runs[0].GetProperty("status").GetString());
    }

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Number(string prefix) => string.Create(CultureInfo.InvariantCulture, $"{prefix}{Today.Year}/0001");

    private static object Agreement(Guid supplier, string regime, string prefix) => new
    {
        supplier_id = supplier,
        fiscal_regime = regime,
        document_type = string.Equals(regime, "IT", StringComparison.Ordinal) ? "TD01" : null,
        source_type = "RECEIPTS",
        frequency = "MONTHLY",
        effective_from = Day(Today.AddDays(-30)),
        series_prefix = prefix,
        series_yearly_reset = true,
        series_padding = 4,
        currency = "EUR",
        payment_terms_days = 30,
    };

    private static object Run(Guid agreement, bool generate) => new
    {
        agreement_id = agreement,
        period_from = Day(Today.AddDays(-30)),
        period_to = Day(Today),
        generate,
    };

    private static async Task<Guid> CreatedIdAsync(HttpClient client, string url, object body)
    {
        using var response = await client.PostJsonAsync(url, body);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").GetProperty("id").GetGuid();
    }

    private static async Task<string?> StepAsync(HttpClient client, string url, string? reason = null)
    {
        using var response = await client.PostJsonAsync(url, new { reason });
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("status").GetString();
    }

    private Task<int> AnotherAuthorAsync(Guid agreement)
    {
        // The owner of the test world writes the agreement; maker-checker needs it to look written by a colleague.
        var colleague = Guid.NewGuid();
        return factory.InGlobalScopeAsync(ctx => ctx.Set<SelfBillingAgreement>()
            .IgnoreQueryFilters()
            .Where(a => a.Id == agreement)
            .ExecuteUpdateAsync(set => set.SetProperty(a => a.CreatedBy, colleague).SetProperty(a => a.SubmittedBy, colleague)));
    }

    private async Task<Guid> SupplierAsync(Guid tenant, string code, string country, string vat)
    {
        var supplier = await factory.AddSupplierAsync(tenant, code);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var contactId = await ctx.Set<Supplier>().IgnoreQueryFilters().Where(s => s.Id == supplier).Select(s => s.ContactId).SingleAsync();
            var id = contactId ?? supplier;
            _ = await ctx.Contacts.IgnoreQueryFilters()
                .Where(c => c.Id == id)
                .ExecuteUpdateAsync(set => set.SetProperty(c => c.Country, country).SetProperty(c => c.VatNumber, vat).SetProperty(c => c.Iban, "CH9300762011623852957"));
            var italian = string.Equals(country, "IT", StringComparison.Ordinal);
            var (zip, city, region) = italian ? ("20100", "Milano", "MI") : ("6900", "Lugano", "TI");
            var address = new ContactAddress(id, "Via Fornitori 1", zip, city, country);
            address.SetLocation("Via Fornitori 1", null, zip, city, region, country);
            address.SetType(ContactAddressTypes.Billing);
            address.AssignTenant(tenant);
            ctx.Add(address);
            return await ctx.SaveChangesAsync();
        });
        return supplier;
    }

    private async Task ReceiptAsync(Guid tenant, Guid supplier, Guid user, decimal rate)
    {
        var order = await factory.AddProcurementOrderAsync(tenant, supplier, PurchaseOrderStatus.Sent);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var line = await ctx.Set<PurchaseOrderLine>().IgnoreQueryFilters().Where(l => l.PurchaseOrderId == order).Select(l => l.Id).SingleAsync();
            _ = await ctx.Set<PurchaseOrderLine>().IgnoreQueryFilters().Where(l => l.Id == line).ExecuteUpdateAsync(set => set.SetProperty(l => l.TaxRate, rate));
            var receipt = new PurchaseReceipt(order, "GR-" + Guid.NewGuid().ToString("N")[..8], Today, user);
            receipt.AssignTenant(tenant);
            var received = new PurchaseReceiptLine(receipt.Id, line, 5m, 5m, 0m);
            received.AssignTenant(tenant);
            ctx.Add(receipt);
            ctx.Add(received);
            return await ctx.SaveChangesAsync();
        });
    }
}
