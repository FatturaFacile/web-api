// <copyright file="CustomsProcessingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Submission, cancellation and the trade compliance routes of customs, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CustomsProcessingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Declarations = CustomsTestSupport.Root + "/declarations";
    private const string Dashboard = CustomsTestSupport.Root + "/trade-compliance/dashboard";

    /// <summary>Only a validated declaration is submitted; an accepted one can no longer be cancelled.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Submit_SendsAValidatedDeclarationThroughTheLocalChannel()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsSubmit");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await SaveSettingsAsync(client, "local");
        var id = await CreateAsync(client, CustomsTestSupport.ImportBody(world.Customer));

        using var early = await client.PostAtAsync($"{Declarations}/{id}/submit");
        using var validated = await client.PostAtAsync($"{Declarations}/{id}/validate");
        using var message = await client.GetAtAsync($"{Declarations}/{id}/message");
        using var submitted = await client.PostAtAsync($"{Declarations}/{id}/submit");
        using var cancelled = await client.PostAtAsync($"{Declarations}/{id}/cancel");
        var messages = await factory.InGlobalScopeAsync(ctx => ctx.Set<CustomsGatewayMessage>().IgnoreQueryFilters().CountAsync(m => m.DeclarationId == id));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal("validated", (await validated.DataAsync()).GetProperty("status").GetString());
        Assert.Contains("goodsDeclarations", await message.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        var data = await submitted.DataAsync();
        Assert.Equal("accepted", data.GetProperty("status").GetString());
        Assert.StartsWith("LOCAL", data.GetProperty("mrn").GetString(), StringComparison.Ordinal);
        Assert.Equal("local", data.GetProperty("gateway").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelled.StatusCode);
        Assert.Equal(2, messages);
    }

    /// <summary>Each channel builds its own payload; e-dec refuses to transmit and keeps what it tried to send.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Submit_FollowsTheChannelOfTheCompany()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsChannels");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await SaveSettingsAsync(client, "passar");
        var passar = await CreateAsync(client, CustomsTestSupport.ImportBody(world.Customer));
        using var checkedOnce = await client.PostAtAsync($"{Declarations}/{passar}/validate");
        using var passarMessage = await client.GetAtAsync($"{Declarations}/{passar}/message");
        using var passarSent = await client.PostAtAsync($"{Declarations}/{passar}/submit");

        await SaveSettingsAsync(client, "aida");
        var aida = await CreateAsync(client, CustomsTestSupport.ImportBody(world.Customer));
        using var checkedTwice = await client.PostAtAsync($"{Declarations}/{aida}/validate");
        using var aidaMessage = await client.GetAtAsync($"{Declarations}/{aida}/message");
        using var aidaSent = await client.PostAtAsync($"{Declarations}/{aida}/submit");

        await SaveSettingsAsync(client, "edec");
        var edec = await CreateAsync(client, CustomsTestSupport.ImportBody(world.Customer));
        using var checkedAgain = await client.PostAtAsync($"{Declarations}/{edec}/validate");
        using var edecSent = await client.PostAtAsync($"{Declarations}/{edec}/submit");
        var kept = await factory.InGlobalScopeAsync(ctx => ctx.Set<CustomsGatewayMessage>().IgnoreQueryFilters().CountAsync(m => m.DeclarationId == edec));

        Assert.Contains("passarDeclaration", await passarMessage.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        var first = await passarSent.DataAsync();
        Assert.Equal("passar", first.GetProperty("customs_regime").GetString());
        Assert.Contains("CH", first.GetProperty("mrn").GetString(), StringComparison.Ordinal);
        Assert.Equal("application/json", aidaMessage.Content.Headers.ContentType?.MediaType);
        Assert.Equal("aida", (await aidaSent.DataAsync()).GetProperty("gateway").GetString());
        Assert.Equal(HttpStatusCode.BadGateway, edecSent.StatusCode);
        Assert.Equal(1, kept);
    }

    /// <summary>A draft is cancelled once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Cancel_WithdrawsADraftOnce()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsCancel");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, CustomsTestSupport.ImportBody(world.Customer));

        using var cancelled = await client.PostAtAsync($"{Declarations}/{id}/cancel");
        using var again = await client.PostAtAsync($"{Declarations}/{id}/cancel");

        var data = await cancelled.DataAsync();
        Assert.Equal("cancelled", data.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("workflow_stage").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
    }

    /// <summary>A transit is submitted, printed and discharged; other declarations have no transit sheet.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Transit_IsSubmittedPrintedAndDischarged()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsTransit");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, new
        {
            declaration_type = "transit",
            transit_document_type = "T1",
            transit_deadline_on = "2020-01-01",
            customs_office_number = "CH001251",
            dispatch_country = "IT",
            destination_country = "DE",
            items = new[] { CustomsTestSupport.Line("Screws") },
        });
        var import = await CreateAsync(client, CustomsTestSupport.ImportBody(world.Customer));

        using var message = await client.GetAtAsync($"{Declarations}/{id}/message");
        using var overdue = await client.GetAtAsync(Dashboard);
        using var sheet = await client.GetAtAsync($"{Declarations}/{id}/transit-sheet?language=it_de");
        using var checkedOnce = await client.PostAtAsync($"{Declarations}/{id}/validate");
        using var submitted = await client.PostAtAsync($"{Declarations}/{id}/submit");
        using var discharged = await client.PostAtAsync($"{Declarations}/{id}/transit-discharge");
        using var closed = await client.GetAtAsync($"{Declarations}/{id}/transit-sheet");
        using var noSheet = await client.GetAtAsync($"{Declarations}/{import}/transit-sheet");
        using var noDischarge = await client.PostAtAsync($"{Declarations}/{import}/transit-discharge");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, message.StatusCode);
        Assert.Equal(1, (await overdue.DataAsync()).GetProperty("transit_overdue").GetInt32());
        Assert.Equal("application/pdf", sheet.Content.Headers.ContentType?.MediaType);
        Assert.Equal("accepted", (await submitted.DataAsync()).GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, (await discharged.DataAsync()).GetProperty("transit_discharged_at").ValueKind);
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noSheet.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noDischarge.StatusCode);
    }

    /// <summary>Invoices are linked by hand or by reference, and the documents print them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Invoices_AreLinkedAndPrinted()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsInvoices");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await factory.SeedDraftInvoiceAsync(world.Tenant, world.Customer);
        var referenced = await factory.SeedDraftInvoiceAsync(world.Tenant, world.Customer);
        var number = await factory.InGlobalScopeAsync(ctx => ctx.Invoices.IgnoreQueryFilters().Where(i => i.Id == referenced).Select(i => i.InvoiceNumber).SingleAsync());
        var id = await CreateAsync(client, CustomsTestSupport.ImportBody(world.Customer));
        using var referencedSaved = await client.PutJsonAsync($"{Declarations}/{id}", new { trader_reference = number });

        using var linked = await client.PostJsonAsync($"{Declarations}/{id}/invoices", new { invoice_ids = new[] { invoice } });
        using var automatic = await client.PostAtAsync($"{Declarations}/{id}/invoices/auto-link");
        using var repeated = await client.PostAtAsync($"{Declarations}/{id}/invoices/auto-link");
        using var unknown = await client.PostJsonAsync($"{Declarations}/{id}/invoices", new { invoice_ids = new[] { Guid.NewGuid() } });
        using var malformed = await client.PostJsonAsync($"{Declarations}/{id}/invoices", new { invoice_ids = new[] { "x" } });
        using var empty = await client.PostJsonAsync($"{Declarations}/{id}/invoices", new { });
        using var proForma = await client.GetAtAsync($"{Declarations}/{id}/pro-forma?language=it_fr");
        using var packing = await client.GetAtAsync($"{Declarations}/{id}/packing-list");
        using var copy = await client.GetAtAsync($"{Declarations}/{id}/pdf");
        using var language = await client.GetAtAsync($"{Declarations}/{id}/pro-forma?language=en_it");

        Assert.Equal(1, (await linked.DataAsync()).GetProperty("invoices").GetArrayLength());
        Assert.Equal(1, (await automatic.DataAsync()).GetProperty("linked").GetInt32());
        Assert.Equal(0, (await repeated.DataAsync()).GetProperty("linked").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        foreach (var file in new[] { proForma, packing, copy })
        {
            Assert.Equal(HttpStatusCode.OK, file.StatusCode);
            Assert.Equal("application/pdf", file.Content.Headers.ContentType?.MediaType);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, language.StatusCode);
    }

    /// <summary>The MRN is unique, and an accepted export without its decision is listed as lacking proof.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Mrn_IsAssignedAndTheDashboardListsMissingProof()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsMrn");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var export = await CreateAsync(client, new { declaration_type = "export", consignee_contact_id = world.Customer });
        var other = await CreateAsync(client, new { declaration_type = "export" });
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var declaration = await ctx.Set<CustomsDeclaration>().IgnoreQueryFilters().SingleAsync(d => d.Id == export);
            declaration.Status = CustomsDeclarationStatuses.Accepted;
            return await ctx.SaveChangesAsync();
        });

        using var assigned = await client.PostJsonAsync($"{Declarations}/{export}/mrn", new { mrn = " 26ch12345678901234 " });
        using var taken = await client.PostJsonAsync($"{Declarations}/{other}/mrn", new { mrn = "26CH12345678901234" });
        using var invalid = await client.PostJsonAsync($"{Declarations}/{other}/mrn", new { mrn = "short" });
        using var missing = await client.PostJsonAsync($"{Declarations}/{other}/mrn", new { });
        using var proof = await client.GetAtAsync($"{Declarations}/{export}/export-proof");
        using var dashboard = await client.GetAtAsync(Dashboard);

        Assert.Equal("26CH12345678901234", (await assigned.DataAsync()).GetProperty("mrn").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.False((await proof.DataAsync()).GetProperty("has_proof").GetBoolean());
        var numbers = await dashboard.DataAsync();
        Assert.Equal(2, numbers.GetProperty("by_direction").GetProperty("export").GetInt32());
        Assert.Equal(1, numbers.GetProperty("by_stage").GetProperty("cleared").GetInt32());
        Assert.Equal(export, numbers.GetProperty("missing_evv")[0].GetProperty("declaration_id").GetGuid());
    }

    /// <summary>Unknown declarations are not found and members without the module are denied.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_AreGuarded()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsProcessingGuard");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "CustomsProcessingDenied", TenantRoles.Member, "deny:customs");
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        var unknown = $"{Declarations}/{Guid.NewGuid()}";

        using var submit = await client.PostAtAsync(unknown + "/submit");
        using var cancel = await client.PostAtAsync(unknown + "/cancel");
        using var proof = await client.GetAtAsync(unknown + "/export-proof");
        using var pdf = await client.GetAtAsync(unknown + "/pdf");
        using var forbidden = await denied.GetAtAsync(Dashboard);

        Assert.Equal(HttpStatusCode.NotFound, submit.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, cancel.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, proof.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, pdf.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private static async Task<Guid> CreateAsync(HttpClient client, object body)
    {
        using var created = await client.PostJsonAsync(Declarations, body);
        return CustomsTestSupport.Id(await created.DataAsync(HttpStatusCode.Created));
    }

    private static async Task SaveSettingsAsync(HttpClient client, string channel)
    {
        using var saved = await client.PutJsonAsync(CustomsTestSupport.Root + "/settings", new
        {
            channel,
            trader_identification_number = "CHE123456789",
            declarant_number = 1,
            declarant_name = "Spedizioni SA",
            declarant_street = "Via Dogana 1",
            declarant_postal_code = "6830",
            declarant_city = "Chiasso",
            declarant_country = "CH",
        });
        _ = await saved.DataAsync();
    }
}
