// <copyright file="InvoicingDocumentsCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoicingDocumentsCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Orders = InvoicingDocumentsTestSupport.OrdersRoot;
    private const string Notes = InvoicingDocumentsTestSupport.DeliveryNotesRoot;
    private const string Invoices = InvoicingDocumentsTestSupport.InvoicesRoot;

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.CreateVersion7();

        var responses = new List<HttpResponseMessage>();
        foreach (var root in new[] { Orders, Notes, Invoices })
        {
            responses.Add(await anonymous.GetAtAsync(root));
            responses.Add(await anonymous.GetAtAsync($"{root}/{id}"));
            responses.Add(await anonymous.PostAsJsonAsync(root, new { }));
        }

        foreach (var path in new[] { $"{Orders}/{id}/approve", $"{Orders}/{id}/cancel", $"{Orders}/{id}/reserve", $"{Notes}/{id}/dispatch", $"{Notes}/{id}/confirm" })
        {
            responses.Add(await anonymous.PostAsJsonAsync(path, new { }));
        }

        try
        {
            Assert.All(responses, response => Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode));
        }
        finally
        {
            responses.ForEach(response => response.Dispose());
        }
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("InvDocsGuard");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var id = Guid.CreateVersion7();

        var responses = new List<HttpResponseMessage>();
        foreach (var root in new[] { Orders, Notes, Invoices })
        {
            responses.Add(await denied.GetAtAsync(root));
            responses.Add(await denied.GetAtAsync($"{root}/{id}"));
            responses.Add(await denied.PostAsJsonAsync(root, new { }));
        }

        try
        {
            Assert.All(responses, response => Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode));
        }
        finally
        {
            responses.ForEach(response => response.Dispose());
        }
    }

    [Fact]
    public async Task ReadOnlyRole_CanReadButNotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("InvDocsGuard");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var order = await owner.CreateConfirmedOrderAsync(contact, 2m);
        var note = await owner.DraftNoteAsync(order);

        using var orders = await reader.GetAtAsync(Orders);
        using var notes = await reader.GetAtAsync(Notes);
        using var invoices = await reader.GetAtAsync(Invoices);
        using var showOrder = await reader.GetAtAsync($"{Orders}/{order.Id()}");
        using var showNote = await reader.GetAtAsync($"{Notes}/{note}");
        var writes = new List<HttpResponseMessage>
        {
            await reader.PostAsJsonAsync(Orders, new { }),
            await reader.PostAsJsonAsync($"{Orders}/{order.Id()}/approve", new { }),
            await reader.PostAsJsonAsync($"{Orders}/{order.Id()}/cancel", new { }),
            await reader.PostAsJsonAsync($"{Orders}/{order.Id()}/reserve", new { }),
            await reader.PostAsJsonAsync(Notes, new { }),
            await reader.PostAsJsonAsync($"{Notes}/{note}/dispatch", new { }),
            await reader.PostAsJsonAsync($"{Notes}/{note}/confirm", new { }),
            await reader.PostAsJsonAsync(Invoices, new { }),
        };

        try
        {
            foreach (var response in new[] { orders, notes, invoices, showOrder, showNote })
            {
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }

            Assert.All(writes, response => Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode));
        }
        finally
        {
            writes.ForEach(response => response.Dispose());
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        foreach (var path in new[] { Orders, $"{Orders}/{id}/approve", Notes, $"{Notes}/{id}/dispatch", $"{Notes}/{id}/confirm", Invoices })
        {
            using var withoutToken = await client.PostAsJsonAsync(path, new { });
            using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(new { }) };
            request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
            using var withToken = await client.SendAsync(request);

            Assert.Equal(419, (int)withoutToken.StatusCode);
            Assert.NotEqual(419, (int)withToken.StatusCode);
        }
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("InvDocsIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 4m);
        var line = order.GetProperty("items")[0].Id();
        var noteBody = new { sales_order_id = order.Id(), items = new[] { new { sales_order_item_id = line, quantity = 1m } } };
        var orderKey = "invorder-" + Guid.NewGuid().ToString("N");
        var noteKey = "invnote-" + Guid.NewGuid().ToString("N");
        var invoiceKey = "invinvoice-" + Guid.NewGuid().ToString("N");

        using var firstOrder = await client.PostIdempotentAsync(Orders, SalesOrdersTestSupport.Body(contact), orderKey);
        using var replayOrder = await client.PostIdempotentAsync(Orders, SalesOrdersTestSupport.Body(contact), orderKey);
        using var firstNote = await client.PostIdempotentAsync(Notes, noteBody, noteKey);
        using var replayNote = await client.PostIdempotentAsync(Notes, noteBody, noteKey);
        using var firstInvoice = await client.PostIdempotentAsync(Invoices, InvoicesTestSupport.Body(contact), invoiceKey);
        using var replayInvoice = await client.PostIdempotentAsync(Invoices, InvoicesTestSupport.Body(contact), invoiceKey);
        using var notes = await client.GetAtAsync(Notes);

        foreach (var (first, replay) in new[] { (firstOrder, replayOrder), (firstNote, replayNote), (firstInvoice, replayInvoice) })
        {
            Assert.Equal(HttpStatusCode.Created, first.StatusCode);
            Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        }

        Assert.Equal(1, (await notes.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task OtherTenants_CannotSeeOrChangeTheDocuments()
    {
        var world = await factory.SeedCatalogWorldAsync("InvDocsOwner");
        var other = await factory.SeedCatalogWorldAsync("InvDocsOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var order = await owner.CreateConfirmedOrderAsync(contact, 2m);
        var note = await owner.DraftNoteAsync(order);
        var invoice = (await owner.CreateInvoiceAsync(contact)).Id();

        using var showOrder = await intruder.GetAtAsync($"{Orders}/{order.Id()}");
        using var approve = await intruder.PostAtAsync($"{Orders}/{order.Id()}/approve");
        using var cancel = await intruder.PostAtAsync($"{Orders}/{order.Id()}/cancel");
        using var showNote = await intruder.GetAtAsync($"{Notes}/{note}");
        using var dispatch = await intruder.PostAtAsync($"{Notes}/{note}/dispatch");
        using var confirm = await intruder.PostAtAsync($"{Notes}/{note}/confirm");
        using var showInvoice = await intruder.GetAtAsync($"{Invoices}/{invoice}");
        using var foreignOrderNote = await intruder.PostAsJsonAsync(Notes, new { sales_order_id = order.Id(), items = new[] { new { sales_order_item_id = order.GetProperty("items")[0].Id(), quantity = 1m } } });
        using var orders = await intruder.GetAtAsync(Orders);
        using var notes = await intruder.GetAtAsync(Notes);
        using var invoices = await intruder.GetAtAsync(Invoices);

        foreach (var response in new[] { showOrder, approve, cancel, showNote, dispatch, confirm, showInvoice })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignOrderNote.StatusCode);
        Assert.True((await foreignOrderNote.ReadJsonAsync()).HasError("sales_order_id"));
        foreach (var list in new[] { orders, notes, invoices })
        {
            Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        }
    }
}
