// <copyright file="ArubaSyncTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The dashboard, the simulator catalogue and the synchronisation with Aruba, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ArubaSyncTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = ArubaTestSupport.Root;

    /// <summary>The simulator lists the notifications it can produce.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SimulatorTypes_ListsTheNotificationsTheSimulatorProduces()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaTypes");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Root + "/simulator/types");
        using var denied = await factory.CreateHttpsClient(handleCookies: false).GetAsync(new Uri(Root + "/simulator/types", UriKind.Relative));

        var types = (await response.DataAsync()).GetProperty("notification_types");
        Assert.Equal(6, types.GetArrayLength());
        Assert.Contains(types.EnumerateArray(), type => string.Equals(type.GetString(), "RC", StringComparison.Ordinal));
        Assert.DoesNotContain(types.EnumerateArray(), type => string.Equals(type.GetString(), "MT", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.Unauthorized, denied.StatusCode);
    }

    /// <summary>The summary counts the invoices of the company by direction and state, and what still waits.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Summary_CountsTheInvoicesOfTheCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaSummary");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var empty = await client.GetAtAsync(Root + "/summary");
        _ = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.In, t => t.ImportedAt = DateTime.UtcNow);
        _ = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.In);
        _ = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.In, t => t.ImportError = "No.");
        var issued = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.Out, t => t.Status = ArubaInvoiceStatuses.Sent);
        _ = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.Out, t => t.Status = ArubaInvoiceStatuses.Accepted);
        _ = await factory.AddTransmissionAsync(world.Foreign, ArubaDirections.Out);
        _ = await factory.AddNotificationAsync(world.Tenant, issued.Id, "RC", direction: ArubaDirections.Out);
        _ = await factory.AddDownloadAsync(world.Tenant);
        _ = await factory.AddFinancialCommunicationAsync(world.Tenant, c => c.Status = ArubaFinancialCommunicationStatuses.Submitted);

        using var response = await client.GetAtAsync(Root + "/summary");

        var none = await empty.DataAsync();
        Assert.Equal(0, none.GetProperty("out_total").GetInt32());
        Assert.Equal(0, none.GetProperty("in_to_import").GetInt32());
        var data = await response.DataAsync();
        Assert.Equal(2, data.GetProperty("out_total").GetInt32());
        Assert.Equal(3, data.GetProperty("in_total").GetInt32());
        Assert.Equal(1, data.GetProperty("in_to_import").GetInt32());
        Assert.Equal(1, data.GetProperty("in_imported").GetInt32());
        Assert.Equal(1, data.GetProperty("in_import_failed").GetInt32());
        Assert.Equal(1, data.GetProperty("out_pending").GetInt32());
        Assert.Equal(1, data.GetProperty("notifications").GetInt32());
        Assert.Equal(1, data.GetProperty("downloads_pending").GetInt32());
        Assert.Equal(1, data.GetProperty("financial_communications_pending").GetInt32());
        Assert.Equal(1, data.GetProperty("by_status").GetProperty("out").GetProperty("sent").GetInt32());
        Assert.Equal(3, data.GetProperty("by_status").GetProperty("in").GetProperty("received").GetInt32());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("last_sync_in_at").ValueKind);
    }

    /// <summary>The invoices Aruba received for the company are copied once, with their file, and the lists are no longer empty.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sync_CopiesTheInvoicesArubaReceivedForTheCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaSyncIn");
        await factory.UseEuroBooksAsync(world.Tenant);
        var vat = await factory.InGlobalScopeAsync(ctx => ctx.Tenants.AsNoTracking().Where(t => t.Id == world.Tenant).Select(t => t.VatNumber).SingleAsync());
        var mine = PublishReceived(vat, "SYNC-1");
        _ = PublishReceived("00000000000", "SYNC-OTHER");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var before = await client.GetAtAsync(Root + "/invoices-in");
        using var saved = await client.PutAsJsonAsync("/api/v1/settings/aruba", new { environment = "demo" });

        using var first = await client.PostJsonAsync(Root + "/sync", new { });
        using var second = await client.PostJsonAsync(Root + "/sync", new { });
        using var listed = await client.GetAtAsync(Root + "/invoices-in");
        var row = Assert.Single((await listed.DataAsync()).EnumerateArray());
        using var file = await client.GetAtAsync($"{Root}/invoices-in/{row.GetProperty("id").GetGuid()}/xml");
        using var imported = await client.PostJsonAsync($"{Root}/invoices-in/{row.GetProperty("id").GetGuid()}/import", new { });
        using var summary = await client.GetAtAsync(Root + "/summary");
        using var configuration = await client.GetAtAsync("/api/v1/settings/aruba");

        Assert.Empty((await before.DataAsync()).EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var created = await first.DataAsync(HttpStatusCode.Accepted);
        Assert.Equal(1, created.GetProperty("created").GetInt32());
        Assert.Equal(0, created.GetProperty("updated").GetInt32());
        Assert.Equal(0, (await second.DataAsync(HttpStatusCode.Accepted)).GetProperty("created").GetInt32());
        Assert.Equal(mine.Id, row.GetProperty("aruba_id").GetString());
        Assert.Equal("sync", row.GetProperty("source").GetString());
        Assert.Equal("SYNC-1", row.GetProperty("invoice_number").GetString());
        Assert.True(row.GetProperty("has_xml").GetBoolean());
        Assert.Contains("FatturaElettronica", await file.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(JsonValueKind.String, (await imported.DataAsync()).GetProperty("passive_invoice_id").ValueKind);
        Assert.Equal(1, (await summary.DataAsync()).GetProperty("in_imported").GetInt32());
        var settings = await configuration.DataAsync();
        Assert.NotEqual(JsonValueKind.Null, settings.GetProperty("last_sync_in_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, settings.GetProperty("last_sync_out_at").ValueKind);
    }

    /// <summary>The issued invoices that wait read the state and the notifications Aruba has.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sync_FollowsTheIssuedInvoices()
    {
        var world = await factory.SeedSdiWorldAsync("ArubaSyncOut", SdiChannels.Aruba);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = (await client.CreateInvoiceAsync(InvoicesTestSupport.Body(world.Customer))).Id();
        using var sent = await client.PostJsonAsync($"{Root}/invoices/{invoice}/send", new { });
        var data = await sent.DataAsync(HttpStatusCode.Created);
        var id = data.GetProperty("id").GetGuid();
        factory.Gateway().PublishNotification(
            ArubaDirections.Out,
            data.GetProperty("aruba_id").GetString()!,
            new ArubaNotificationFile("IT01_RC_001.xml", "RC", data.GetProperty("filename").GetString(), "SDI-1", "delivered", null, DateTime.UtcNow, "<RC/>"));

        using var sync = await client.PostJsonAsync(Root + "/sync", new { });
        using var again = await client.PostJsonAsync(Root + "/sync", new { });
        using var detail = await client.GetAtAsync($"{Root}/invoices-out/{id}");

        var result = await sync.DataAsync(HttpStatusCode.Accepted);
        Assert.Equal(1, result.GetProperty("updated").GetInt32());
        Assert.Equal(1, result.GetProperty("notifications").GetInt32());
        Assert.Equal(0, (await again.DataAsync(HttpStatusCode.Accepted)).GetProperty("updated").GetInt32());
        var shown = await detail.DataAsync();
        Assert.Equal("delivered", shown.GetProperty("status").GetString());
        Assert.Single(shown.GetProperty("notifications").EnumerateArray());
    }

    /// <summary>A connection that is switched off does not synchronise, and a user without write access cannot start it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sync_IsRefusedWhenTheConnectionIsOffOrTheUserCannotWrite()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaSyncOff");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var saved = await client.PutAsJsonAsync("/api/v1/settings/aruba", new { environment = "demo", enabled = false });

        using var off = await client.PostJsonAsync(Root + "/sync", new { });
        using var denied = await reader.PostJsonAsync(Root + "/sync", new { });

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, off.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    private ArubaRemoteInvoice PublishReceived(string? receiverVat, string number)
    {
        var date = new DateOnly(2026, 3, 1);
        var xml = Encoding.UTF8.GetBytes(ArubaSimulatedInvoiceXml.Build("IT", receiverVat, null, number, date));
        return factory.Gateway().PublishReceivedInvoice(new ArubaSimulatedInvoice(
            $"IT{ArubaSimulatedInvoiceXml.SupplierVatCode}_{number}.xml",
            "SDI-" + number,
            xml,
            new ArubaPartyDto(ArubaSimulatedInvoiceXml.SupplierName, ArubaSimulatedInvoiceXml.SupplierVatCode, FiscalCode: null),
            new ArubaPartyDto(Description: null, receiverVat, FiscalCode: null),
            number,
            date,
            ArubaSimulatedInvoiceXml.Total));
    }
}
