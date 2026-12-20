// <copyright file="ArubaSimulatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The sandbox of the Aruba module, over HTTP: the simulated notifications and received invoices reach the import and the synchronisation.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ArubaSimulatorTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Simulator = ArubaTestSupport.Root + "/simulator";
    private const string Incoming = ArubaTestSupport.Root + "/invoices-in";
    private const string Outgoing = ArubaTestSupport.Root + "/invoices-out";

    /// <summary>A simulated received invoice is copied to the company, its file can be read and it imports as a supplier invoice.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReceivedInvoice_ReachesTheImportSuccessPath()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaSimReceived");
        await factory.UseEuroBooksAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var simulated = await client.PostJsonAsync(Simulator + "/received-invoice", new { });
        var data = await simulated.DataAsync(HttpStatusCode.Created);
        var id = data.GetProperty("id").GetGuid();
        using var file = await client.GetAtAsync($"{Incoming}/{id}/xml");
        using var imported = await client.PostJsonAsync($"{Incoming}/{id}/import", new { });
        using var preview = await client.GetAtAsync($"{Incoming}/{id}/preview");
        using var sync = await client.PostJsonAsync($"{Incoming}/{id}/notifications/sync", new { });

        Assert.Equal("in", data.GetProperty("direction").GetString());
        Assert.Equal("received", data.GetProperty("status").GetString());
        Assert.Equal("simulator", data.GetProperty("source").GetString());
        Assert.True(data.GetProperty("has_xml").GetBoolean());
        Assert.StartsWith("SIM-", data.GetProperty("invoice_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, file.StatusCode);
        var result = await imported.DataAsync();
        Assert.Equal(JsonValueKind.String, result.GetProperty("passive_invoice_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, result.GetProperty("import_error").ValueKind);
        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        Assert.Equal(HttpStatusCode.OK, sync.StatusCode);
    }

    /// <summary>Every simulated invoice is a new one, and a receiver that is named is the one the file is addressed to.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReceivedInvoice_CanBeAddressedToAnotherParty()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaSimOther");
        await factory.UseEuroBooksAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await client.PostJsonAsync(Simulator + "/received-invoice", new { });
        using var second = await client.PostJsonAsync(Simulator + "/received-invoice", new { country_receiver = "it", vatcode_receiver = "00000000000" });
        var other = await second.DataAsync(HttpStatusCode.Created);
        using var imported = await client.PostJsonAsync($"{Incoming}/{other.GetProperty("id").GetGuid()}/import", new { });

        Assert.NotEqual((await first.DataAsync(HttpStatusCode.Created)).GetProperty("invoice_number").GetString(), other.GetProperty("invoice_number").GetString());
        Assert.Equal("00000000000", other.GetProperty("receiver").GetProperty("vat_code").GetString());
        Assert.Equal("The invoice is addressed to a different VAT number.", (await imported.DataAsync()).GetProperty("import_error").GetString());
    }

    /// <summary>The receiver of a simulated invoice is validated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReceivedInvoice_RefusesInvalidReceivers()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaSimInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var wrong = await client.PostJsonAsync(Simulator + "/received-invoice", new { country_receiver = "I1X", vatcode_receiver = new string('1', 21), fiscalcode_receiver = new string('A', 21) });
        using var typed = await client.PostJsonAsync(Simulator + "/received-invoice", new { country_receiver = 7 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        var errors = (await wrong.ReadJsonAsync()).GetProperty("errors");
        Assert.True(errors.TryGetProperty("country_receiver", out _));
        Assert.True(errors.TryGetProperty("vatcode_receiver", out _));
        Assert.True(errors.TryGetProperty("fiscalcode_receiver", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
    }

    /// <summary>A simulated notification is kept on the invoice, moves the state of an issued invoice and is found again by the synchronisation.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Notification_MovesTheStateOfAnIssuedInvoice()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaSimNotification");
        var invoice = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.Out, t => t.Status = ArubaInvoiceStatuses.Sent);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var delivered = await client.PostJsonAsync(Simulator + "/notification", new { transmission_id = invoice.Id, notification_type = "RC" });
        using var accepted = await client.PostJsonAsync(Simulator + "/notification", new { transmission_id = invoice.Id, notification_type = "NE" });
        using var again = await client.PostJsonAsync(Simulator + "/notification", new { transmission_id = invoice.Id, notification_type = "NE" });
        using var sync = await client.PostJsonAsync($"{Outgoing}/{invoice.Id}/notifications/sync", new { });
        using var notification = await client.GetAtAsync($"{Outgoing}/{invoice.Id}/notifications?with_xml=1");

        Assert.Equal("delivered", (await delivered.DataAsync(HttpStatusCode.Created)).GetProperty("status").GetString());
        Assert.Equal("accepted", (await accepted.DataAsync(HttpStatusCode.Created)).GetProperty("status").GetString());
        Assert.Equal(3, (await again.DataAsync(HttpStatusCode.Created)).GetProperty("notifications").GetArrayLength());
        Assert.Equal(3, (await sync.DataAsync()).GetProperty("notifications").GetArrayLength());
        var rows = await notification.DataAsync();
        Assert.Contains("NotificaSimulata", rows[0].GetProperty("xml_content").GetString(), StringComparison.Ordinal);
        Assert.EndsWith("_NE_002.xml", rows.EnumerateArray().Last().GetProperty("filename").GetString(), StringComparison.Ordinal);
    }

    /// <summary>Each kind of notification leads to its state, and an invoice that Aruba does not hold still keeps the notification.</summary>
    /// <param name="type">The type of the notification.</param>
    /// <param name="status">The state the invoice reaches.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("NS", "rejected")]
    [InlineData("MC", "not_delivered")]
    [InlineData("DT", "deadline_expired")]
    [InlineData("AT", "undeliverable_address")]
    public async Task Notification_LeadsToTheStateOfItsType(string type, string status)
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaSimTypes");
        var invoice = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.Out, t =>
        {
            t.ArubaId = null;
            t.Filename = "IT01_00009.xml.p7m";
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostJsonAsync(Simulator + "/notification", new { transmission_id = invoice.Id, notification_type = type });

        var data = await response.DataAsync(HttpStatusCode.Created);
        Assert.Equal(status, data.GetProperty("status").GetString());
        Assert.Equal($"IT01_00009_{type}_001.xml", Assert.Single(data.GetProperty("notifications").EnumerateArray()).GetProperty("filename").GetString());
    }

    /// <summary>A notification of a received invoice is kept without changing its state.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Notification_LeavesTheStateOfAReceivedInvoice()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaSimReceivedState");
        var invoice = await factory.AddTransmissionAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostJsonAsync(Simulator + "/notification", new { transmission_id = invoice.Id, notification_type = "NS" });

        var data = await response.DataAsync(HttpStatusCode.Created);
        Assert.Equal("received", data.GetProperty("status").GetString());
        Assert.Single(data.GetProperty("notifications").EnumerateArray());
    }

    /// <summary>A notification needs a known invoice of the company and a type the simulator can produce.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Notification_RefusesWhatCannotBeSimulated()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaSimNotificationInvalid");
        var foreign = await factory.AddTransmissionAsync(world.Foreign);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.PostJsonAsync(Simulator + "/notification", new { transmission_id = Guid.NewGuid(), notification_type = "RC" });
        using var otherCompany = await client.PostJsonAsync(Simulator + "/notification", new { transmission_id = foreign.Id, notification_type = "RC" });
        using var empty = await client.PostJsonAsync(Simulator + "/notification", new { });
        using var metadata = await client.PostJsonAsync(Simulator + "/notification", new { transmission_id = Guid.NewGuid(), notification_type = "MT" });
        using var notUuid = await client.PostJsonAsync(Simulator + "/notification", new { transmission_id = "nope", notification_type = "RC" });

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherCompany.StatusCode);
        var errors = (await empty.ReadJsonAsync()).GetProperty("errors");
        Assert.True(errors.TryGetProperty("transmission_id", out _));
        Assert.True(errors.TryGetProperty("notification_type", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, metadata.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notUuid.StatusCode);
    }

    /// <summary>The sandbox needs a session, the invoicing module and write access.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Simulator_IsProtected()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaSimAccess");
        var deniedEmail = await factory.AddInvoicingDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var path in new[] { Simulator + "/notification", Simulator + "/received-invoice" })
        {
            using var noSession = await anonymous.PostJsonAsync(path, new { });
            using var noModule = await denied.PostJsonAsync(path, new { });
            using var readOnly = await reader.PostJsonAsync(path, new { });
            Assert.Equal(HttpStatusCode.Unauthorized, noSession.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, noModule.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        }
    }
}
