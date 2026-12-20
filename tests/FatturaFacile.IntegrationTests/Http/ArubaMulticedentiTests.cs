// <copyright file="ArubaMulticedentiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The companies managed through the Aruba account, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ArubaMulticedentiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Settings = "/api/v1/settings/aruba";
    private const string Multicedenti = Settings + "/multicedenti";

    /// <summary>The synchronisation reads the companies of the account, once each, and the list and the detail show them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sync_ReadsTheCompaniesOfTheAccountOnce()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaMcSync");
        var user = $"user-{world.Tenant:N}";
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var saved = await client.PutAsJsonAsync(Settings, new { environment = "demo", username = user, password = "pw", sender_vat_code = "01234567890" });
        factory.Gateway().PublishMulticedente(user, new ArubaRemoteMulticedente("MC-BETA", "IT", "99999999999", "Beta srl", "active", 10, new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc)));

        using var first = await client.PostJsonAsync(Multicedenti + "/sync", new { });
        using var second = await client.PostJsonAsync(Multicedenti + "/sync", new { });
        using var list = await client.GetAtAsync(Multicedenti);
        var rows = await list.DataAsync();
        var beta = rows.EnumerateArray().Single(row => string.Equals(row.GetProperty("aruba_id").GetString(), "MC-BETA", StringComparison.Ordinal));
        using var detail = await client.GetAtAsync($"{Multicedenti}/{beta.GetProperty("id").GetGuid()}");
        using var configuration = await client.GetAtAsync(Settings);

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(2, (await first.DataAsync()).GetProperty("synced").GetInt32());
        Assert.Equal(2, (await second.DataAsync()).GetProperty("synced").GetInt32());
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal("Beta srl", beta.GetProperty("description").GetString());
        Assert.Equal("99999999999", beta.GetProperty("vat_code").GetString());
        var shown = await detail.DataAsync();
        Assert.Equal("MC-BETA", shown.GetProperty("aruba_id").GetString());
        Assert.Equal(10, shown.GetProperty("used_space_kb").GetInt32());
        Assert.NotEqual(JsonValueKind.Null, shown.GetProperty("synced_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, (await configuration.DataAsync()).GetProperty("last_multicedenti_sync_at").ValueKind);
    }

    /// <summary>The usage report is kept on the companies when it is ready, and nothing is stored while it is not.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Report_IsKeptWhenReadyAndAnsweredWith202WhenPending()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaMcReport");
        var user = $"user-{world.Tenant:N}";
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var without = await client.PostJsonAsync(Multicedenti + "/report", new { });
        using var saved = await client.PutAsJsonAsync(Settings, new { environment = "demo", username = user, password = "pw", sender_vat_code = "01234567890" });
        using var synced = await client.PostJsonAsync(Multicedenti + "/sync", new { });
        factory.Gateway().ReportPending = true;
        try
        {
            using var pending = await client.PostJsonAsync(Multicedenti + "/report", new { });
            var waiting = await pending.DataAsync(HttpStatusCode.Accepted);
            Assert.False(waiting.GetProperty("ready").GetBoolean());
            Assert.Equal(0, waiting.GetProperty("reported").GetInt32());
        }
        finally
        {
            factory.Gateway().ReportPending = false;
        }

        using var ready = await client.PostJsonAsync(Multicedenti + "/report", new { });
        using var list = await client.GetAtAsync(Multicedenti);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, without.StatusCode);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, synced.StatusCode);
        var done = await ready.DataAsync();
        Assert.True(done.GetProperty("ready").GetBoolean());
        Assert.Equal(1, done.GetProperty("reported").GetInt32());
        var row = Assert.Single((await list.DataAsync()).EnumerateArray());
        Assert.Equal("0", row.GetProperty("report").GetProperty("invoice_count").GetString());
        Assert.Equal("2048", row.GetProperty("report").GetProperty("used_space_kb").GetString());
        Assert.True(row.GetProperty("report").TryGetProperty("generated_at", out _));
    }

    /// <summary>The company is aligned with Aruba on show; without a configuration it is shown as it is, and another company's row is not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Show_AlignsTheCompanyWhenThereIsAConfiguration()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaMcShow");
        var own = await AddRowAsync(world.Tenant, "MC-LOCAL", "Local srl");
        var foreign = await AddRowAsync(world.Foreign, "MC-FOREIGN", "Foreign srl");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var plain = await client.GetAtAsync($"{Multicedenti}/{own}");
        using var other = await client.GetAtAsync($"{Multicedenti}/{foreign}");
        using var unknown = await client.GetAtAsync($"{Multicedenti}/{Guid.NewGuid()}");
        using var saved = await client.PutAsJsonAsync(Settings, new { environment = "demo", username = $"user-{world.Tenant:N}", password = "pw", sender_vat_code = "01234567890" });
        using var aligned = await client.GetAtAsync($"{Multicedenti}/{own}");

        Assert.Equal("Local srl", (await plain.DataAsync()).GetProperty("description").GetString());
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal("Local srl", (await aligned.DataAsync()).GetProperty("description").GetString());
    }

    /// <summary>Reading the companies needs a configuration and is for owners and administrators.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Multicedenti_NeedAConfigurationAndAManager()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaMcRoles");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var sync = await client.PostJsonAsync(Multicedenti + "/sync", new { });
        using var forbiddenSync = await reader.PostJsonAsync(Multicedenti + "/sync", new { });
        using var forbiddenReport = await reader.PostJsonAsync(Multicedenti + "/report", new { });
        using var empty = await client.GetAtAsync(Multicedenti);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, sync.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenSync.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenReport.StatusCode);
        Assert.Empty((await empty.DataAsync()).EnumerateArray());
    }

    private Task<Guid> AddRowAsync(Guid tenant, string arubaId, string description) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new ArubaMulticedente { ArubaId = arubaId, Description = description, VatCode = "11111111111" };
            row.AssignTenant(tenant);
            ctx.Set<ArubaMulticedente>().Add(row);
            _ = await ctx.SaveChangesAsync();
            return row.Id;
        });
}
