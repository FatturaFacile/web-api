// <copyright file="ArubaInvoiceDetailsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The detail, the notifications, the state and the files of one invoice sent or received through Aruba, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ArubaInvoiceDetailsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Incoming = ArubaTestSupport.Root + "/invoices-in";
    private const string Outgoing = ArubaTestSupport.Root + "/invoices-out";

    /// <summary>An invoice is shown with its notifications, oldest first, and the XML of a notification only when it is asked for.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Show_ReturnsTheInvoiceWithItsNotifications()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaShow");
        var invoice = await factory.AddTransmissionAsync(world.Tenant);
        _ = await factory.AddNotificationAsync(world.Tenant, invoice.Id, "MC", new DateTime(2026, 3, 8, 9, 0, 0, DateTimeKind.Utc), "B_MC_001.xml");
        _ = await factory.AddNotificationAsync(world.Tenant, invoice.Id, "RC", new DateTime(2026, 3, 6, 9, 0, 0, DateTimeKind.Utc), "A_RC_001.xml");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var plain = await client.GetAtAsync($"{Incoming}/{invoice.Id}");
        using var withXml = await client.GetAtAsync($"{Incoming}/{invoice.Id}?with_xml=1");

        var data = await plain.DataAsync();
        Assert.Equal(invoice.Id, data.GetProperty("id").GetGuid());
        Assert.Equal(["RC", "MC"], data.GetProperty("notifications").EnumerateArray().Select(n => n.GetProperty("notify_type").GetString()));
        Assert.All(data.GetProperty("notifications").EnumerateArray(), n => Assert.Equal(System.Text.Json.JsonValueKind.Null, n.GetProperty("xml_content").ValueKind));
        Assert.Empty(data.GetProperty("esiti").EnumerateArray());
        var detailed = await withXml.DataAsync();
        Assert.All(detailed.GetProperty("notifications").EnumerateArray(), n => Assert.Equal("<xml/>", n.GetProperty("xml_content").GetString()));
    }

    /// <summary>An invoice of the other direction, of another company or unknown is not found, whatever the route.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_AreNotFoundForTheWrongDirectionCompanyOrId()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaNotFound");
        var received = await factory.AddTransmissionAsync(world.Tenant);
        var foreign = await factory.AddTransmissionAsync(world.Foreign);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var wrongDirection = await client.GetAtAsync($"{Outgoing}/{received.Id}");
        using var otherCompany = await client.GetAtAsync($"{Incoming}/{foreign.Id}/notifications");
        using var unknownSync = await client.PostJsonAsync($"{Incoming}/{Guid.NewGuid()}/notifications/sync", new { });
        using var unknownRefresh = await client.PostJsonAsync($"{Incoming}/{Guid.NewGuid()}/refresh", new { });
        using var unknownXml = await client.GetAtAsync($"{Incoming}/{Guid.NewGuid()}/xml");
        using var unknownPreview = await client.GetAtAsync($"{Incoming}/{Guid.NewGuid()}/preview");

        foreach (var response in new[] { wrongDirection, otherCompany, unknownSync, unknownRefresh, unknownXml, unknownPreview })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal("aruba_transmission_not_found", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }
    }

    /// <summary>The notifications of an invoice are listed oldest first, with the XML only on request.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Notifications_AreListedOldestFirst()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaNotifications");
        var invoice = await factory.AddTransmissionAsync(world.Tenant);
        _ = await factory.AddNotificationAsync(world.Tenant, invoice.Id, "NE", new DateTime(2026, 3, 9, 9, 0, 0, DateTimeKind.Utc), "C_NE_001.xml");
        _ = await factory.AddNotificationAsync(world.Tenant, invoice.Id, "RC", new DateTime(2026, 3, 6, 9, 0, 0, DateTimeKind.Utc), "A_RC_001.xml");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var plain = await client.GetAtAsync($"{Incoming}/{invoice.Id}/notifications");
        using var withXml = await client.GetAtAsync($"{Incoming}/{invoice.Id}/notifications?with_xml=true");

        var rows = await plain.DataAsync();
        Assert.Equal(["RC", "NE"], rows.EnumerateArray().Select(n => n.GetProperty("notify_type").GetString()));
        Assert.Equal(invoice.Id, rows[0].GetProperty("transmission_id").GetGuid());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, rows[0].GetProperty("xml_content").ValueKind);
        Assert.Equal("<xml/>", (await withXml.DataAsync())[0].GetProperty("xml_content").GetString());
    }

    /// <summary>The synchronisation keeps the notifications Aruba holds once, and the state of an issued invoice follows them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sync_KeepsTheNewNotificationsAndMovesTheState()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaSync");
        var invoice = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.Out, t =>
        {
            t.SdiId = null;
            t.Status = ArubaInvoiceStatuses.Sent;
        });
        factory.Gateway().PublishNotification(
            ArubaDirections.Out,
            invoice.ArubaId,
            new ArubaNotificationFile("IT01_RC_001.xml", "RC", "IT01_00001.xml", "SDI-77", "delivered", OutcomeCode: null, new DateTime(2026, 3, 6, 9, 0, 0, DateTimeKind.Utc), "<rc/>"));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await client.PostJsonAsync($"{Outgoing}/{invoice.Id}/notifications/sync", new { });
        using var second = await client.PostJsonAsync($"{Outgoing}/{invoice.Id}/notifications/sync?with_xml=1", new { });

        var data = await first.DataAsync();
        Assert.Equal("delivered", data.GetProperty("status").GetString());
        Assert.Equal("SDI-77", data.GetProperty("sdi_id").GetString());
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, data.GetProperty("last_synced_at").ValueKind);
        Assert.Single(data.GetProperty("notifications").EnumerateArray());
        var repeated = await second.DataAsync();
        var notification = Assert.Single(repeated.GetProperty("notifications").EnumerateArray());
        Assert.Equal("<rc/>", notification.GetProperty("xml_content").GetString());
    }

    /// <summary>An invoice Aruba has no identifier for has nothing to synchronise and is returned as it is.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sync_ReturnsAnInvoiceWithoutArubaIdentifierAsItIs()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaSyncNoId");
        var invoice = await factory.AddTransmissionAsync(world.Tenant, configure: t => t.ArubaId = null);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostJsonAsync($"{Incoming}/{invoice.Id}/notifications/sync", new { });

        var data = await response.DataAsync();
        Assert.Equal("received", data.GetProperty("status").GetString());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, data.GetProperty("last_synced_at").ValueKind);
    }

    /// <summary>A refresh copies the state of Aruba; an invoice Aruba does not know, or whose state is final, is kept as it is.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Refresh_CopiesTheStateOfAruba()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaRefresh");
        var processing = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.Out, t =>
        {
            t.Status = ArubaInvoiceStatuses.Processing;
            t.SdiId = null;
        });
        var unknown = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.Out, t => t.Status = ArubaInvoiceStatuses.Processing);
        var settled = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.Out, t => t.Status = ArubaInvoiceStatuses.Accepted);
        var noIdentifier = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.Out, t => t.ArubaId = null);
        var now = new DateTime(2026, 3, 7, 10, 0, 0, DateTimeKind.Utc);
        factory.Gateway().SetInvoiceState(ArubaDirections.Out, processing.ArubaId, new ArubaInvoiceState(ArubaInvoiceStatuses.Sent, 10, "Sent to the SDI", "SDI-9", PddAvailable: true, [new ArubaAsyncError("E1", "Broken")], now));
        factory.Gateway().SetInvoiceState(ArubaDirections.Out, settled.ArubaId, new ArubaInvoiceState(ArubaInvoiceStatuses.Sent, 10, null, null, PddAvailable: false, [], now));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var refreshed = await client.PostJsonAsync($"{Outgoing}/{processing.Id}/refresh", new { });
        using var notKnown = await client.PostJsonAsync($"{Outgoing}/{unknown.Id}/refresh", new { });
        using var final = await client.PostJsonAsync($"{Outgoing}/{settled.Id}/refresh", new { });
        using var without = await client.PostJsonAsync($"{Outgoing}/{noIdentifier.Id}/refresh", new { });

        var data = await refreshed.DataAsync();
        Assert.Equal("sent", data.GetProperty("status").GetString());
        Assert.Equal(10, data.GetProperty("status_code").GetInt32());
        Assert.Equal("SDI-9", data.GetProperty("sdi_id").GetString());
        Assert.True(data.GetProperty("pdd_available").GetBoolean());
        Assert.Equal("E1", Assert.Single(data.GetProperty("async_errors").EnumerateArray()).GetProperty("code").GetString());
        Assert.Equal("processing", (await notKnown.DataAsync()).GetProperty("status").GetString());
        Assert.Equal("accepted", (await final.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, without.StatusCode);
    }

    /// <summary>The XML file is fetched from Aruba once and served from the stored copy afterwards; a signed file keeps its media type.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Xml_IsFetchedOnceAndThenServedFromTheStoredCopy()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaXml");
        var plain = await factory.AddTransmissionAsync(world.Tenant);
        var signed = await factory.AddTransmissionAsync(world.Tenant, configure: t => t.Filename = "IT01_00002.xml.p7m");
        var missing = await factory.AddTransmissionAsync(world.Tenant);
        var noIdentifier = await factory.AddTransmissionAsync(world.Tenant, configure: t => t.ArubaId = null);
        factory.Gateway().Publish(ArubaDirections.In, plain.ArubaId, ArubaDownloadTypes.Xml, "<a/>"u8.ToArray());
        factory.Gateway().Publish(ArubaDirections.In, signed.ArubaId, ArubaDownloadTypes.Xml, "<b/>"u8.ToArray());
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await client.GetAtAsync($"{Incoming}/{plain.Id}/xml");
        factory.Gateway().Publish(ArubaDirections.In, plain.ArubaId, ArubaDownloadTypes.Xml, "<changed/>"u8.ToArray());
        using var second = await client.GetAtAsync($"{Incoming}/{plain.Id}/xml");
        using var p7m = await client.GetAtAsync($"{Incoming}/{signed.Id}/xml");
        using var notPublished = await client.GetAtAsync($"{Incoming}/{missing.Id}/xml");
        using var withoutId = await client.GetAtAsync($"{Incoming}/{noIdentifier.Id}/xml");

        Assert.Equal("application/xml", first.Content.Headers.ContentType?.MediaType);
        Assert.Equal("<a/>", await first.Content.ReadAsStringAsync());
        Assert.Equal("<a/>", await second.Content.ReadAsStringAsync());
        Assert.Equal("application/pkcs7-mime", p7m.Content.Headers.ContentType?.MediaType);
        Assert.Equal("nosniff", first.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal(HttpStatusCode.NotFound, notPublished.StatusCode);
        Assert.Equal("aruba_document_unavailable", (await notPublished.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, withoutId.StatusCode);
        Assert.True((await factory.ReadRowAsync<ArubaTransmission>(plain.Id)).XmlPath is not null);
    }

    /// <summary>The ZIP archive and the proof of preservation are served when Aruba has them and are not found otherwise.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ZipAndPdd_AreServedWhenArubaHasThem()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaZip");
        var invoice = await factory.AddTransmissionAsync(world.Tenant, configure: t => t.PddAvailable = true);
        var bare = await factory.AddTransmissionAsync(world.Tenant);
        factory.Gateway().Publish(ArubaDirections.In, invoice.ArubaId, ArubaDownloadTypes.Zip, "zip"u8.ToArray());
        factory.Gateway().Publish(ArubaDirections.In, invoice.ArubaId, ArubaDownloadTypes.Pdd, "%PDF"u8.ToArray());
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var zip = await client.GetAtAsync($"{Incoming}/{invoice.Id}/zip");
        using var pdd = await client.GetAtAsync($"{Incoming}/{invoice.Id}/pdd");
        using var noZip = await client.GetAtAsync($"{Incoming}/{bare.Id}/zip");
        using var noPdd = await client.GetAtAsync($"{Incoming}/{bare.Id}/pdd");

        Assert.Equal("application/zip", zip.Content.Headers.ContentType?.MediaType);
        Assert.Equal("zip", await zip.Content.ReadAsStringAsync());
        Assert.Equal("application/pdf", pdd.Content.Headers.ContentType?.MediaType);
        Assert.Equal("%PDF", await pdd.Content.ReadAsStringAsync());
        Assert.Equal("aruba_document_unavailable", (await noZip.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("aruba_pdd_not_available", (await noPdd.ReadJsonAsync()).GetProperty("code").GetString());
        var row = await factory.ReadRowAsync<ArubaTransmission>(invoice.Id);
        Assert.True(row.ZipPath is not null && row.PddPath is not null);
    }

    /// <summary>The preview renders the FatturaPA file as HTML and refuses a file that is not an invoice.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Preview_RendersTheInvoiceFile()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaPreview");
        var invoice = await factory.AddTransmissionAsync(world.Tenant);
        var broken = await factory.AddTransmissionAsync(world.Tenant);
        var missing = await factory.AddTransmissionAsync(world.Tenant);
        factory.Gateway().Publish(ArubaDirections.In, invoice.ArubaId, ArubaDownloadTypes.Xml, Encoding.UTF8.GetBytes(FatturaPaTestXml.Build(new FatturaPaSpec { RecipientVat = world.VatNumber, Number = "PREVIEW-1" })));
        factory.Gateway().Publish(ArubaDirections.In, broken.ArubaId, ArubaDownloadTypes.Xml, "not an invoice"u8.ToArray());
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var rendered = await client.GetAtAsync($"{Incoming}/{invoice.Id}/preview");
        using var again = await client.GetAtAsync($"{Incoming}/{invoice.Id}/preview");
        using var notInvoice = await client.GetAtAsync($"{Incoming}/{broken.Id}/preview");
        using var notPublished = await client.GetAtAsync($"{Incoming}/{missing.Id}/preview");

        var html = (await rendered.DataAsync()).GetProperty("html").GetString();
        Assert.Contains("<!DOCTYPE html>", html, StringComparison.Ordinal);
        Assert.Contains("PREVIEW-1", html, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notInvoice.StatusCode);
        Assert.Equal("aruba_document_unavailable", (await notPublished.ReadJsonAsync()).GetProperty("code").GetString());
    }

    /// <summary>The remote search lists what Aruba keeps for the direction, filtered, and validates its parameters.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Remote_SearchesTheInvoicesArubaKeeps()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaRemote");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await client.PostJsonAsync(ArubaTestSupport.Root + "/simulator/received-invoice", new { });
        var day = DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var window = $"creation_start_date={day}&creation_end_date={day}";

        using var all = await client.GetAtAsync($"{Incoming}/remote?{window}");
        using var filtered = await client.GetAtAsync($"{Incoming}/remote?{window}&sender_vatcode={ArubaSimulatedInvoiceXml.SupplierVatCode}&status=received&document_type=FPR12&size=1&page=1");
        using var none = await client.GetAtAsync($"{Incoming}/remote?{window}&sender_vatcode=00000000000");
        using var issued = await client.GetAtAsync($"{Outgoing}/remote?{window}");
        using var invalid = await client.GetAtAsync($"{Incoming}/remote?creation_start_date=2026-03-10&creation_end_date=2026-03-01&size=500&page=0&sender_country=ITA&sender_vatcode={new string('1', 31)}");
        using var missing = await client.GetAtAsync($"{Incoming}/remote");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var page = await all.DataAsync();
        Assert.True(page.GetProperty("total_elements").GetInt32() >= 1);
        Assert.Equal("received", page.GetProperty("content")[0].GetProperty("status").GetString());
        Assert.Equal(1, (await filtered.DataAsync()).GetProperty("size").GetInt32());
        Assert.Equal(0, (await none.DataAsync()).GetProperty("total_elements").GetInt32());
        Assert.Equal(HttpStatusCode.OK, issued.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var errors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        Assert.True(errors.TryGetProperty("creation_end_date", out _));
        Assert.True(errors.TryGetProperty("size", out _));
        Assert.True(errors.TryGetProperty("page", out _));
        Assert.True(errors.TryGetProperty("sender_country", out _));
        Assert.True(errors.TryGetProperty("sender_vatcode", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
    }

    /// <summary>Every route of an invoice needs a session and the invoicing module; the routes that change something need write access.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_AreProtected()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaDetailsAccess");
        var invoice = await factory.AddTransmissionAsync(world.Tenant);
        var deniedEmail = await factory.AddInvoicingDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        string[] reads = [string.Empty, "/notifications", "/xml", "/zip", "/pdd", "/preview"];
        string[] writes = ["/notifications/sync", "/refresh"];

        foreach (var suffix in reads)
        {
            using var noSession = await anonymous.GetAtAsync($"{Incoming}/{invoice.Id}{suffix}");
            using var noModule = await denied.GetAtAsync($"{Incoming}/{invoice.Id}{suffix}");
            Assert.Equal(HttpStatusCode.Unauthorized, noSession.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, noModule.StatusCode);
        }

        foreach (var suffix in writes)
        {
            using var noSession = await anonymous.PostJsonAsync($"{Incoming}/{invoice.Id}{suffix}", new { });
            using var noModule = await denied.PostJsonAsync($"{Incoming}/{invoice.Id}{suffix}", new { });
            using var readOnly = await reader.PostJsonAsync($"{Incoming}/{invoice.Id}{suffix}", new { });
            Assert.Equal(HttpStatusCode.Unauthorized, noSession.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, noModule.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        }

        using var remote = await anonymous.GetAtAsync($"{Incoming}/remote");
        Assert.Equal(HttpStatusCode.Unauthorized, remote.StatusCode);
    }
}
