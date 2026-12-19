// <copyright file="DmsAiSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The AI settings of the document manager over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsAiSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsTestSupport.Root + "/ai-settings";

    /// <summary>Owners read and change the setting; the first change creates the row and later ones reuse it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_AreReadAndChanged_ByManagers()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsAiSettings");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var initial = await (await owner.GetAsync(Route)).ReadJsonAsync();
        using var enable = await owner.PutAsJsonAsync(Route, new { external_providers_enabled = true });
        var enabled = await enable.ReadJsonAsync();
        var afterEnable = await (await owner.GetAsync(Route)).ReadJsonAsync();
        using var disable = await owner.PutAsJsonAsync(Route, new { external_providers_enabled = false });
        var afterDisable = await (await owner.GetAsync(Route)).ReadJsonAsync();
        var rows = await factory.AiSettingsAsync(world.Tenant);

        Assert.False(initial.GetProperty("data").GetProperty("external_providers_enabled").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, enable.StatusCode);
        Assert.True(enabled.GetProperty("data").GetProperty("external_providers_enabled").GetBoolean());
        Assert.True(afterEnable.GetProperty("data").GetProperty("external_providers_enabled").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, disable.StatusCode);
        Assert.False(afterDisable.GetProperty("data").GetProperty("external_providers_enabled").GetBoolean());
        var row = Assert.Single(rows);
        Assert.False(row.ExternalProvidersEnabled);
        Assert.Equal(world.Owner, row.ChangedBy);
        Assert.NotNull(row.ChangedAt);
    }

    /// <summary>Only owners and administrators use the setting, and the body must carry a boolean.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_AreRefused_ToOthersAndInvalidBodies()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsAiSettingsDenied");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var memberRead = await member.GetAsync(Route);
        using var memberWrite = await member.PutAsJsonAsync(Route, new { external_providers_enabled = true });
        using var readerRead = await reader.GetAsync(Route);
        using var readerWrite = await reader.PutAsJsonAsync(Route, new { external_providers_enabled = true });
        using var unauthorized = await anonymous.GetAsync(Route);
        using var missing = await owner.PutAsJsonAsync(Route, new { });
        using var wrongType = await owner.PutAsJsonAsync(Route, new { external_providers_enabled = "maybe" });

        Assert.Equal(HttpStatusCode.Forbidden, memberRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("external_providers_enabled"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.True((await wrongType.ReadJsonAsync()).HasError("external_providers_enabled"));
        Assert.Empty(await factory.AiSettingsAsync(world.Tenant));
    }
}
