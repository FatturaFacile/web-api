// <copyright file="MobileSyncAndPayslipsHttpTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Mobile.Sync;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class MobileSyncAndPayslipsHttpTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Sync = MobileTestSupport.Root + "/sync";

    private const string Payslips = MobileTestSupport.Root + "/payslips";

    private const string Sites = MobileTestSupport.Root + "/work-sites";

    private const string Shifts = MobileTestSupport.Root + "/shifts";

    [Fact]
    public async Task Entities_ListWhatTheUserMaySync()
    {
        var world = await factory.SeedMobileWorldAsync("mob-sync1");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var response = await member.GetAtAsync(Sync);
        using var forbidden = await denied.GetAtAsync(Sync);

        var data = await DataOf(response);
        var entities = data.GetProperty("entities").EnumerateArray().Select(e => e.GetString()).ToList();
        Assert.Contains("work_sites", entities);
        Assert.Contains("payslip_documents", entities);
        Assert.Equal(200, data.GetProperty("page_size").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Delta_RefusesUnknownEntitiesAndBadParameters()
    {
        var world = await factory.SeedMobileWorldAsync("mob-sync2");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var unknown = await member.GetAtAsync(Sync + "/nope");
        using var limit = await member.GetAtAsync(Sync + "/work_sites?limit=0");
        using var cursor = await member.GetAtAsync(Sync + "/work_sites?cursor=garbage!");
        using var since = await member.GetAtAsync(Sync + "/work_sites?updated_since=yesterday");
        using var forbidden = await denied.GetAtAsync(Sync + "/work_sites");

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, limit.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cursor.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, since.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Delta_PagesByCursor_AndAnnouncesDeletions()
    {
        var world = await factory.SeedMobileWorldAsync("mob-sync3");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var first = await CreateSiteAsync(owner, "First");
        var second = await CreateSiteAsync(owner, "Second");

        using var page1 = await member.GetAtAsync(Sync + "/work_sites?limit=1");
        var one = await DataOf(page1);
        var cursor = one.GetProperty("next_cursor").GetString();
        using var page2 = await member.GetAtAsync(Sync + "/work_sites?limit=1&cursor=" + Uri.EscapeDataString(cursor!));
        var two = await DataOf(page2);

        Assert.True(one.GetProperty("has_more").GetBoolean());
        Assert.Equal(first, Assert.Single(one.GetProperty("data").EnumerateArray()).GetProperty("id").GetGuid());
        Assert.False(two.GetProperty("has_more").GetBoolean());
        Assert.Equal(JsonValueKind.Null, two.GetProperty("next_cursor").ValueKind);
        var secondRow = Assert.Single(two.GetProperty("data").EnumerateArray());
        Assert.Equal(second, secondRow.GetProperty("id").GetGuid());
        Assert.Equal("Second", secondRow.GetProperty("name").GetString());
        Assert.False(string.IsNullOrEmpty(two.GetProperty("server_time").GetString()));

        var before = DateTime.UtcNow.AddSeconds(-1);
        using var removed = await owner.DeleteAtAsync(Sites + "/" + first);
        using var delta = await member.GetAtAsync(Sync + "/work_sites?updated_since=" + Uri.EscapeDataString(Iso(before)));
        var changed = await DataOf(delta);

        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(first, Assert.Single(changed.GetProperty("deleted").EnumerateArray()).GetGuid());
        Assert.DoesNotContain(changed.GetProperty("data").EnumerateArray(), row => row.GetProperty("id").GetGuid() == first);
    }

    [Fact]
    public async Task Delta_ShowsOnlyTheOwnShiftsAndDocuments_WithoutTheSecrets()
    {
        var world = await factory.SeedMobileWorldAsync("mob-sync4");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var payroll = await factory.CreateBearerClientAsync(world.PayrollEmail);
        var start = DateTime.UtcNow.AddDays(1);
        foreach (var employee in new[] { world.MemberId, world.OwnerId })
        {
            using var shift = await owner.SendJsonAsync(HttpMethod.Post, Shifts, new { user_id = employee, starts_at = Iso(start), ends_at = Iso(start.AddHours(8)) });
            Assert.Equal(HttpStatusCode.Created, shift.StatusCode);
        }

        _ = await UploadAsync(payroll, world.MemberId);
        _ = await UploadAsync(payroll, world.OwnerId);

        using var shifts = await member.GetAtAsync(Sync + "/employee_shifts");
        using var documents = await member.GetAtAsync(Sync + "/payslip_documents");

        var shiftRow = Assert.Single((await DataOf(shifts)).GetProperty("data").EnumerateArray());
        Assert.Equal(world.MemberId, shiftRow.GetProperty("user_id").GetGuid());
        var documentRow = Assert.Single((await DataOf(documents)).GetProperty("data").EnumerateArray());
        Assert.Equal(world.MemberId, documentRow.GetProperty("user_id").GetGuid());
        Assert.False(documentRow.TryGetProperty("file_path", out _));
        Assert.False(documentRow.TryGetProperty("read_ip", out _));
    }

    [Fact]
    public async Task Delta_ReadsEveryEntityOfTheCatalogue()
    {
        var world = await factory.SeedMobileWorldAsync("mob-sync5");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contact = await factory.AddContactAsync(world.TenantId, "Sync Customer");
        var warehouse = await factory.AddWarehouseAsync(world.TenantId, "Sync Main", city: "Lugano");

        foreach (var entry in MobileSyncCatalog.All)
        {
            using var response = await owner.GetAtAsync(Sync + "/" + entry.Name);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var rows = (await DataOf(response)).GetProperty("data").EnumerateArray().ToList();
            if (string.Equals(entry.Name, "contacts", StringComparison.Ordinal))
            {
                Assert.Equal(contact, Assert.Single(rows).GetProperty("id").GetGuid());
                Assert.False(string.IsNullOrEmpty(rows[0].GetProperty("type").GetString()));
            }
            else if (string.Equals(entry.Name, "warehouses", StringComparison.Ordinal))
            {
                Assert.Equal(warehouse, Assert.Single(rows).GetProperty("id").GetGuid());
                Assert.Equal("Lugano", rows[0].GetProperty("city").GetString());
            }
        }
    }

    [Fact]
    public async Task Delta_RecordsACompletedPassInTheManifestOfTheDevice()
    {
        var world = await factory.SeedMobileWorldAsync("mob-sync6");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        _ = await member.RegisterDeviceAsync("dev-sync");

        using var pass = await member.SendJsonAsync(HttpMethod.Get, Sync + "/work_sites", null, "dev-sync");
        using var again = await member.SendJsonAsync(HttpMethod.Get, Sync + "/work_sites", null, "dev-sync");
        using var manifest = await member.SendJsonAsync(HttpMethod.Get, MobileTestSupport.Root + "/devices/current/manifest", null, "dev-sync");

        Assert.Equal(HttpStatusCode.OK, pass.StatusCode);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        var entry = Assert.Single((await DataOf(manifest)).EnumerateArray());
        Assert.Equal("work_sites", entry.GetProperty("entity_name").GetString());
        Assert.NotEqual(JsonValueKind.Null, entry.GetProperty("last_synced_at").ValueKind);
    }

    [Fact]
    public async Task Payslips_AreListedFilteredDownloadedAndAcknowledgedByTheirOwner()
    {
        var world = await factory.SeedMobileWorldAsync("mob-pay1");
        using var payroll = await factory.CreateBearerClientAsync(world.PayrollEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(world.StrangerEmail);
        var payslip = await UploadAsync(payroll, world.MemberId);
        var cu = await UploadAsync(payroll, world.MemberId, "cu");

        using var all = await member.GetAtAsync(Payslips);
        using var onlyCu = await member.GetAtAsync(Payslips + "?type=cu&year=2026");
        using var wrongYear = await member.GetAtAsync(Payslips + "?year=1999");
        using var wrongType = await member.GetAtAsync(Payslips + "?type=bonus");
        using var wrongPaging = await member.GetAtAsync(Payslips + "?per_page=0");
        using var notYours = await owner.GetAtAsync(Payslips);

        Assert.Equal(2, (await DataOf(all)).GetArrayLength());
        Assert.Equal(cu, Assert.Single((await DataOf(onlyCu)).EnumerateArray()).GetProperty("id").GetGuid());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongPaging.StatusCode);
        Assert.Empty((await DataOf(notYours)).EnumerateArray());

        using var download = await member.GetAtAsync(Payslips + "/" + payslip + "/download");
        var bytes = await download.Content.ReadAsByteArrayAsync();
        using var after = await member.GetAtAsync(Payslips + "?type=payslip");
        using var firstReceipt = await member.SendJsonAsync(HttpMethod.Post, Payslips + "/" + cu + "/read-receipt", null);
        using var secondReceipt = await member.SendJsonAsync(HttpMethod.Post, Payslips + "/" + cu + "/read-receipt", null);

        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal("application/pdf", download.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("%PDF", System.Text.Encoding.ASCII.GetString(bytes), StringComparison.Ordinal);
        Assert.Contains("March payslip.pdf", download.Content.Headers.ContentDisposition?.ToString(), StringComparison.Ordinal);
        Assert.NotEqual(JsonValueKind.Null, Assert.Single((await DataOf(after)).EnumerateArray()).GetProperty("read_at").ValueKind);
        var receipt = await DataOf(firstReceipt);
        Assert.Equal(cu, receipt.GetProperty("id").GetGuid());
        Assert.NotEqual(JsonValueKind.Null, receipt.GetProperty("read_at").ValueKind);
        Assert.Equal(receipt.GetProperty("read_at").GetDateTime(), (await DataOf(secondReceipt)).GetProperty("read_at").GetDateTime());

        using var foreignOwner = await owner.GetAtAsync(Payslips + "/" + payslip + "/download");
        using var foreignTenant = await stranger.GetAtAsync(Payslips + "/" + payslip + "/download");
        using var unknown = await member.GetAtAsync(Payslips + "/" + Guid.NewGuid() + "/download");
        using var unknownReceipt = await member.SendJsonAsync(HttpMethod.Post, Payslips + "/" + Guid.NewGuid() + "/read-receipt", null);
        Assert.Equal(HttpStatusCode.NotFound, foreignOwner.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTenant.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownReceipt.StatusCode);
    }

    [Fact]
    public async Task Payslips_ReadReceiptNamesTheDeviceTheDocumentWasOpenedOn()
    {
        var world = await factory.SeedMobileWorldAsync("mob-pay2");
        using var payroll = await factory.CreateBearerClientAsync(world.PayrollEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        _ = await member.RegisterDeviceAsync("dev-pay");
        var payslip = await UploadAsync(payroll, world.MemberId);

        using var receipt = await member.SendJsonAsync(HttpMethod.Post, Payslips + "/" + payslip + "/read-receipt", null, "dev-pay");
        using var listed = await member.GetAtAsync(Payslips);

        Assert.Equal(HttpStatusCode.OK, receipt.StatusCode);
        Assert.Equal("dev-pay", Assert.Single((await DataOf(listed)).EnumerateArray()).GetProperty("read_device_id").GetString());
    }

    private static string Iso(DateTime value) => value.ToString("O", CultureInfo.InvariantCulture);

    private static async Task<JsonElement> DataOf(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("data").Clone();

    private static async Task<Guid> CreateSiteAsync(HttpClient owner, string name)
    {
        using var response = await owner.SendJsonAsync(HttpMethod.Post, Sites, new { name, latitude = 46.01, longitude = 8.96 });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await DataOf(response)).GetProperty("id").GetGuid();
    }

    private static async Task<Guid> UploadAsync(HttpClient payroll, Guid employee, string type = "payslip")
    {
        using var response = await payroll.UploadPayslipAsync(employee, documentType: type);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await DataOf(response)).GetProperty("id").GetGuid();
    }
}
