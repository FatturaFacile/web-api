// <copyright file="DocumentTrustPreservationSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The settings of the preservation archive over HTTP: retention years per class, the confirmation of the accountant and the time stamp authority.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DocumentTrustPreservationSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DocumentTrustTestSupport.Root + "/preservation-settings";
    private const string Packages = DocumentTrustTestSupport.Root + "/preservation-packages";

    /// <summary>A company that never saved the settings keeps every class for ten years and has no time stamp authority.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Show_ReturnsTheDefaults()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustSettingsShow");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var shown = await owner.GetAtAsync(Route);
        using var read = await reader.GetAtAsync(Route);
        using var denied = await member.GetAtAsync(Route);
        using var unauthorized = await anonymous.GetAtAsync(Route);
        var data = (await shown.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(PreservationDocumentClasses.All.Count, data.GetProperty("retention_years").EnumerateObject().Count());
        Assert.All(data.GetProperty("retention_years").EnumerateObject(), p => Assert.Equal(10, p.Value.GetInt32()));
        Assert.Empty(data.GetProperty("configured_years").EnumerateObject());
        Assert.Equal(10, data.GetProperty("default_years").GetInt32());
        Assert.False(data.GetProperty("confirmed_by_accountant").GetBoolean());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("notes").ValueKind);
        Assert.False(data.GetProperty("timestamp").GetProperty("enabled").GetBoolean());
        Assert.Null(await factory.StoredSettingAsync(world.Tenant));
    }

    /// <summary>The years, the confirmation, the notes and the authority are saved, the credentials are stored protected and never come back, and a field that is absent stays.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Update_SavesTheSettings()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustSettingsSave");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, adminEmail) = await factory.AddAdministratorAsync(world.Tenant, "settings");
        using var administrator = await factory.CreateBearerClientAsync(adminEmail);

        using var saved = await owner.PutAsJsonAsync(Route, new
        {
            retention_years = new Dictionary<string, object> { ["sales_invoice"] = 12, ["payslip"] = "5" },
            confirmed_by_accountant = true,
            notes = "  Agreed with the accountant  ",
            timestamp = new
            {
                tsa_url = DocumentTrustSettingsTestSupport.PublicTsaUrl,
                tsa_username = "user",
                tsa_password = "secret",
                tsa_provider_name = " Example TSA ",
                tsa_declared_qualified = true,
            },
        });
        var body = await saved.ReadJsonAsync();
        var data = body.GetProperty("data");
        var stored = await factory.StoredSettingAsync(world.Tenant);
        using var notesOnly = await administrator.PutAsJsonAsync(Route, new { notes = "Second" });
        var after = (await notesOnly.ReadJsonAsync()).GetProperty("data");
        using var cleared = await owner.PutAsJsonAsync(Route, new { retention_years = (object?)null, confirmed_by_accountant = false, timestamp = new { tsa_url = (string?)null, tsa_password = (string?)null } });
        var empty = (await cleared.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(12, data.GetProperty("retention_years").GetProperty("sales_invoice").GetInt32());
        Assert.Equal(5, data.GetProperty("retention_years").GetProperty("payslip").GetInt32());
        Assert.Equal(10, data.GetProperty("retention_years").GetProperty("journal_book").GetInt32());
        Assert.Equal(2, data.GetProperty("configured_years").EnumerateObject().Count());
        Assert.True(data.GetProperty("confirmed_by_accountant").GetBoolean());
        Assert.Equal(world.Owner, data.GetProperty("retention_confirmed_by").GetGuid());
        Assert.Equal("Agreed with the accountant", data.GetProperty("notes").GetString());
        var timestamp = data.GetProperty("timestamp");
        Assert.Equal(DocumentTrustSettingsTestSupport.PublicTsaUrl, timestamp.GetProperty("tsa_url").GetString());
        Assert.Equal("Example TSA", timestamp.GetProperty("tsa_provider_name").GetString());
        Assert.True(timestamp.GetProperty("tsa_declared_qualified").GetBoolean());
        Assert.True(timestamp.GetProperty("has_username").GetBoolean());
        Assert.True(timestamp.GetProperty("has_password").GetBoolean());
        Assert.True(timestamp.GetProperty("enabled").GetBoolean());
        Assert.DoesNotContain("secret", body.GetRawText(), StringComparison.Ordinal);
        Assert.NotNull(stored);
        Assert.NotEqual("secret", stored.TsaPassword);
        Assert.NotEqual("user", stored.TsaUsername);
        Assert.False(string.IsNullOrEmpty(stored.TsaPassword));
        Assert.Equal(HttpStatusCode.OK, notesOnly.StatusCode);
        Assert.Equal("Second", after.GetProperty("notes").GetString());
        Assert.Equal(12, after.GetProperty("retention_years").GetProperty("sales_invoice").GetInt32());
        Assert.True(after.GetProperty("confirmed_by_accountant").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, cleared.StatusCode);
        Assert.Empty(empty.GetProperty("configured_years").EnumerateObject());
        Assert.False(empty.GetProperty("confirmed_by_accountant").GetBoolean());
        Assert.False(empty.GetProperty("timestamp").GetProperty("enabled").GetBoolean());
        Assert.False(empty.GetProperty("timestamp").GetProperty("has_password").GetBoolean());
        Assert.True(empty.GetProperty("timestamp").GetProperty("has_username").GetBoolean());
    }

    /// <summary>Only known classes with years from 1 to 100 and a public https authority are accepted, and only by owners and administrators.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Update_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustSettingsRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var bad = new (object Body, string Field)[]
        {
            (new { retention_years = new { letters = 5 } }, "retention_years.letters"),
            (new { retention_years = new { sales_invoice = 0 } }, "retention_years.sales_invoice"),
            (new { retention_years = new { sales_invoice = 101 } }, "retention_years.sales_invoice"),
            (new { retention_years = new { sales_invoice = "many" } }, "retention_years.sales_invoice"),
            (new { retention_years = new { sales_invoice = 1.5 } }, "retention_years.sales_invoice"),
            (new { retention_years = new[] { 5 } }, "retention_years.0"),
            (new { retention_years = "ten" }, "retention_years"),
            (new { confirmed_by_accountant = "maybe" }, "confirmed_by_accountant"),
            (new { notes = new string('n', 1001) }, "notes"),
            (new { notes = 5 }, "notes"),
            (new { timestamp = new { tsa_url = "http://example.com/tsa" } }, "timestamp.tsa_url"),
            (new { timestamp = new { tsa_url = "https://10.0.0.5/tsa" } }, "timestamp.tsa_url"),
            (new { timestamp = new { tsa_url = "https://user:pw@93.184.216.34/tsa" } }, "timestamp.tsa_url"),
            (new { timestamp = new { tsa_url = "https://93.184.216.34/" + new string('a', 2048) } }, "timestamp.tsa_url"),
            (new { timestamp = new { tsa_url = 5 } }, "timestamp.tsa_url"),
            (new { timestamp = new { tsa_username = new string('u', 256) } }, "timestamp.tsa_username"),
            (new { timestamp = new { tsa_password = new string('p', 256) } }, "timestamp.tsa_password"),
            (new { timestamp = new { tsa_provider_name = new string('n', 121) } }, "timestamp.tsa_provider_name"),
            (new { timestamp = new { tsa_declared_qualified = "perhaps" } }, "timestamp.tsa_declared_qualified"),
            (new { timestamp = "tsa" }, "timestamp"),
        };
        var failures = new List<(HttpStatusCode Status, bool HasField)>();
        foreach (var (body, field) in bad)
        {
            using var response = await owner.PutAsJsonAsync(Route, body);
            var errors = (await response.ReadJsonAsync()).GetProperty("errors");
            failures.Add((response.StatusCode, errors.TryGetProperty(field, out _)));
        }

        using var edge = await owner.PutAsJsonAsync(Route, new { retention_years = new { other = 100, vat_register = 1 }, notes = new string('n', 1000) });
        using var accountant = await factory.CreateBearerClientAsync(world.DeniedProcurementEmail);
        using var notManager = await accountant.PutAsJsonAsync(Route, new { notes = "x" });
        using var readOnly = await reader.PutAsJsonAsync(Route, new { notes = "x" });
        using var denied = await member.PutAsJsonAsync(Route, new { notes = "x" });
        using var unauthorized = await anonymous.PutAsJsonAsync(Route, new { notes = "x" });

        Assert.All(failures, failure => Assert.Equal((HttpStatusCode.UnprocessableEntity, true), failure));
        Assert.Equal(HttpStatusCode.OK, edge.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notManager.StatusCode);
        Assert.Equal("preservation_forbidden", (await notManager.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>A package closed after the settings are saved is kept for the years of its class, and for ten years when the class has none.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Close_ReadsTheRetentionOfTheClass()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustSettingsClose");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var configured = await factory.SeedPackageAsync(world.Tenant, "Configured", retentionUntil: null, PreservationPackageStatuses.Open, PreservationDocumentClasses.SalesInvoice);
        var other = await factory.SeedPackageAsync(world.Tenant, "Other", retentionUntil: null, PreservationPackageStatuses.Open, PreservationDocumentClasses.PurchaseInvoice);
        var dated = await factory.SeedPackageAsync(world.Tenant, "Dated", retentionUntil: null, PreservationPackageStatuses.Open, PreservationDocumentClasses.SalesInvoice);
        await factory.ChangePackageAsync(dated, p => p.PeriodTo = new DateOnly(2024, 12, 31));
        foreach (var id in new[] { configured, other, dated })
        {
            _ = await factory.SeedItemAsync(world.Tenant, id, 1, "invoice.xml");
        }

        using var saved = await owner.PutAsJsonAsync(Route, new { retention_years = new { sales_invoice = 3 } });
        using var closedConfigured = await owner.PostAtAsync($"{Packages}/{configured}/close");
        using var closedOther = await owner.PostAtAsync($"{Packages}/{other}/close");
        using var closedDated = await owner.PostAtAsync($"{Packages}/{dated}/close");
        var first = (await closedConfigured.ReadJsonAsync()).GetProperty("data");
        var second = (await closedOther.ReadJsonAsync()).GetProperty("data");
        var third = (await closedDated.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(3, first.GetProperty("retention_years").GetInt32());
        Assert.Equal("settings", first.GetProperty("retention_source").GetString());
        Assert.Contains(first.GetProperty("retention_until").GetString(), new[] { DocumentTrustTestSupport.Today.AddYears(3).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), DateOnly.FromDateTime(DateTime.UtcNow).AddYears(3).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) });
        Assert.Equal(10, second.GetProperty("retention_years").GetInt32());
        Assert.Equal("default", second.GetProperty("retention_source").GetString());
        Assert.Equal(3, third.GetProperty("retention_years").GetInt32());
        Assert.Equal("2027-12-31", third.GetProperty("retention_until").GetString());
    }

    /// <summary>A package closed with a time stamp authority is stamped with the unprotected credentials; when the authority fails the package is sealed without a time stamp.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Close_StampsThePackage()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustSettingsStamp");
        var stub = new StubTimestamper();
        await using var host = factory.WithTimestamper(stub);
        using var owner = await host.CreateClientAsync(world.OwnerEmail);
        var stamped = await factory.SeedPackageAsync(world.Tenant, "Stamped", retentionUntil: null, PreservationPackageStatuses.Open);
        var failed = await factory.SeedPackageAsync(world.Tenant, "Failed", retentionUntil: null, PreservationPackageStatuses.Open);
        var plain = await factory.SeedPackageAsync(world.Tenant, "Plain", retentionUntil: null, PreservationPackageStatuses.Open);
        foreach (var id in new[] { stamped, failed, plain })
        {
            _ = await factory.SeedItemAsync(world.Tenant, id, 1, "invoice.xml");
        }

        using var closedPlain = await owner.PostAtAsync($"{Packages}/{plain}/close");
        using var saved = await owner.PutAsJsonAsync(Route, new
        {
            timestamp = new { tsa_url = DocumentTrustSettingsTestSupport.PublicTsaUrl, tsa_username = "user", tsa_password = "secret", tsa_declared_qualified = true },
        });
        using var closedStamped = await owner.PostAtAsync($"{Packages}/{stamped}/close");

        // The authority keeps the last hash only: the failing close that follows replaces it
        var stampedHash = stub.LastHash;
        stub.Fail = true;
        using var closedFailed = await owner.PostAtAsync($"{Packages}/{failed}/close");
        var plainData = (await closedPlain.ReadJsonAsync()).GetProperty("data");
        var stampedData = (await closedStamped.ReadJsonAsync()).GetProperty("data");
        var failedData = (await closedFailed.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(JsonValueKind.Null, plainData.GetProperty("timestamped_at").ValueKind);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal("VE9LRU4=", stampedData.GetProperty("timestamp_token").GetString());
        Assert.Equal("93.184.216.34", stampedData.GetProperty("timestamp_provider").GetString());
        Assert.True(stampedData.GetProperty("timestamp_qualified").GetBoolean());
        Assert.Equal(JsonValueKind.String, stampedData.GetProperty("timestamped_at").ValueKind);
        Assert.Equal(stampedData.GetProperty("package_hash").GetString(), stampedHash);
        Assert.Equal(("user", "secret", DocumentTrustSettingsTestSupport.PublicTsaUrl), (stub.LastAuthority?.Username, stub.LastAuthority?.Password, stub.LastAuthority?.Url));
        Assert.Equal(HttpStatusCode.OK, closedFailed.StatusCode);
        Assert.Equal("closed", failedData.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, failedData.GetProperty("timestamped_at").ValueKind);
    }

    private sealed class StubTimestamper : IPreservationTimestamper
    {
        public bool Fail { get; set; }

        public string? LastHash { get; private set; }

        public PreservationTimestampAuthority? LastAuthority { get; private set; }

        public Task<PreservationTimestampReceipt> StampAsync(string sha256Hex, PreservationTimestampAuthority authority, CancellationToken cancellationToken)
        {
            LastHash = sha256Hex;
            LastAuthority = authority;
            return Fail
                ? throw new PreservationTimestampException("The authority is down.")
                : Task.FromResult(new PreservationTimestampReceipt("VE9LRU4=", new DateTime(2026, 5, 1, 12, 0, 0, DateTimeKind.Utc)));
        }
    }
}
