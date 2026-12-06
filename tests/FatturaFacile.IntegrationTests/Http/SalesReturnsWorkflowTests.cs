// <copyright file="SalesReturnsWorkflowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SalesReturnsWorkflowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = SalesReturnsTestSupport.Root;

    [Fact]
    public async Task FullFlow_ApprovesReceivesAndCreditsTheReturn()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsFlow");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (invoice, created) = await client.RequestFromInvoiceWithInvoiceAsync(contact, 1m);

        var approved = await client.ActAsync(created.Id(), "approve");
        var received = await client.ActAsync(created.Id(), "receive");
        var credited = await client.ActAsync(created.Id(), "credit-note");
        var creditNote = await client.GetInvoiceAsync(credited.GetProperty("credit_note_id").GetString()!);
        var original = await client.GetInvoiceAsync(invoice.Id());

        Assert.Equal("approved", approved.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, approved.GetProperty("approved_at").ValueKind);
        Assert.Equal("received", received.GetProperty("status").GetString());
        Assert.Equal(1m, received.GetProperty("items")[0].GetProperty("quantity_received").AsDecimal());
        Assert.NotEqual(JsonValueKind.Null, received.GetProperty("received_at").ValueKind);
        Assert.Equal("credited", credited.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, credited.GetProperty("credited_at").ValueKind);
        Assert.Equal(("credit_note", invoice.Id(), "61.00"), (creditNote.GetProperty("invoice_type").GetString(), creditNote.GetProperty("related_invoice_id").GetString(), creditNote.GetProperty("total_gross").GetString()));
        Assert.Equal(invoice.Id(), original.Id());
    }

    [Fact]
    public async Task PartialReceipt_CreditsOnlyTheReceivedQuantity()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsPartial");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.RequestFromInvoiceAsync(contact, 2m);
        var lineId = created.GetProperty("items")[0].Id();
        _ = await client.ActAsync(created.Id(), "approve");

        var received = await client.ActAsync(created.Id(), "receive", new { items = new[] { new { id = lineId, quantity_received = 1m, condition = "damaged", restock = false } } });
        var credited = await client.ActAsync(created.Id(), "credit-note");
        var creditNote = await client.GetInvoiceAsync(credited.GetProperty("credit_note_id").GetString()!);

        var item = received.GetProperty("items")[0];
        Assert.Equal((1m, "damaged", false), (item.GetProperty("quantity_received").AsDecimal(), item.GetProperty("condition").GetString(), item.GetProperty("restock").GetBoolean()));
        Assert.Equal("61.00", creditNote.GetProperty("total_gross").GetString());
    }

    [Fact]
    public async Task Receive_WithInvalidLines_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsReceiveInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.RequestFromInvoiceAsync(contact, 1m);
        var lineId = created.GetProperty("items")[0].Id();
        _ = await client.ActAsync(created.Id(), "approve");

        using var unknown = await client.PostAtAsync($"{Root}/{created.Id()}/receive", new { items = new[] { new { id = Guid.CreateVersion7(), quantity_received = 1m } } });
        using var beyond = await client.PostAtAsync($"{Root}/{created.Id()}/receive", new { items = new[] { new { id = lineId, quantity_received = 2m } } });
        using var condition = await client.PostAtAsync($"{Root}/{created.Id()}/receive", new { items = new[] { new { id = lineId, quantity_received = 1m, condition = "bogus" } } });
        using var warehouse = await client.PostAtAsync($"{Root}/{created.Id()}/receive", new { warehouse_id = Guid.CreateVersion7() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.True((await unknown.ReadJsonAsync()).HasError("items.0.id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, beyond.StatusCode);
        Assert.True((await beyond.ReadJsonAsync()).HasError("items"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, condition.StatusCode);
        Assert.True((await condition.ReadJsonAsync()).HasError("items.0.condition"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, warehouse.StatusCode);
        Assert.True((await warehouse.ReadJsonAsync()).HasError("warehouse_id"));
    }

    [Fact]
    public async Task ApproveAndReceive_AreIdempotent()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsIdempotent");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.RequestFromInvoiceAsync(contact, 2m);

        var first = await client.ActAsync(created.Id(), "approve");
        var second = await client.ActAsync(created.Id(), "approve");
        var received = await client.ActAsync(created.Id(), "receive");
        var again = await client.ActAsync(created.Id(), "receive");

        Assert.Equal(first.GetProperty("approved_at").GetString(), second.GetProperty("approved_at").GetString());
        Assert.Equal("received", again.GetProperty("status").GetString());
        Assert.Equal(received.GetProperty("received_at").GetString(), again.GetProperty("received_at").GetString());
    }

    [Fact]
    public async Task Reject_RecordsTheReason_AndIsRepeatable()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsReject");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.RequestFromInvoiceAsync(contact);

        using var missing = await client.PostAtAsync($"{Root}/{created.Id()}/reject", new { });
        var rejected = await client.ActAsync(created.Id(), "reject", new { reason = "Outside the return window" });
        var again = await client.ActAsync(created.Id(), "reject", new { reason = "Outside the return window" });
        using var approve = await client.PostAtAsync($"{Root}/{created.Id()}/approve");
        using var cancel = await client.PostAtAsync($"{Root}/{created.Id()}/cancel");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("reason"));
        Assert.Equal(("rejected", "Outside the return window"), (rejected.GetProperty("status").GetString(), rejected.GetProperty("rejection_reason").GetString()));
        Assert.Equal("rejected", again.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, approve.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancel.StatusCode);
    }

    [Fact]
    public async Task Cancel_IsAllowedBeforeTheReceipt_AndRepeatable()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsCancel");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var requested = await client.RequestFromInvoiceAsync(contact);
        var approved = await client.RequestFromInvoiceAsync(contact);
        var received = await client.RequestFromInvoiceAsync(contact);
        _ = await client.ActAsync(approved.Id(), "approve");
        _ = await client.ActAsync(received.Id(), "approve");
        _ = await client.ActAsync(received.Id(), "receive");

        var first = await client.ActAsync(requested.Id(), "cancel");
        var again = await client.ActAsync(requested.Id(), "cancel");
        var fromApproved = await client.ActAsync(approved.Id(), "cancel");
        using var afterReceipt = await client.PostAtAsync($"{Root}/{received.Id()}/cancel");
        using var approveCancelled = await client.PostAtAsync($"{Root}/{requested.Id()}/approve");

        Assert.Equal("cancelled", first.GetProperty("status").GetString());
        Assert.Equal("cancelled", again.GetProperty("status").GetString());
        Assert.Equal("cancelled", fromApproved.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, afterReceipt.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, approveCancelled.StatusCode);
    }

    [Fact]
    public async Task InvalidTransitions_AreRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsTransitions");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.RequestFromInvoiceAsync(contact);

        using var receiveRequested = await client.PostAtAsync($"{Root}/{created.Id()}/receive");
        using var creditRequested = await client.PostAtAsync($"{Root}/{created.Id()}/credit-note");
        _ = await client.ActAsync(created.Id(), "approve");
        using var creditApproved = await client.PostAtAsync($"{Root}/{created.Id()}/credit-note");
        using var rejectApproved = await client.PostAtAsync($"{Root}/{created.Id()}/reject", new { reason = "Too late" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, receiveRequested.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, creditRequested.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, creditApproved.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejectApproved.StatusCode);
    }

    [Fact]
    public async Task CreditNote_WithNothingReceived_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsNothing");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.RequestFromInvoiceAsync(contact);
        var lineId = created.GetProperty("items")[0].Id();
        _ = await client.ActAsync(created.Id(), "approve");
        _ = await client.ActAsync(created.Id(), "receive", new { items = new[] { new { id = lineId, quantity_received = 0m } } });

        using var credit = await client.PostAtAsync($"{Root}/{created.Id()}/credit-note");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, credit.StatusCode);
        Assert.True((await credit.ReadJsonAsync()).HasError("items"));
    }

    [Fact]
    public async Task CreditNote_OfAReturnFromADeliveryNoteOnly_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsNoteCredit");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var note = await client.ShipNoteAsync(contact);
        var created = await client.CreateReturnAsync(SalesReturnsTestSupport.NoteBody(note.Id(), note.GetProperty("items")[0].Id()));
        _ = await client.ActAsync(created.Id(), "approve");
        _ = await client.ActAsync(created.Id(), "receive");

        using var credit = await client.PostAtAsync($"{Root}/{created.Id()}/credit-note");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, credit.StatusCode);
        Assert.True((await credit.ReadJsonAsync()).HasError("invoice_id"));
    }

    [Fact]
    public async Task Actions_OnAnUnknownReturn_AreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsActionsUnknown");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = Guid.CreateVersion7();

        foreach (var action in new[] { "approve", "cancel", "receive", "credit-note" })
        {
            using var response = await client.PostAtAsync($"{Root}/{id}/{action}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        using var reject = await client.PostAtAsync($"{Root}/{id}/reject", new { reason = "x" });
        Assert.Equal(HttpStatusCode.NotFound, reject.StatusCode);
    }
}
