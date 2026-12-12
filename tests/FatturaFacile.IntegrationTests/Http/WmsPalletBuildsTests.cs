// <copyright file="WmsPalletBuildsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Wms;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Consolidation of closed parcels on pallets.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class WmsPalletBuildsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Builds = "/api/v1/wms/pallet-builds";

    [Fact]
    public async Task PlanBuildListAndDissolve_FollowTheClosedParcels()
    {
        var world = await factory.SeedInvoicingWorldAsync("WpFlow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        using var station = await client.PostAsJsonAsync("/api/v1/wms/packing/stations", new { warehouse_id = floor.Warehouse, code = "PK-1", name = "Bench" });
        var stationId = Guid.Parse((await station.ReportDataAsync()).GetProperty("id").GetString()!);
        using var nothing = await client.PostAsJsonAsync(Builds, new { warehouse_id = floor.Warehouse });
        _ = await factory.AddClosedParcelAsync(world.Tenant, stationId, "Via Roma 1, 20100 Milano IT", new ParcelMeasure(40m, 30m, 20m, 5m, null));
        _ = await factory.AddClosedParcelAsync(world.Tenant, stationId, "Via Roma 2, 20100 Milano IT", new ParcelMeasure(null, null, null, 1m, null));

        using var plan = await client.PostAsJsonAsync($"{Builds}/plan", new { warehouse_id = floor.Warehouse });
        using var built = await client.PostAsJsonAsync(Builds, new { warehouse_id = floor.Warehouse, bin_id = floor.Storage });
        using var again = await client.PostAsJsonAsync(Builds, new { warehouse_id = floor.Warehouse });
        var id = (await built.ReportDataAsync())[0].GetProperty("id").GetString();
        using var listed = await client.GetAsync(new Uri($"{Builds}?warehouse_id={floor.Warehouse}&status=built&search=it-", UriKind.Relative));
        using var shown = await client.GetAsync(new Uri($"{Builds}/{id}", UriKind.Relative));
        using var dissolved = await client.PostAsJsonAsync($"{Builds}/{id}/dissolve", new { });
        using var twice = await client.PostAsJsonAsync($"{Builds}/{id}/dissolve", new { });
        using var missing = await client.GetAsync(new Uri($"{Builds}/{Guid.NewGuid()}", UriKind.Relative));
        using var invalid = await client.PostAsJsonAsync($"{Builds}/plan", new { warehouse_id = Guid.NewGuid(), group_by = "city", container_type = "carton", max_weight_kg = 0 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        var summary = (await plan.ReportDataAsync()).GetProperty("summary");
        Assert.Equal((1, 1, 2, 1), (summary.GetProperty("groups").GetInt32(), summary.GetProperty("pallets").GetInt32(), summary.GetProperty("parcels").GetInt32(), summary.GetProperty("unplaced").GetInt32()));
        Assert.Equal(HttpStatusCode.Created, built.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(1, (await listed.ReportDataAsync()).GetArrayLength());
        Assert.Equal(("IT-20100", 1), ((await shown.ReportDataAsync()).GetProperty("destination_key").GetString(), (await shown.ReportDataAsync()).GetProperty("parcels").GetArrayLength()));
        Assert.Equal("dissolved", (await dissolved.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("warehouse_id", "group_by", "container_type", "max_weight_kg");
    }
}
