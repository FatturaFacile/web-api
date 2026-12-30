// <copyright file="ArubaNotificationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The notifications of the SDI of the company, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ArubaNotificationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = ArubaTestSupport.Root + "/notifications";

    /// <summary>The list shows the notifications of the company, newest first, and the filters narrow it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task List_ShowsTheNotificationsNewestFirst()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaNotificationList");
        var received = await factory.AddTransmissionAsync(world.Tenant);
        var issued = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.Out);
        var older = await factory.AddNotificationAsync(world.Tenant, received.Id, "RC", new DateTime(2026, 3, 1, 9, 0, 0, DateTimeKind.Utc), "OLD_RC_001.xml");
        var newer = await factory.AddNotificationAsync(world.Tenant, issued.Id, "NS", new DateTime(2026, 3, 2, 9, 0, 0, DateTimeKind.Utc), "NEW_NS_001.xml", ArubaDirections.Out);
        var foreign = await factory.AddTransmissionAsync(world.Foreign);
        _ = await factory.AddNotificationAsync(world.Foreign, foreign.Id, "RC", new DateTime(2026, 3, 3, 9, 0, 0, DateTimeKind.Utc), "FOREIGN_RC_001.xml");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var all = await client.GetAtAsync(Root);
        using var incoming = await client.GetAtAsync(Root + "?direction=in");
        using var typed = await client.GetAtAsync(Root + "?type=NS");
        using var searched = await client.GetAtAsync(Root + "?search=old_rc");
        using var withXml = await client.GetAtAsync(Root + "?with_xml=1");

        Assert.Equal([newer, older], (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(n => n.GetProperty("id").GetGuid()));
        Assert.Equal([older], (await incoming.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(n => n.GetProperty("id").GetGuid()));
        Assert.Equal([newer], (await typed.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(n => n.GetProperty("id").GetGuid()));
        Assert.Equal([older], (await searched.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(n => n.GetProperty("id").GetGuid()));
        Assert.All((await withXml.ReadJsonAsync()).GetProperty("data").EnumerateArray(), n => Assert.Equal("<xml/>", n.GetProperty("xml_content").GetString()));
    }

    /// <summary>A filter that is not valid is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task List_RefusesInvalidFilters()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaNotificationInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{Root}?direction=sideways&type=XX&per_page=500&search={new string('a', 101)}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        Assert.True(errors.TryGetProperty("direction", out _));
        Assert.True(errors.TryGetProperty("type", out _));
        Assert.True(errors.TryGetProperty("search", out _));
        Assert.True(errors.TryGetProperty("per_page", out _));
    }

    /// <summary>A notification is shown, with its XML on request; one of another company is not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Show_ReturnsTheNotification()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaNotificationShow");
        var invoice = await factory.AddTransmissionAsync(world.Tenant);
        var notification = await factory.AddNotificationAsync(world.Tenant, invoice.Id);
        var foreignInvoice = await factory.AddTransmissionAsync(world.Foreign);
        var foreign = await factory.AddNotificationAsync(world.Foreign, foreignInvoice.Id);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var plain = await client.GetAtAsync($"{Root}/{notification}");
        using var withXml = await client.GetAtAsync($"{Root}/{notification}?with_xml=true");
        using var other = await client.GetAtAsync($"{Root}/{foreign}");
        using var missing = await client.GetAtAsync($"{Root}/{Guid.NewGuid()}");

        var data = await plain.DataAsync();
        Assert.Equal(invoice.Id, data.GetProperty("transmission_id").GetGuid());
        Assert.Equal("RC", data.GetProperty("notify_type").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("xml_content").ValueKind);
        Assert.Equal("<xml/>", (await withXml.DataAsync()).GetProperty("xml_content").GetString());
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal("aruba_notification_not_found", (await missing.ReadJsonAsync()).GetProperty("code").GetString());
    }

    /// <summary>The remote read gives the notification as Aruba holds it, and keeps the XML when the notification has none.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Remote_ReadsTheNotificationFromAruba()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaNotificationRemote");
        var invoice = await factory.AddTransmissionAsync(world.Tenant);
        var published = await factory.AddNotificationAsync(world.Tenant, invoice.Id, "RC", filename: "PUBLISHED_RC_001.xml");
        var stored = await factory.AddNotificationAsync(world.Tenant, invoice.Id, "MT", filename: "STORED_MT_001.xml");
        var unknown = await factory.AddNotificationAsync(world.Tenant, invoice.Id, "NE", filename: "UNKNOWN_NE_001.xml");
        _ = await ClearXmlAsync(published);
        var at = new DateTime(2026, 3, 6, 9, 0, 0, DateTimeKind.Utc);
        factory.Gateway().PublishNotification(ArubaDirections.In, invoice.ArubaId, new ArubaNotificationFile("PUBLISHED_RC_001.xml", "RC", "IT01.xml", "SDI-N", "delivered", OutcomeCode: null, at, "<remote/>"));
        factory.Gateway().PublishNotification(ArubaDirections.In, invoice.ArubaId, new ArubaNotificationFile("STORED_MT_001.xml", "MT", InvoiceFilename: null, SdiId: null, Result: null, OutcomeCode: null, at, "<other/>"));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var fetched = await client.GetAtAsync($"{Root}/{published}/remote");
        using var kept = await client.GetAtAsync($"{Root}/{stored}/remote");
        using var notAtAruba = await client.GetAtAsync($"{Root}/{unknown}/remote");
        using var missing = await client.GetAtAsync($"{Root}/{Guid.NewGuid()}/remote");

        var data = await fetched.DataAsync();
        Assert.Equal("PUBLISHED_RC_001.xml", data.GetProperty("filename").GetString());
        Assert.Equal("delivered", data.GetProperty("result").GetString());
        Assert.Equal("<remote/>", data.GetProperty("xml").GetString());
        Assert.Equal("<remote/>", (await factory.ReadRowAsync<ArubaNotification>(published)).XmlContent);
        Assert.Equal("<xml/>", (await kept.DataAsync()).GetProperty("xml").GetString());
        Assert.Equal(HttpStatusCode.NotFound, notAtAruba.StatusCode);
        Assert.Equal("aruba_file_not_found", (await notAtAruba.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("aruba_notification_not_found", (await missing.ReadJsonAsync()).GetProperty("code").GetString());
    }

    /// <summary>The routes need a session and the invoicing module.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_AreProtected()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaNotificationAccess");
        var invoice = await factory.AddTransmissionAsync(world.Tenant);
        var notification = await factory.AddNotificationAsync(world.Tenant, invoice.Id);
        var deniedEmail = await factory.AddInvoicingDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);

        foreach (var path in new[] { Root, $"{Root}/{notification}", $"{Root}/{notification}/remote" })
        {
            using var noSession = await anonymous.GetAtAsync(path);
            using var noModule = await denied.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, noSession.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, noModule.StatusCode);
        }
    }

    private Task<bool> ClearXmlAsync(Guid notification) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<ArubaNotification>().IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == notification);
            row!.XmlContent = null;
            _ = await ctx.SaveChangesAsync();
            return true;
        });
}
