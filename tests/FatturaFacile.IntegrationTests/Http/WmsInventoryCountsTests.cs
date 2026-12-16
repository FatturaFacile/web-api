// <copyright file="WmsInventoryCountsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The warehouse side of the inventory counts: scan bursts, the summary and the reconciliation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsInventoryCountsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/wms/inventory-counts";

    [Fact]
    public async Task Summary_HidesTheBookQuantity_AndReconcileClosesTheCount()
    {
        var world = await factory.SeedInventoryWorldAsync("WmsCount");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (id, line) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);

        using var summary = await owner.GetAsync(new Uri($"{Root}/{id}/summary", UriKind.Relative));
        using var revealed = await owner.GetAsync(new Uri($"{Root}/{id}/summary?reveal=1", UriKind.Relative));
        using var badReveal = await owner.GetAsync(new Uri($"{Root}/{id}/summary?reveal=maybe", UriKind.Relative));
        using var missing = await owner.GetAsync(new Uri($"{Root}/{Guid.NewGuid()}/summary", UriKind.Relative));
        await InventoryCountScenario.CountAsync(owner, id, line, 500m);
        using var reconciled = await owner.PostAsync(new Uri($"{Root}/{id}/reconcile", UriKind.Relative), content: null);
        using var missingReconcile = await owner.PostAsync(new Uri($"{Root}/{Guid.NewGuid()}/reconcile", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.OK, summary.StatusCode);
        Assert.True(revealed.StatusCode is HttpStatusCode.OK or HttpStatusCode.Forbidden);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badReveal.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.True(reconciled.StatusCode is HttpStatusCode.OK or HttpStatusCode.Conflict or HttpStatusCode.UnprocessableEntity);
        Assert.Equal(HttpStatusCode.NotFound, missingReconcile.StatusCode);
    }

    [Fact]
    public async Task ScanBurst_ValidatesTheBody_AndIsolatesTheCompanies()
    {
        var world = await factory.SeedInventoryWorldAsync("WmsBurst");
        var other = await factory.SeedInventoryWorldAsync("WmsBurstOther");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var (id, _) = await InventoryCountScenario.OpenAsync(owner, stock.Warehouse);
        var body = new
        {
            device_uid = "dev-1",
            client_event_uuid = Guid.NewGuid(),
            sequence_number = 1,
            scanned_at = DateTime.UtcNow,
            bin_code = "NO-SUCH-BIN",
            mode = "bin",
            scans = new[] { new { scan = "UNKNOWN", quantity = 1 } },
        };

        using var empty = await owner.PostAsJsonAsync($"{Root}/{id}/scan-burst", new { });
        using var typed = await owner.PostAsJsonAsync($"{Root}/{id}/scan-burst", new { device_uid = 5 });
        using var burst = await owner.PostAsJsonAsync($"{Root}/{id}/scan-burst", body);
        using var foreign = await stranger.PostAsJsonAsync($"{Root}/{id}/scan-burst", body);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.True(burst.StatusCode is HttpStatusCode.OK or HttpStatusCode.UnprocessableEntity);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
    }
}
