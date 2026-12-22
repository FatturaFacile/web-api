// <copyright file="PagoPaConfigsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The PagoPA configurations, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PagoPaConfigsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Configs = PagoPaTestSupport.Root + "/configs";

    /// <summary>A configuration is created, shown, changed, tested, listed and deleted; its secrets are never returned.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Config_IsCreatedChangedAndDeletedWithoutExposingSecrets()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaConfigCrud");
        var company = await factory.AddPagoPaCompanyAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostJsonAsync(Configs, new
        {
            company_id = company,
            creditor_fiscal_code = PagoPaTestSupport.Creditor,
            creditor_name = "Comune di Test",
            station_id = "STATION01",
            intermediary_id = "INTERM01",
            aux_digit = "3",
            segregation_code = "01",
            cbill_code = "ABC123",
            gpd_base_url = "https://gpd.example.test/api",
            aca_base_url = "https://aca.example.test/api",
            fdr_base_url = "https://fdr.example.test/api",
            api_key = "gpd-secret-key",
            mtls_certificate_pem = "certificate-material",
            mtls_private_key_pem = "key-material",
            app_io_service_id = "SERVICE01",
            app_io_api_key = "io-secret-key",
            default_iban = "IT60 X054 2811 1010 0000 0123 456",
            secondary_iban = PagoPaTestSupport.OtherIban,
            split_rules = new object[]
            {
                new { iban = PagoPaTestSupport.Iban, label = "Main", kind = "primary", percentage = 95 },
                new { iban = PagoPaTestSupport.OtherIban, kind = "tefa" },
            },
            webhook_secret = "0123456789abcdef-webhook",
        });
        var raw = await created.Content.ReadAsStringAsync();
        using var parsed = JsonDocument.Parse(raw);
        var config = parsed.RootElement.GetProperty("data");
        var id = config.Id();

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(company.ToString(), config.GetProperty("company_id").GetString());
        Assert.Equal("02", config.GetProperty("application_code").GetString());
        Assert.Equal("rest", config.GetProperty("transport").GetString());
        Assert.Equal("sandbox", config.GetProperty("provider").GetString());
        Assert.True(config.GetProperty("is_active").GetBoolean());
        Assert.True(config.GetProperty("has_credentials").GetBoolean());
        Assert.True(config.GetProperty("has_app_io_key").GetBoolean());
        Assert.Equal(2, config.GetProperty("split_rules").GetArrayLength());
        Assert.Equal(95m, config.GetProperty("split_rules")[0].GetProperty("percentage").GetDecimal());
        Assert.StartsWith("/api/v1/webhooks/pagopa/", config.GetProperty("webhook_path").GetString(), StringComparison.Ordinal);
        foreach (var secret in new[] { "gpd-secret-key", "io-secret-key", "certificate-material", "key-material", "0123456789abcdef-webhook" })
        {
            Assert.DoesNotContain(secret, raw, StringComparison.Ordinal);
        }

        var stored = (await factory.ReadConfigRowsAsync(world.Tenant)).Single();
        Assert.NotEqual("gpd-secret-key", stored.ApiKey);
        Assert.NotNull(stored.WebhookSecret);

        using var changed = await client.PutJsonAsync($"{Configs}/{id}", new { creditor_name = "Renamed", is_active = false, api_key = (string?)null, split_rules = (object?)null, company_id = (Guid?)null });
        using var shown = await client.GetAtAsync($"{Configs}/{id}");
        using var listed = await client.GetAtAsync(Configs);
        using var tested = await client.PostJsonAsync($"{Configs}/{id}/test-connection", new { });
        using var deleted = await client.DeleteAtAsync($"{Configs}/{id}");
        using var gone = await client.GetAtAsync($"{Configs}/{id}");
        using var deletedAgain = await client.DeleteAtAsync($"{Configs}/{id}");
        using var testedGone = await client.PostJsonAsync($"{Configs}/{id}/test-connection", new { });

        var updated = await changed.HubDataAsync();
        Assert.Equal("Renamed", updated.GetProperty("creditor_name").GetString());
        Assert.False(updated.GetProperty("is_active").GetBoolean());
        Assert.False(updated.GetProperty("has_credentials").GetBoolean());
        Assert.True(updated.GetProperty("has_app_io_key").GetBoolean());
        Assert.Equal(0, updated.GetProperty("split_rules").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, updated.GetProperty("company_id").ValueKind);
        Assert.Equal("STATION01", updated.GetProperty("station_id").GetString());
        Assert.Equal(id, (await shown.HubDataAsync()).Id());
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        var connection = await tested.HubDataAsync();
        Assert.True(connection.GetProperty("connected").GetBoolean());
        Assert.Equal("sandbox", connection.GetProperty("environment").GetString());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, testedGone.StatusCode);
        Assert.Equal("pagopa_config_not_found", (await gone.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.True((await factory.ReadConfigRowsAsync(world.Tenant)).Single().IsDeleted);
    }

    /// <summary>Services that are not configured report a connection that failed, and the answer is still 200.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Config_TestsAConnectionThatFails()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaConfigHttp");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateConfigAsync(body => body["provider"] = "http");

        using var tested = await client.PostJsonAsync($"{Configs}/{id}/test-connection", new { });

        var connection = await tested.HubDataAsync();
        Assert.False(connection.GetProperty("connected").GetBoolean());
        Assert.False(connection.GetProperty("reachable").GetBoolean());
        Assert.Contains("not configured", connection.GetProperty("message").GetString(), StringComparison.Ordinal);
    }

    /// <summary>The identity of the creditor is required to create a configuration, and the aux digit 3 needs a segregation code.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Config_ValidatesTheRequest()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaConfigInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostJsonAsync(Configs, new { });
        using var noSegregation = await client.PostJsonAsync(Configs, new { creditor_fiscal_code = PagoPaTestSupport.Creditor, creditor_name = "A", station_id = "S1", intermediary_id = "I1", aux_digit = "3" });
        using var typed = await client.PostJsonAsync(Configs, new { creditor_fiscal_code = 5, aux_digit = "0", is_active = "maybe", split_rules = "none" });
        using var splits = await client.PostJsonAsync(Configs, new
        {
            creditor_fiscal_code = PagoPaTestSupport.Creditor,
            creditor_name = "A",
            station_id = "S1",
            intermediary_id = "I1",
            aux_digit = "0",
            split_rules = new object[] { new { iban = "bad", kind = "other", percentage = 120 } },
        });
        var valid = await client.CreateConfigAsync(body => body["aux_digit"] = "0");
        using var toThree = await client.PutJsonAsync($"{Configs}/{valid}", new { aux_digit = "3", segregation_code = (string?)null });
        using var missing = await client.PutJsonAsync($"{Configs}/{Guid.NewGuid()}", new { creditor_name = "X" });

        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("creditor_fiscal_code") && emptyBody.HasError("creditor_name") && emptyBody.HasError("station_id"));
        Assert.True(emptyBody.HasError("intermediary_id") && emptyBody.HasError("aux_digit"));
        Assert.True((await noSegregation.ReadJsonAsync()).HasError("segregation_code"));
        var typedBody = await typed.ReadJsonAsync();
        Assert.True(typedBody.HasError("creditor_fiscal_code") && typedBody.HasError("is_active") && typedBody.HasError("split_rules"));
        var splitBody = await splits.ReadJsonAsync();
        Assert.True(splitBody.HasError("split_rules.0.iban") && splitBody.HasError("split_rules.0.kind") && splitBody.HasError("split_rules.0.percentage"));
        Assert.True((await toThree.ReadJsonAsync()).HasError("segregation_code"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>A station is used once by a creditor, a company has to exist in the tenant.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Config_RefusesADuplicateStationAndAForeignCompany()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaConfigUnique");
        var foreignCompany = await factory.AddCompanyRowAsync(world.Foreign, "Foreign AG");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await client.CreateConfigAsync();

        using var duplicate = await client.PostJsonAsync(Configs, new { creditor_fiscal_code = PagoPaTestSupport.Creditor, creditor_name = "B", station_id = "STATION01", intermediary_id = "I2", aux_digit = "0" });
        using var otherCreditor = await client.PostJsonAsync(Configs, new { creditor_fiscal_code = "98765432109", creditor_name = "B", station_id = "STATION01", intermediary_id = "I2", aux_digit = "0" });
        using var sameConfig = await client.PutJsonAsync($"{Configs}/{first}", new { station_id = "STATION01", creditor_name = "Same" });
        using var foreign = await client.PostJsonAsync(Configs, new { company_id = foreignCompany, creditor_fiscal_code = "11111111111", creditor_name = "B", station_id = "S9", intermediary_id = "I2", aux_digit = "0" });
        using var movedOnto = await client.PutJsonAsync($"{Configs}/{(await otherCreditor.HubDataAsync(HttpStatusCode.Created)).Id()}", new { creditor_fiscal_code = PagoPaTestSupport.Creditor });

        Assert.True((await duplicate.ReadJsonAsync()).HasError("station_id"));
        Assert.Equal(HttpStatusCode.OK, sameConfig.StatusCode);
        Assert.True((await foreign.ReadJsonAsync()).HasError("company_id"));
        Assert.True((await movedOnto.ReadJsonAsync()).HasError("station_id"));
    }

    /// <summary>The routes need a session and the module, the writes need write access, and another company's configurations are invisible.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Config_IsProtected()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaConfigAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await owner.CreateConfigAsync();
        var deniedEmail = await factory.AddPagoPaDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var other = await factory.SeedInvoicingWorldAsync("PagoPaConfigOther");
        using var outsider = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var unauthenticated = await anonymous.GetAtAsync(Configs);
        using var forbidden = await denied.GetAtAsync(Configs);
        using var forbiddenShow = await denied.GetAtAsync($"{Configs}/{id}");
        using var forbiddenStore = await denied.PostJsonAsync(Configs, new { });
        using var readOnlyStore = await reader.PostJsonAsync(Configs, new { });
        using var readOnlyUpdate = await reader.PutJsonAsync($"{Configs}/{id}", new { creditor_name = "X" });
        using var readOnlyDelete = await reader.DeleteAtAsync($"{Configs}/{id}");
        using var readOnlyTest = await reader.PostJsonAsync($"{Configs}/{id}/test-connection", new { });
        using var read = await reader.GetAtAsync(Configs);
        using var otherList = await outsider.GetAtAsync(Configs);
        using var otherShow = await outsider.GetAtAsync($"{Configs}/{id}");

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyTest.StatusCode);
        Assert.Equal(1, (await read.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(0, (await otherList.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, otherShow.StatusCode);
    }
}
