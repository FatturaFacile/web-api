// <copyright file="DigitalPreservationConfigurationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Application.DigitalPreservation;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using static FatturaFacile.IntegrationTests.Support.DigitalPreservationAdminTestSupport;
using static FatturaFacile.IntegrationTests.Support.DigitalPreservationTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The configuration, the connection test and the dashboard of the digital preservation over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DigitalPreservationConfigurationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>A company that never saved the configuration reads the defaults.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Show_ReturnsTheDefaults()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresConfigShow");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await reader.GetAtAsync(Configuration);
        using var denied = await member.GetAtAsync(Configuration);
        using var unauthorized = await anonymous.GetAtAsync(Configuration);
        var body = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("it", body.GetProperty("jurisdiction").GetString());
        Assert.Equal("local", body.GetProperty("provider").GetString());
        Assert.False(body.GetProperty("has_credentials").GetBoolean());
        Assert.False(body.GetProperty("has_tsa_credentials").GetBoolean());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("tsa_url").ValueKind);
        Assert.Equal("manual", body.GetProperty("auto_seal_frequency").GetString());
        Assert.Equal(10, body.GetProperty("default_retention_years").GetInt32());
        Assert.False(body.GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>Saving keeps the values, protects the credentials and never returns them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Save_StoresTheConfigurationAndProtectsTheCredentials()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresConfigSave");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var saved = await owner.PutAtAsync(Configuration, ConfigurationBody());
        var afterFirst = await factory.StoredConfigurationsAsync(world.Tenant);
        using var kept = await owner.PutAtAsync(Configuration, new
        {
            jurisdiction = "ch",
            provider = "swisscom",
            preservation_officer_name = "  ",
            auto_seal_frequency = "monthly",
            default_retention_years = 50,
            is_active = false,
        });
        using var shown = await reader.GetAtAsync(Configuration);
        var afterSecond = await factory.StoredConfigurationsAsync(world.Tenant);
        using var cleared = await owner.PutAtAsync(Configuration, new
        {
            jurisdiction = "it",
            provider = "local",
            credentials = new { },
            tsa_credentials = new { },
            auto_seal_frequency = "daily",
            default_retention_years = 10,
            is_active = true,
        });
        var body = (await saved.ReadJsonAsync()).GetProperty("data");
        var current = (await shown.ReadJsonAsync()).GetProperty("data");
        var final = (await cleared.ReadJsonAsync()).GetProperty("data");
        var stored = Assert.Single(await factory.StoredConfigurationsAsync(world.Tenant));

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal("both", body.GetProperty("jurisdiction").GetString());
        Assert.Equal("Mario Rossi", body.GetProperty("preservation_officer_name").GetString());
        Assert.Equal("RSSMRA80A01H501U", body.GetProperty("preservation_officer_tax_code").GetString());
        Assert.Equal(DocumentTrustSettingsTestSupport.PublicTsaUrl, body.GetProperty("tsa_url").GetString());
        Assert.True(body.GetProperty("has_credentials").GetBoolean());
        Assert.True(body.GetProperty("has_tsa_credentials").GetBoolean());
        Assert.Equal(12, body.GetProperty("default_retention_years").GetInt32());
        Assert.False(body.TryGetProperty("credentials", out _));
        var first = Assert.Single(afterFirst);
        Assert.NotNull(first.Credentials);
        Assert.NotNull(first.TsaCredentials);
        Assert.DoesNotContain("secret-value-123", first.Credentials, StringComparison.Ordinal);
        Assert.DoesNotContain("tsa-secret-456", first.TsaCredentials, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, kept.StatusCode);
        Assert.Equal("swisscom", current.GetProperty("provider").GetString());
        Assert.True(current.GetProperty("has_credentials").GetBoolean());
        Assert.True(current.GetProperty("has_tsa_credentials").GetBoolean());
        Assert.Equal(JsonValueKind.Null, current.GetProperty("preservation_officer_name").ValueKind);
        Assert.Equal(JsonValueKind.Null, current.GetProperty("tsa_url").ValueKind);
        Assert.Equal(first.Id, Assert.Single(afterSecond).Id);
        Assert.Equal(first.Credentials, afterSecond[0].Credentials);
        Assert.False(final.GetProperty("has_credentials").GetBoolean());
        Assert.False(final.GetProperty("has_tsa_credentials").GetBoolean());
        Assert.True(final.GetProperty("is_active").GetBoolean());
        Assert.Null(stored.Credentials);
        Assert.Equal("daily", stored.AutoSealFrequency);
    }

    /// <summary>Saving refuses invalid values, and everybody but the owners and administrators.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Save_RefusesWhatIsInvalid()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresConfigRefused");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var accountant = await factory.CreateBearerClientAsync(await factory.AddAccountantAsync(world.Tenant, "PresConfigRefused"));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var many = Enumerable.Range(0, 21).ToDictionary(i => string.Create(CultureInfo.InvariantCulture, $"key{i}"), _ => "value");
        var invalid = new (string Field, Action<IDictionary<string, object?>> Change)[]
        {
            ("jurisdiction", b => b["jurisdiction"] = "de"),
            ("provider", b => b["provider"] = "unknown"),
            ("auto_seal_frequency", b => b["auto_seal_frequency"] = "hourly"),
            ("default_retention_years", b => b["default_retention_years"] = 9),
            ("default_retention_years", b => b["default_retention_years"] = 51),
            ("is_active", b => _ = b.Remove("is_active")),
            ("tsa_url", b => b["tsa_url"] = "http://93.184.216.34/tsa"),
            ("tsa_url", b => b["tsa_url"] = "https://localhost/tsa"),
            ("tsa_url", b => b["tsa_url"] = "https://93.184.216.34/" + new string('a', 500)),
            ("preservation_officer_name", b => b["preservation_officer_name"] = new string('n', 201)),
            ("preservation_officer_tax_code", b => b["preservation_officer_tax_code"] = new string('t', 33)),
            ("credentials", b => b["credentials"] = many),
            ("tsa_credentials", b => b["tsa_credentials"] = new Dictionary<string, string> { [new string('k', 101)] = "value" }),
            ("credentials", b => b["credentials"] = new Dictionary<string, string> { ["key"] = new string('v', 1001) }),
        };

        foreach (var (field, change) in invalid)
        {
            var body = ConfigurationBody();
            change(body);
            using var response = await owner.PutAtAsync(Configuration, body);
            var keys = (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).ToList();
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.Contains(field, keys);
        }

        using var empty = await owner.PutAtAsync(Configuration, new { });
        using var typed = await owner.PutAtAsync(Configuration, new { jurisdiction = 5, provider = "local", auto_seal_frequency = "daily", default_retention_years = "x", is_active = true });
        using var readOnly = await reader.PutAtAsync(Configuration, ConfigurationBody());
        using var denied = await member.PutAtAsync(Configuration, ConfigurationBody());
        using var byAccountant = await accountant.PutAtAsync(Configuration, ConfigurationBody());
        using var unauthorized = await anonymous.PutAtAsync(Configuration, ConfigurationBody());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byAccountant.StatusCode);
        Assert.Equal("preservation_forbidden", (await byAccountant.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Empty(await factory.StoredConfigurationsAsync(world.Tenant));
    }

    /// <summary>The connection test answers ok for the local conservator and not ok for a provider that is not supported.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TestConnection_AnswersForTheConfiguredConservator()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresConfigTest");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var byDefault = await owner.PostAtAsync(Configuration + "/test-connection");
        using var saved = await owner.PutAtAsync(Configuration, ConfigurationBody("aruba"));
        using var unsupported = await owner.PostAtAsync(Configuration + "/test-connection");
        using var readOnly = await reader.PostAtAsync(Configuration + "/test-connection");
        using var denied = await member.PostAtAsync(Configuration + "/test-connection");
        using var unauthorized = await anonymous.PostAtAsync(Configuration + "/test-connection");
        var working = (await byDefault.ReadJsonAsync()).GetProperty("data");
        var failing = (await unsupported.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, byDefault.StatusCode);
        Assert.True(working.GetProperty("ok").GetBoolean());
        Assert.Equal("local", working.GetProperty("provider").GetString());
        Assert.False(string.IsNullOrWhiteSpace(working.GetProperty("message").GetString()));
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, unsupported.StatusCode);
        Assert.False(failing.GetProperty("ok").GetBoolean());
        Assert.Equal("aruba", failing.GetProperty("provider").GetString());
        Assert.NotEqual(working.GetProperty("message").GetString(), failing.GetProperty("message").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>A conservator that fails with an error is a connection that is not ok, not a server error.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TestConnection_ReportsAConservatorThatFails()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresConfigTestFails");
        await using var host = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddScoped<IPreservationConservator>(_ => new FailingConservator())));
        using var owner = await host.CreateClientAsync(world.OwnerEmail);

        using var response = await owner.PostAtAsync(Configuration + "/test-connection");
        var body = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(body.GetProperty("ok").GetBoolean());
    }

    /// <summary>The dashboard counts the batches by state, the documents, the checks and the dossiers.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dashboard_CountsTheArchive()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresDashboard");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var emptyDashboard = await reader.GetAtAsync(Root + "/dashboard");
        await UploadDocumentsAsync(owner, "pres-dashboard", 2);
        var sealedBatch = await OpenBatchAsync(owner);
        var dispatched = await OpenBatchAsync(owner);
        var draft = await OpenBatchAsync(owner);
        using var sealedResponse = await owner.PostAtAsync($"{Batches}/{sealedBatch}/seal");
        using var dispatchedSeal = await owner.PostAtAsync($"{Batches}/{dispatched}/seal");
        using var dispatchResponse = await owner.PostAtAsync($"{Batches}/{dispatched}/dispatch");
        using var passedCheck = await owner.PostAtAsync($"{Batches}/{sealedBatch}/periodic-checks");
        var stored = await factory.StoredBatchAsync(sealedBatch);
        var items = await factory.StoredItemsAsync(stored.PackageId);
        await factory.ChangeItemAsync(items[0].Id, i => i.Sha256 = new string('0', 64));
        using var failedCheck = await owner.PostAtAsync($"{Batches}/{sealedBatch}/periodic-checks");
        using var saved = await owner.PutAtAsync(Configuration, ConfigurationBody());
        var approvedId = await factory.SeedDossierAsync(world.Tenant, 1, PreservationDossierStatuses.Approved);
        _ = await factory.SeedDossierAsync(world.Tenant, 2);

        using var response = await reader.GetAtAsync(Root + "/dashboard");
        using var denied = await member.GetAtAsync(Root + "/dashboard");
        using var unauthorized = await anonymous.GetAtAsync(Root + "/dashboard");
        var empty = (await emptyDashboard.ReadJsonAsync()).GetProperty("data");
        var body = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, emptyDashboard.StatusCode);
        Assert.Equal(0, empty.GetProperty("batches_total").GetInt32());
        Assert.Equal(JsonValueKind.Null, empty.GetProperty("last_sealed_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, empty.GetProperty("last_dispatched_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, empty.GetProperty("last_check_passed").ValueKind);
        Assert.Equal(JsonValueKind.Null, empty.GetProperty("active_dossier_version").ValueKind);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, body.GetProperty("batches_total").GetInt32());
        Assert.Equal(1, body.GetProperty("draft_batches").GetInt32());
        Assert.Equal(1, body.GetProperty("sealed_batches").GetInt32());
        Assert.Equal(1, body.GetProperty("dispatched_batches").GetInt32());
        Assert.Equal(6, body.GetProperty("items_total").GetInt32());
        Assert.True(body.GetProperty("total_bytes").GetInt64() > 0);
        Assert.Equal(JsonValueKind.String, body.GetProperty("last_sealed_at").ValueKind);
        Assert.Equal(JsonValueKind.String, body.GetProperty("last_batch_number").ValueKind);
        Assert.Equal(JsonValueKind.String, body.GetProperty("last_dispatched_at").ValueKind);
        Assert.Equal(2, body.GetProperty("checks_total").GetInt32());
        Assert.Equal(1, body.GetProperty("checks_failed").GetInt32());
        Assert.False(body.GetProperty("last_check_passed").GetBoolean());
        Assert.Equal("both", body.GetProperty("jurisdiction").GetString());
        Assert.Equal("local", body.GetProperty("provider").GetString());
        Assert.True(body.GetProperty("is_active").GetBoolean());
        Assert.Equal(1, body.GetProperty("active_dossier_version").GetInt32());
        Assert.Equal(1, body.GetProperty("draft_dossiers").GetInt32());
        Assert.NotEqual(Guid.Empty, approvedId);
        Assert.NotEqual(Guid.Empty, draft);
        Assert.Equal(HttpStatusCode.OK, sealedResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, dispatchedSeal.StatusCode);
        Assert.Equal(HttpStatusCode.OK, dispatchResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, passedCheck.StatusCode);
        Assert.Equal(HttpStatusCode.Created, failedCheck.StatusCode);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    private sealed class FailingConservator : IPreservationConservator
    {
        public Task<ConservatorReceipt> DeliverAsync(ConservatorSubmission submission, CancellationToken cancellationToken) =>
            throw new PreservationConservatorException("The conservator is down.");

        public Task<bool> TestConnectionAsync(string provider, CancellationToken cancellationToken) =>
            throw new PreservationConservatorException("The conservator is down.");
    }
}
