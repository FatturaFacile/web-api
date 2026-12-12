// <copyright file="WmsLoadUnitDetailsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP tests of the tree, label and putaway suggestions of load units.
/// </summary>
/// <param name="factory">The application.</param>
public sealed class WmsLoadUnitDetailsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Units = "/api/v1/wms/load-units";

    [Fact]
    public async Task TreeAndLabel_ShowTheNestedContent()
    {
        var world = await factory.SeedInvoicingWorldAsync("LuTree");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var pallet = await CreateAsync(client, floor, "PAL-1");
        var carton = await CreateAsync(client, floor, "CTN-1");
        await factory.PackAsync(world.Tenant, carton, floor.Fast, 3m);
        await factory.NestAsync(carton, pallet);

        using var tree = await client.GetAtAsync($"{Units}/{pallet}/tree");
        using var zpl = await client.GetAtAsync($"{Units}/{carton}/label");
        using var html = await client.GetAtAsync($"{Units}/{carton}/label?format=HTML");
        using var pdf = await client.GetAtAsync($"{Units}/{carton}/label?format=pdf");
        using var wrong = await client.GetAtAsync($"{Units}/{carton}/label?format=doc");
        using var unknown = await client.GetAtAsync($"{Units}/{Guid.NewGuid()}/tree");

        var data = await tree.ReportDataAsync();
        var child = data.GetProperty("children")[0];
        Assert.Equal(("PAL-1", 0), (data.GetProperty("lpn").GetString(), data.GetProperty("items").GetArrayLength()));
        Assert.Equal(("CTN-1", 1), (child.GetProperty("lpn").GetString(), child.GetProperty("items").GetArrayLength()));
        Assert.Contains("CTN-1", await zpl.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Contains("data:image/svg+xml", (await html.ReportDataAsync()).GetProperty("html").GetString(), StringComparison.Ordinal);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task PutawaySuggestions_RankTheBinsThatCanTakeTheUnit()
    {
        var world = await factory.SeedInvoicingWorldAsync("LuPutaway");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var unit = await CreateAsync(client, floor, "PAL-2");
        var empty = await CreateAsync(client, floor, "PAL-3");
        await factory.PackAsync(world.Tenant, unit, floor.Fast, 2m);

        using var response = await client.GetAtAsync($"{Units}/{unit}/putaway-suggestions?limit=3");
        using var nothing = await client.GetAtAsync($"{Units}/{empty}/putaway-suggestions");
        using var badLimit = await client.GetAtAsync($"{Units}/{unit}/putaway-suggestions?limit=99");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var rows = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.InRange(rows.Count, 1, 3);
        var scores = rows.ConvertAll(r => r.GetProperty("score").GetDouble());
        Assert.Equal(scores.OrderDescending(), scores);
        Assert.DoesNotContain(rows, r => string.Equals(r.GetProperty("code").GetString(), "P0", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLimit.StatusCode);
    }

    private static async Task<Guid> CreateAsync(HttpClient client, WmsFloorWorld floor, string lpn)
    {
        using var response = await client.PostAsJsonAsync(Units, new { warehouse_id = floor.Warehouse, container_type = "euro_pallet", lpn });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }
}
