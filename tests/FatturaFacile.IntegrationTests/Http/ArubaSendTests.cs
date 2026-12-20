// <copyright file="ArubaSendTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The sending of issued invoices through Aruba, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ArubaSendTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Invoices = ArubaTestSupport.Root + "/invoices";
    private const string Outgoing = ArubaTestSupport.Root + "/invoices-out";

    /// <summary>An invoice goes to Aruba, which keeps a transmission that then follows the answers of the SDI.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Send_HandsTheInvoiceToArubaAndFollowsIt()
    {
        var world = await factory.SeedSdiWorldAsync("ArubaSend", SdiChannels.Aruba);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = (await client.CreateInvoiceAsync(InvoicesTestSupport.Body(world.Customer))).Id();

        using var sent = await client.PostIdempotentAsync($"{Invoices}/{invoice}/send", new { }, "aruba-send-" + invoice);
        using var replay = await client.PostIdempotentAsync($"{Invoices}/{invoice}/send", new { }, "aruba-send-" + invoice);
        var data = await sent.DataAsync(HttpStatusCode.Created);
        var id = data.GetProperty("id").GetGuid();
        using var again = await client.PostJsonAsync($"{Invoices}/{invoice}/send", new { });
        using var refreshed = await client.PostJsonAsync($"{Outgoing}/{id}/refresh", new { });
        using var delivered = await client.PostJsonAsync(ArubaTestSupport.Root + "/simulator/notification", new { transmission_id = id, notification_type = "RC" });
        using var refreshedAgain = await client.PostJsonAsync($"{Outgoing}/{id}/refresh", new { });
        using var file = await client.GetAtAsync($"{Outgoing}/{id}/xml");
        using var listed = await client.GetAtAsync(Outgoing);

        Assert.Equal("out", data.GetProperty("direction").GetString());
        Assert.StartsWith("SIM-OUT-", data.GetProperty("aruba_id").GetString(), StringComparison.Ordinal);
        Assert.Equal("processing", data.GetProperty("status").GetString());
        Assert.Equal("upload", data.GetProperty("source").GetString());
        Assert.Equal(invoice, data.GetProperty("invoice_id").GetGuid().ToString());
        Assert.True(data.GetProperty("has_xml").GetBoolean());
        Assert.Equal(id, (await replay.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetGuid());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        var state = await refreshed.DataAsync();
        Assert.Equal("sent", state.GetProperty("status").GetString());
        Assert.StartsWith("SIM-SDI-", state.GetProperty("sdi_id").GetString(), StringComparison.Ordinal);
        Assert.Equal("delivered", (await delivered.DataAsync(HttpStatusCode.Created)).GetProperty("status").GetString());
        Assert.Equal("delivered", (await refreshedAgain.DataAsync()).GetProperty("status").GetString());
        Assert.Contains("FatturaElettronica", await file.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(id, Assert.Single((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("id").GetGuid());
    }

    /// <summary>The queue flag is accepted and must be a boolean.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Send_AcceptsTheQueueFlag()
    {
        var world = await factory.SeedSdiWorldAsync("ArubaSendQueue", SdiChannels.Aruba);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var queued = (await client.CreateInvoiceAsync(InvoicesTestSupport.Body(world.Customer))).Id();
        var other = (await client.CreateInvoiceAsync(InvoicesTestSupport.Body(world.Customer))).Id();

        using var invalid = await client.PostJsonAsync($"{Invoices}/{other}/send?queue=maybe", new { });
        using var accepted = await client.PostJsonAsync($"{Invoices}/{queued}/send?queue=true", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).GetProperty("errors").TryGetProperty("queue", out _));
        Assert.Equal(HttpStatusCode.Created, accepted.StatusCode);
    }

    /// <summary>A company that sends through another channel, an unknown invoice and an Aruba outage are reported.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Send_ReportsWhatCannotBeSent()
    {
        var manual = await factory.SeedSdiWorldAsync("ArubaSendManual");
        var arubaWorld = await factory.SeedSdiWorldAsync("ArubaSendOutage", SdiChannels.Aruba);
        using var manualClient = await factory.CreateBearerClientAsync(manual.OwnerEmail);
        using var arubaClient = await factory.CreateBearerClientAsync(arubaWorld.OwnerEmail);
        var manualInvoice = (await manualClient.CreateInvoiceAsync(InvoicesTestSupport.Body(manual.Customer))).Id();
        var outageInvoice = (await arubaClient.CreateInvoiceAsync(InvoicesTestSupport.Body(arubaWorld.Customer))).Id();

        using var wrongChannel = await manualClient.PostJsonAsync($"{Invoices}/{manualInvoice}/send", new { });
        using var unknown = await arubaClient.PostJsonAsync($"{Invoices}/{Guid.NewGuid()}/send", new { });
        factory.Gateway().Outage = "Aruba is down.";
        try
        {
            using var outage = await arubaClient.PostJsonAsync($"{Invoices}/{outageInvoice}/send", new { });
            Assert.Equal(HttpStatusCode.BadGateway, outage.StatusCode);
        }
        finally
        {
            factory.Gateway().Outage = null;
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongChannel.StatusCode);
        Assert.Equal("aruba_channel_not_selected", (await wrongChannel.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>Sending needs a session, the invoicing module and write access.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Send_IsProtected()
    {
        var world = await factory.SeedSdiWorldAsync("ArubaSendAccess", SdiChannels.Aruba);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var path = $"{Invoices}/{Guid.NewGuid()}/send";

        using var noSession = await anonymous.PostJsonAsync(path, new { });
        using var noModule = await denied.PostJsonAsync(path, new { });
        using var readOnly = await reader.PostJsonAsync(path, new { });

        Assert.Equal(HttpStatusCode.Unauthorized, noSession.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, noModule.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
    }
}
