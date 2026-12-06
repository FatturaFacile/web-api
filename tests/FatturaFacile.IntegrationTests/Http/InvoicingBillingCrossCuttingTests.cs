// <copyright file="InvoicingBillingCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoicingBillingCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Invoices = InvoicingTestSupport.InvoicesRoot;

    private const string Orders = InvoicingTestSupport.OrdersRoot;

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.CreateVersion7().ToString();

        using var fromOrder = await anonymous.BillOrderAsync(id);
        using var fromDelivery = await anonymous.BillNoteAsync(id);
        using var downPayment = await anonymous.DownPaymentAsync(id, new { percentage = 10m });
        using var deferred = await anonymous.DeferredAsync(new { delivery_note_ids = new[] { id } });
        using var run = await anonymous.DeferredRunAsync(new { up_to_date = "2026-03-31" });
        using var approve = await anonymous.ApproveAsync(id);
        using var post = await anonymous.PostInvoiceAsync(id);
        using var installments = await anonymous.InstallmentsAsync(id);

        foreach (var response in new[] { fromOrder, fromDelivery, downPayment, deferred, run, approve, post, installments })
        {
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillGuard");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var id = Guid.CreateVersion7().ToString();

        using var fromOrder = await denied.BillOrderAsync(id);
        using var fromDelivery = await denied.BillNoteAsync(id);
        using var downPayment = await denied.DownPaymentAsync(id, new { percentage = 10m });
        using var deferred = await denied.DeferredAsync(new { delivery_note_ids = new[] { id } });
        using var run = await denied.DeferredRunAsync(new { up_to_date = "2026-03-31" });
        using var approve = await denied.ApproveAsync(id);
        using var post = await denied.PostInvoiceAsync(id);
        using var installments = await denied.InstallmentsAsync(id);

        foreach (var response in new[] { fromOrder, fromDelivery, downPayment, deferred, run, approve, post, installments })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }

    [Fact]
    public async Task ReadOnlyRole_CanReadThePaymentScheduleButNotBill()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillGuard");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var order = await owner.CreateOrderWithRatesAsync(contact);
        var (_, note) = await owner.ShipNewOrderAsync(contact);
        var draft = (await factory.SeedDraftInvoiceAsync(world.Tenant, contact)).ToString();

        using var installments = await reader.InstallmentsAsync(draft);
        using var fromOrder = await reader.BillOrderAsync(order.Id());
        using var fromDelivery = await reader.BillNoteAsync(note.Id());
        using var downPayment = await reader.DownPaymentAsync(order.Id(), new { percentage = 10m });
        using var deferred = await reader.DeferredAsync(new { delivery_note_ids = new[] { note.Id() } });
        using var run = await reader.DeferredRunAsync(new { up_to_date = "2030-06-30" });
        using var approve = await reader.ApproveAsync(draft);
        using var post = await reader.PostInvoiceAsync(draft);

        Assert.Equal(HttpStatusCode.OK, installments.StatusCode);
        foreach (var response in new[] { fromOrder, fromDelivery, downPayment, deferred, run, approve, post })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7().ToString();

        using var fromOrder = await client.BillOrderAsync(id);
        using var fromDelivery = await client.BillNoteAsync(id);
        using var downPayment = await client.DownPaymentAsync(id, new { percentage = 10m });
        using var deferred = await client.DeferredAsync(new { });
        using var run = await client.DeferredRunAsync(new { });
        using var approve = await client.ApproveAsync(id);
        using var post = await client.PostInvoiceAsync(id);
        using var deferredWithToken = await SendWithTokenAsync(client, $"{Invoices}/deferred", token);
        using var runWithToken = await SendWithTokenAsync(client, $"{Invoices}/deferred-run", token);
        using var downPaymentWithToken = await SendWithTokenAsync(client, $"{Orders}/{id}/down-payment-invoices", token);

        foreach (var response in new[] { fromOrder, fromDelivery, downPayment, deferred, run, approve, post })
        {
            Assert.Equal(419, (int)response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, deferredWithToken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, runWithToken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, downPaymentWithToken.StatusCode);
    }

    [Fact]
    public async Task CreatingCalls_WithAnIdempotencyKey_ReplayTheStoredResponseAndCreateOneInvoice()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var orderToBill = await client.CreateOrderWithRatesAsync(contact);
        var orderToDeposit = await client.CreateOrderWithRatesAsync(contact);
        var (_, noteToBill) = await client.ShipNewOrderAsync(contact);
        var (_, noteToDefer) = await client.ShipNewOrderAsync(contact);
        var (_, noteToRun) = await client.ShipNewOrderAsync(contact);

        await AssertReplayedAsync(client, $"{Invoices}/from-order/{orderToBill.Id()}", new { }, new { notes = "Other" }, HttpStatusCode.Created);
        await AssertReplayedAsync(client, $"{Invoices}/from-delivery/{noteToBill.Id()}", new { }, new { notes = "Other" }, HttpStatusCode.Created);
        await AssertReplayedAsync(client, $"{Orders}/{orderToDeposit.Id()}/down-payment-invoices", new { percentage = 10m }, new { percentage = 20m }, HttpStatusCode.Created);
        await AssertReplayedAsync(client, $"{Invoices}/deferred", new { delivery_note_ids = new[] { noteToDefer.Id() } }, new { delivery_note_ids = new[] { noteToRun.Id() } }, HttpStatusCode.Created);
        await AssertReplayedAsync(client, $"{Invoices}/deferred-run", new { up_to_date = "2030-06-30" }, new { up_to_date = "2030-06-29" }, HttpStatusCode.OK);
        using var list = await client.GetAtAsync(InvoicesTestSupport.Root);

        Assert.Equal(5, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task OtherTenants_CannotSeeOrBillTheDocuments()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillOwner");
        var other = await factory.SeedInvoicingWorldAsync("BillOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var order = await owner.CreateOrderWithRatesAsync(contact);
        var (_, note) = await owner.ShipNewOrderAsync(contact);
        var invoice = await owner.CreateInvoiceAsync(contact);
        var draft = (await factory.SeedDraftInvoiceAsync(world.Tenant, contact)).ToString();

        using var fromOrder = await intruder.BillOrderAsync(order.Id());
        using var fromDelivery = await intruder.BillNoteAsync(note.Id());
        using var downPayment = await intruder.DownPaymentAsync(order.Id(), new { percentage = 10m });
        using var deferred = await intruder.DeferredAsync(new { delivery_note_ids = new[] { note.Id() } });
        using var runForOwnerCustomer = await intruder.DeferredRunAsync(new { up_to_date = "2030-06-30", contact_id = contact });
        using var run = await intruder.DeferredRunAsync(new { up_to_date = "2030-06-30" });
        using var approve = await intruder.ApproveAsync(draft);
        using var post = await intruder.PostInvoiceAsync(draft);
        using var installments = await intruder.InstallmentsAsync(invoice.Id());
        var untouchedOrder = await owner.GetOrderAsync(order.Id());
        using var untouchedNote = await owner.GetAtAsync($"{DeliveryNotesTestSupport.Root}/{note.Id()}");
        var untouchedDraft = await owner.GetInvoiceAsync(draft);

        foreach (var response in new[] { fromOrder, fromDelivery, downPayment, approve, post, installments })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, deferred.StatusCode);
        Assert.True((await deferred.ReadJsonAsync()).HasError("delivery_note_ids.0"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, runForOwnerCustomer.StatusCode);
        Assert.True((await runForOwnerCustomer.ReadJsonAsync()).HasError("contact_id"));
        Assert.Equal(HttpStatusCode.OK, run.StatusCode);
        var runBody = (await run.ReadJsonAsync()).GetProperty("data");
        Assert.Empty(runBody.GetProperty("invoices").EnumerateArray());
        Assert.Empty(runBody.GetProperty("errors").EnumerateArray());
        Assert.Equal("unbilled", untouchedOrder.GetProperty("billing_status").GetString());
        Assert.Equal("issued", (await untouchedNote.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("draft", untouchedDraft.GetProperty("status").GetString());
    }

    private static async Task<HttpResponseMessage> SendWithTokenAsync(HttpClient client, string path, string token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(new { }) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        return await client.SendAsync(request);
    }

    private static async Task AssertReplayedAsync(HttpClient client, string path, object body, object otherBody, HttpStatusCode expected)
    {
        var key = "billing-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync(path, body, key);
        using var replay = await client.PostIdempotentAsync(path, body, key);
        using var reused = await client.PostIdempotentAsync(path, otherBody, key);

        Assert.Equal(expected, first.StatusCode);
        Assert.Equal(expected, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(await first.Content.ReadAsStringAsync(), await replay.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
    }
}
