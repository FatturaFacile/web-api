// <copyright file="InvoicingQuotesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoicingQuotesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InvoicingDocumentsTestSupport.QuotesRoot;

    [Fact]
    public async Task StoreShowAndIndex_ReuseTheQuoteHandlers()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root, QuotesTestSupport.Body(contact));
        var body = (await created.ReadJsonAsync()).GetProperty("data");
        using var show = await client.GetAtAsync($"{Root}/{body.Id()}");
        using var list = await client.GetAtAsync(Root);
        using var filtered = await client.GetAtAsync(Root + "?status=sent");
        using var values = await client.GetAtAsync(Root + "?grid_values=status");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith($"/api/v1/invoicing/quotes/{body.Id()}", created.Headers.Location!.AbsolutePath, StringComparison.Ordinal);
        Assert.Equal(("QT-2026-0001", "draft"), (body.GetProperty("quote_number").GetString(), body.GetProperty("status").GetString()));
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal("Acme", (await show.ReadJsonAsync()).GetProperty("data").GetProperty("contact").GetProperty("name").GetString());
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(0, (await filtered.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("status", (await values.ReadJsonAsync()).GetProperty("meta").GetProperty("column").GetString());
    }

    [Fact]
    public async Task Store_WithInvalidFields_ReportsEveryError_AndShowOfAnUnknownQuoteIsNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotes");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var unknown = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("contact_id"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task SubmitForApproval_MovesADraftToPendingApprovalInManualMode()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateQuoteAsync(contact)).Id();

        using var response = await client.PostAsJsonAsync($"{Root}/{id}/submit-for-approval", new { });
        var body = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("pending_approval", body.GetProperty("quote").GetProperty("status").GetString());
        Assert.Equal("manual", body.GetProperty("approval_mode").GetString());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("workflow_instance_id").ValueKind);
        Assert.Equal(id, body.GetProperty("quote").Id());
    }

    [Fact]
    public async Task SubmitForApproval_OfAnAcceptedOrUnknownQuote_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateQuoteAsync(contact)).Id();
        _ = await client.PatchQuoteAsync(id, new { status = "accepted" });

        using var accepted = await client.PostAsJsonAsync($"{Root}/{id}/submit-for-approval", new { });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.CreateVersion7()}/submit-for-approval", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, accepted.StatusCode);
        Assert.True((await accepted.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Approve_StoresTheApproverAndTheTime()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.SubmittedQuoteAsync(contact);

        using var response = await client.PostAsJsonAsync($"{Root}/{id}/approve", new { });
        var body = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("approved", body.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, body.GetProperty("approved_by").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, body.GetProperty("approved_at").ValueKind);
    }

    [Fact]
    public async Task ApproveAndReject_AreForbiddenToNonManagers_AndRefusedOutsidePendingApproval()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var accountant = await factory.AddAccountantAsync(world.Tenant, "invq");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var nonManager = await factory.CreateBearerClientAsync(accountant);
        var pending = await owner.SubmittedQuoteAsync(contact);
        var draft = (await owner.CreateQuoteAsync(contact)).Id();

        using var approveAsAccountant = await nonManager.PostAsJsonAsync($"{Root}/{pending}/approve", new { });
        using var rejectAsAccountant = await nonManager.PostAsJsonAsync($"{Root}/{pending}/reject", new { });
        using var approveDraft = await owner.PostAsJsonAsync($"{Root}/{draft}/approve", new { });
        using var rejectDraft = await owner.PostAsJsonAsync($"{Root}/{draft}/reject", new { });
        using var approveUnknown = await owner.PostAsJsonAsync($"{Root}/{Guid.CreateVersion7()}/approve", new { });
        using var rejectUnknown = await owner.PostAsJsonAsync($"{Root}/{Guid.CreateVersion7()}/reject", new { });

        Assert.Equal(HttpStatusCode.Forbidden, approveAsAccountant.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, rejectAsAccountant.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, approveDraft.StatusCode);
        Assert.True((await approveDraft.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejectDraft.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, approveUnknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, rejectUnknown.StatusCode);
    }

    [Fact]
    public async Task Reject_AppendsTheReasonToTheNotes()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.SubmittedQuoteAsync(contact);

        using var response = await client.PostAsJsonAsync($"{Root}/{id}/reject", new { reason = "Too pricey" });
        var body = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("rejected", body.GetProperty("status").GetString());
        Assert.Equal("Thanks\nRejection reason: Too pricey", body.GetProperty("notes").GetString());
    }

    [Fact]
    public async Task Reject_WithoutABodyKeepsTheNotes()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.SubmittedQuoteAsync(contact);

        using var response = await client.PostAsync($"{Root}/{id}/reject", content: null);
        var body = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("rejected", "Thanks"), (body.GetProperty("status").GetString(), body.GetProperty("notes").GetString()));
    }

    [Fact]
    public async Task Reject_WithAnInvalidReason_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.SubmittedQuoteAsync(contact);

        using var tooLong = await client.PostAsJsonAsync($"{Root}/{id}/reject", new { reason = new string('x', 1001) });
        using var typed = await client.PostAsJsonAsync($"{Root}/{id}/reject", new { reason = 5 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.True((await tooLong.ReadJsonAsync()).HasError("reason"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.True((await typed.ReadJsonAsync()).HasError("reason"));
    }

    [Fact]
    public async Task Accept_SetsTheSignatureTimeAndConversionStillWorks()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateQuoteAsync(contact)).Id();

        using var response = await client.PostAsJsonAsync($"{Root}/{id}/accept", new { });
        var body = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("accepted", body.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, body.GetProperty("signed_at").ValueKind);
    }

    [Fact]
    public async Task Accept_RefusesAPendingQuoteAnExpiredValidityAndAnUnknownQuote()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var pending = await client.SubmittedQuoteAsync(contact);
        var overdue = (await client.CreateQuoteAsync(contact, "2026-01-01", "2026-01-02")).Id();

        using var notAllowed = await client.PostAsJsonAsync($"{Root}/{pending}/accept", new { });
        using var expired = await client.PostAsJsonAsync($"{Root}/{overdue}/accept", new { });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.CreateVersion7()}/accept", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAllowed.StatusCode);
        Assert.True((await notAllowed.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, expired.StatusCode);
        Assert.True((await expired.ReadJsonAsync()).HasError("quote"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Convert_CreatesAConfirmedSalesOrderLikeTheSalesRoute()
    {
        var world = await factory.SeedCatalogWorldAsync("InvQuotesConvert");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quoteId = (await client.CreateQuoteForConversionAsync(contact)).Id();
        using var approved = await client.PostAsJsonAsync($"{Root}/{quoteId}/accept", new { });

        using var response = await client.PostAsJsonAsync($"{Root}/{quoteId}/convert", new { });
        var order = (await response.ReadJsonAsync()).GetProperty("data");
        using var again = await client.PostAsJsonAsync($"{Root}/{quoteId}/convert", new { });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.CreateVersion7()}/convert", new { });

        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Matches(@"^SO-\d{4}-0001$", order.GetProperty("order_number").GetString());
        Assert.Equal(("confirmed", quoteId), (order.GetProperty("status").GetString(), order.GetProperty("quote_id").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }
}
