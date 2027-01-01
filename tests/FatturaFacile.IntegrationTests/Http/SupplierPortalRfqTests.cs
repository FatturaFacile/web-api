// <copyright file="SupplierPortalRfqTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP integration tests of the requests for quotation in the supplier portal.</summary>
/// <param name="factory">The API factory.</param>
public sealed class SupplierPortalRfqTests(CustomerPortalTests.PortalApiFactory factory) : IClassFixture<CustomerPortalTests.PortalApiFactory>
{
    private const string Staff = "/api/v1/supplier-portal/rfq-responses";
    private const string Self = "/api/v1/supplier-self-service/rfqs";

    /// <summary>The invited supplier quotes once and the buyer compares.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Supplier_QuotesAndTheBuyerCompares()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpRfq");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-Q1");
        var outsider = await factory.AddSupplierAsync(world.Tenant, "SP-Q2");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rfq = await client.CreateRfqAsync([supplier]);
        var attachment = await client.UploadAttachmentAsync(rfq);
        var hidden = await client.UploadAttachmentAsync(rfq, "internal.pdf", visible: false);
        await client.PublishRfqAsync(rfq);
        var line = (await factory.RfqLineIdsAsync(rfq))[0];
        using var portal = await factory.SignInSupplierAsync(world, supplier);
        using var stranger = await factory.SignInSupplierAsync(world, outsider);

        Assert.Equal(1, (await DataAsync(portal, Self)).GetArrayLength());
        Assert.Equal(0, (await DataAsync(stranger, Self)).GetArrayLength());
        using var foreign = await stranger.GetAsync($"{Self}/{rfq}");
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.True((await DataAsync(portal, $"{Self}/{rfq}")).GetProperty("can_quote").GetBoolean());
        Assert.Equal(1, (await DataAsync(portal, $"{Self}/{rfq}/attachments")).GetArrayLength());
        using var download = await portal.GetAsync($"{Self}/{rfq}/attachments/{attachment}/download");
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        using var secret = await portal.GetAsync($"{Self}/{rfq}/attachments/{hidden}/download");
        Assert.Equal(HttpStatusCode.NotFound, secret.StatusCode);

        var quote = new { quote_reference = "Q-1", lead_time_days = 10, lines = new[] { new { rfq_line_id = line, unit_price = 90m } } };
        using var sent = await portal.PostJsonAsync($"{Self}/{rfq}/quote", quote);
        Assert.Equal(HttpStatusCode.Created, sent.StatusCode);
        using var twice = await portal.PostJsonAsync($"{Self}/{rfq}/quote", quote);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.NotEqual(0, (await DataAsync(portal, $"{Self}/{rfq}")).GetProperty("quote").GetProperty("lines").GetArrayLength());

        var summary = (await DataAsync(client, Staff))[0];
        Assert.Equal(1, summary.GetProperty("responded_count").GetInt32());
        var comparison = await DataAsync(client, $"{Staff}/{rfq}/comparison");
        Assert.Equal(1, comparison.GetProperty("quotes").GetArrayLength());
        Assert.Equal("none", comparison.GetProperty("invitations")[0].GetProperty("risk_level").GetString());
        using var missing = await client.GetAsync($"{Staff}/{Guid.NewGuid()}/comparison");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>A declined invitation cannot be declined again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Supplier_Declines()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpRfqNo");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-Q3");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rfq = await client.CreateRfqAsync([supplier]);
        await client.PublishRfqAsync(rfq);
        using var portal = await factory.SignInSupplierAsync(world, supplier);

        Assert.True((await OkAsync(portal, $"{Self}/{rfq}/decline", new { reason = "No capacity" })).GetProperty("declined").GetBoolean());
        using var again = await portal.PostJsonAsync($"{Self}/{rfq}/decline", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(1, (await DataAsync(client, Staff))[0].GetProperty("declined_count").GetInt32());
    }

    private static async Task<System.Text.Json.JsonElement> OkAsync(HttpClient client, string uri, object body)
    {
        using var response = await client.PostJsonAsync(uri, body);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").Clone();
    }
}
