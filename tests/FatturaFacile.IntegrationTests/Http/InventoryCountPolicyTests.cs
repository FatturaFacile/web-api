// <copyright file="InventoryCountPolicyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryCountPolicyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = InventoryTestSupport.Root + "/count-policy";

    [Fact]
    public async Task Show_ReturnsTheDefaults_AndRequiresAuthentication()
    {
        var world = await factory.SeedInventoryWorldAsync("Pol");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var deniedClient = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var shown = await client.GetAtAsync(Path);
        using var none = await anonymous.GetAtAsync(Path);
        using var denied = await deniedClient.GetAtAsync(Path);

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        var data = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("1200", data.GetProperty("inventory_account_code").GetString());
        Assert.Equal(HttpStatusCode.Unauthorized, none.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Update_StoresTheCadenceAndApprovalSettings()
    {
        var world = await factory.SeedInventoryWorldAsync("Pol");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var saved = await client.PutAsJsonAsync(Path, new
        {
            interval_days_a = 7,
            blind_by_default = true,
            approval_mode = "multi_level",
            level1_threshold_percent = 2,
            max_recount_rounds = 3,
            loss_account_code = "5200",
        });
        using var shown = await client.GetAtAsync(Path);

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var data = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(7, data.GetProperty("interval_days_a").GetInt32());
        Assert.True(data.GetProperty("blind_by_default").GetBoolean());
        Assert.Equal("5200", data.GetProperty("loss_account_code").GetString());
    }

    [Fact]
    public async Task Update_RejectsInvalidValues_AndNonManagers()
    {
        var world = await factory.SeedInventoryWorldAsync("Pol");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var invalid = await owner.PutAsJsonAsync(Path, new { approval_mode = "bogus", interval_days_a = -1 });
        using var forbidden = await reader.PutAsJsonAsync(Path, new { interval_days_a = 5 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }
}
