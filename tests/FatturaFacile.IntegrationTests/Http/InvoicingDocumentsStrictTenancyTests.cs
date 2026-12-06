// <copyright file="InvoicingDocumentsStrictTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoicingDocumentsStrictTenancyTests(TenantContextTests.StrictFactory factory) : IClassFixture<TenantContextTests.StrictFactory>
{
    [Fact]
    public async Task MissingRequestContext_IsABadRequest()
    {
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

        using var quotes = await client.GetAtAsync(InvoicingDocumentsTestSupport.QuotesRoot);
        using var orders = await client.GetAtAsync(InvoicingDocumentsTestSupport.OrdersRoot);
        using var notes = await client.GetAtAsync(InvoicingDocumentsTestSupport.DeliveryNotesRoot);
        using var invoices = await client.GetAtAsync(InvoicingDocumentsTestSupport.InvoicesRoot);

        foreach (var response in new[] { quotes, orders, notes, invoices })
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        Assert.Equal("missing_request_context", (await quotes.ReadJsonAsync()).GetProperty("code").GetString());
    }
}
