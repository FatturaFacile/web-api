// <copyright file="TransferPricingApiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Agreements, benchmark studies and lookups of the transfer pricing module, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class TransferPricingApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/transfer-pricing";
    private const string Agreements = Root + "/agreements";
    private const string Benchmarks = Root + "/benchmarks";

    /// <summary>An agreement is registered, changed, tested, activated, suspended and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Agreements_AreManaged()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("TpCrud");
        using var http = client;
        var center = await CostCenterAsync(world.Parent);

        var created = await DataAsync(await client.PostJsonAsync(Agreements, Agreement(world.Member, "MF-1")), HttpStatusCode.Created);
        var id = created.GetProperty("id").GetString();
        using var duplicate = await client.PostJsonAsync(Agreements, Agreement(world.Member, "MF-1"));
        using var empty = await client.PostJsonAsync(Agreements, new { });
        using var self = await client.PostJsonAsync(Agreements, Agreement(world.Parent, "MF-2"));
        using var stranger = await client.PostJsonAsync(Agreements, Agreement(Guid.NewGuid(), "MF-3"));
        using var window = await client.PutJsonAsync($"{Agreements}/{id}", new { effective_to = "2025-01-01" });
        using var unshared = await client.PostJsonAsync($"{Agreements}/{id}/activate", new { });
        var changed = await DataAsync(await client.PutJsonAsync(
            $"{Agreements}/{id}",
            new
            {
                title = "Management services",
                shared_cost_center_ids = new[] { center },
                driver_certified_values = new { value = 12.5, certified_by = "CFO", certified_at = "2026-01-31" },
                classification_rules = new[] { new { match = new { keyword = "board" }, classification = "SHAREHOLDER_COST_EXCLUDED" } },
            }));
        var active = await DataAsync(await client.PostJsonAsync($"{Agreements}/{id}/activate", new { }));
        var suspended = await DataAsync(await client.PostJsonAsync($"{Agreements}/{id}/suspend", new { }));
        var partly = await DataAsync(await client.PostJsonAsync(
            $"{Agreements}/{id}/benefit-test",
            new { verified = true, checklist = new[] { new { key = "driver_certified", @checked = true, evidence_note = "signed" } } }));
        var all = new[]
        {
            "service_actually_rendered", "commercial_benefit_demonstrated", "no_duplicate_service", "no_shareholder_activity",
            "cost_base_documented", "driver_certified", "arm_length_markup_documented",
        };
        var verified = await DataAsync(await client.PostJsonAsync(
            $"{Agreements}/{id}/benefit-test",
            new { verified = true, description = "Benefit shown", checklist = all.Select(key => new { key, @checked = true }) }));
        using var noVerdict = await client.PostJsonAsync($"{Agreements}/{id}/benefit-test", new { });
        var listed = await DataAsync(await client.GetAtAsync($"{Agreements}?q=mf-&status=SUSPENDED&service_category=MANAGEMENT_FEES&recipient_tenant_id={world.Member}"));
        var none = await DataAsync(await client.GetAtAsync($"{Agreements}?status=ACTIVE"));
        var shown = await DataAsync(await client.GetAtAsync($"{Agreements}/{id}"));
        using var deleted = await client.DeleteAtAsync($"{Agreements}/{id}");
        using var gone = await client.GetAtAsync($"{Agreements}/{id}");

        Assert.Equal("DRAFT", created.GetProperty("status").GetString());
        Assert.Equal("5.0000", created.GetProperty("markup_percentage").GetString());
        Assert.Equal("Member TpCrud", created.GetProperty("recipient_name").GetString());
        Assert.Equal(7, created.GetProperty("benefit_test_checklist").GetArrayLength());
        Assert.True((await duplicate.ReadJsonAsync()).HasError("contract_code"));
        Assert.True((await empty.ReadJsonAsync()).HasError("recipient_tenant_id"));
        Assert.True((await self.ReadJsonAsync()).HasError("recipient_tenant_id"));
        Assert.True((await stranger.ReadJsonAsync()).HasError("recipient_tenant_id"));
        Assert.True((await window.ReadJsonAsync()).HasError("effective_to"));
        Assert.Equal("shared_centers_required", await CodeAsync(unshared, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("12.5", changed.GetProperty("driver_certified_values").GetProperty("value").GetRawText());
        Assert.Equal("board", changed.GetProperty("classification_rules")[0].GetProperty("match").GetProperty("keyword").GetString());
        Assert.False(changed.GetProperty("classification_rules")[0].GetProperty("match").TryGetProperty("cost_center_id", out _));
        Assert.Equal("ACTIVE", active.GetProperty("status").GetString());
        Assert.Equal("SUSPENDED", suspended.GetProperty("status").GetString());
        Assert.False(partly.GetProperty("benefit_test_verified").GetBoolean());
        Assert.True(verified.GetProperty("benefit_test_verified").GetBoolean());
        Assert.True((await noVerdict.ReadJsonAsync()).HasError("verified"));
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(0, none.GetArrayLength());
        Assert.Equal("Management services", shown.GetProperty("title").GetString());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("agreement_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
    }

    /// <summary>The signed contract is uploaded and downloaded.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Contract_IsAttached()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("TpFile");
        using var http = client;
        var created = await DataAsync(await client.PostJsonAsync(Agreements, Agreement(world.Member, "IT-1")), HttpStatusCode.Created);
        var route = $"{Agreements}/{created.GetProperty("id").GetString()}/attachment";

        using var none = await client.GetAtAsync(route);
        using var wrong = await client.PostAsync(route, File("contract.exe", [1, 2]));
        using var absent = await client.PostAsync(route, new MultipartFormDataContent { { new StringContent("1"), "other" } });
        var attached = await DataAsync(await client.PostAsync(route, File("contract.pdf", [37, 80, 68, 70])));
        using var download = await client.GetAtAsync(route);

        Assert.Equal("agreement_not_found", await CodeAsync(none, HttpStatusCode.NotFound));
        Assert.True((await wrong.ReadJsonAsync()).HasError("file"));
        Assert.True((await absent.ReadJsonAsync()).HasError("file"));
        Assert.EndsWith(".pdf", attached.GetProperty("contract_attachment_path").GetString(), StringComparison.Ordinal);
        Assert.Equal("application/pdf", download.Content.Headers.ContentType?.MediaType);
        Assert.Equal([37, 80, 68, 70], await download.Content.ReadAsByteArrayAsync());
    }

    /// <summary>Shared studies are read-only; own studies are managed with ordered quartiles.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Benchmarks_AreManaged()
    {
        var (_, client) = await factory.SeedIntercompanyWorldAsync("TpBench");
        using var http = client;
        var study = new
        {
            service_category = "IT",
            tp_method = "TNMM",
            profit_level_indicator = "ROS",
            fiscal_year = 2030,
            jurisdiction_axis = "DOMESTIC",
            study_reference = "Own study",
            min_value = 1,
            q1_value = 2,
            median_value = 3,
            q3_value = 4,
            max_value = 5,
        };

        var seeded = await DataAsync(await client.GetAtAsync($"{Benchmarks}?fiscal_year=2026&service_category=IT&profit_level_indicator=ROS&jurisdiction_axis=CH_IT"));
        var shared = seeded[0].GetProperty("id").GetString();
        using var changeShared = await client.PutJsonAsync($"{Benchmarks}/{shared}", new { notes = "x" });
        using var deleteShared = await client.DeleteAtAsync($"{Benchmarks}/{shared}");
        var created = await DataAsync(await client.PostJsonAsync(Benchmarks, study), HttpStatusCode.Created);
        var id = created.GetProperty("id").GetString();
        using var empty = await client.PostJsonAsync(Benchmarks, new { });
        using var unordered = await client.PutJsonAsync($"{Benchmarks}/{id}", new { median_value = 1.5 });
        var changed = await DataAsync(await client.PutJsonAsync($"{Benchmarks}/{id}", new { median_value = 3.5, is_active = false }));
        using var deleted = await client.DeleteAtAsync($"{Benchmarks}/{id}");
        using var gone = await client.DeleteAtAsync($"{Benchmarks}/{id}");

        Assert.True(seeded[0].GetProperty("is_global").GetBoolean());
        Assert.Equal("global_read_only", await CodeAsync(changeShared, HttpStatusCode.Forbidden));
        Assert.Equal("global_read_only", await CodeAsync(deleteShared, HttpStatusCode.Forbidden));
        Assert.False(created.GetProperty("is_global").GetBoolean());
        Assert.True((await empty.ReadJsonAsync()).HasError("min_value"));
        Assert.True((await unordered.ReadJsonAsync()).HasError("median_value"));
        Assert.Equal(3.5m, changed.GetProperty("median_value").GetDecimal());
        Assert.False(changed.GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("no_corridor", await CodeAsync(gone, HttpStatusCode.NotFound));
    }

    /// <summary>The lookups list the group entities and cost centers; a reader cannot write.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lookups_AndPermissions()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("TpDict");
        using var http = client;
        _ = await CostCenterAsync(world.Parent);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var lookups = await DataAsync(await client.GetAtAsync(Root + "/dictionary"));
        using var read = await reader.GetAtAsync(Agreements);
        using var write = await reader.PostJsonAsync(Agreements, Agreement(world.Member, "RO-1"));

        Assert.Equal(2, lookups.GetProperty("entities").GetArrayLength());
        Assert.Equal(1, lookups.GetProperty("cost_centers").GetArrayLength());
        Assert.Contains(lookups.GetProperty("contacts").EnumerateArray(), c => string.Equals(c.GetProperty("name").GetString(), "Member entity", StringComparison.Ordinal));
        Assert.Equal("ROS", lookups.GetProperty("pli_by_method").GetProperty("TNMM").GetString());
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }

    private static object Agreement(Guid recipient, string code) => new
    {
        recipient_tenant_id = recipient,
        contract_code = code,
        title = "Services",
        service_category = "MANAGEMENT_FEES",
        tp_method = "COST_PLUS",
        markup_percentage = 5,
        allocation_driver = "HEADCOUNT",
        effective_from = "2026-01-01",
    };

    private static MultipartFormDataContent File(string name, byte[] content)
    {
        var part = new ByteArrayContent(content);
        part.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        return new MultipartFormDataContent { { part, "file", name } };
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }

    private Task<Guid> CostCenterAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var center = new ControllingCostCenter { Code = "CC-" + Guid.NewGuid().ToString("N")[..6], Name = "Shared services" };
            center.AssignTenant(tenant);
            _ = context.Set<ControllingCostCenter>().Add(center);
            _ = await context.SaveChangesAsync();
            return center.Id;
        });
}
