// <copyright file="BondedWarehouseLotTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.BondedWarehousesTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of the bonded MRN lots and their discharges.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class BondedWarehouseLotTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Lots = Root + "/mrn-lots";

    private const string FirstMrn = "30IT00000000000001";

    private const string SecondMrn = "30IT00000000000002";

    private const string ExportMrn = "30IT00000000000009";

    /// <summary>Entries engage the guarantee; discharges release it, FIFO and by MRN.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lots_EntryAndDischargeKeepTheGuaranteeBalance()
    {
        var world = await factory.SeedInvoicingWorldAsync("BondLotA");
        var other = await factory.SeedInvoicingWorldAsync("BondLotB");
        var (warehouse, product) = await factory.SeedBondedMasterDataAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var authorization = (await CreatedAsync(client, $"{Root}/authorizations", AuthorizationBody(warehouse, "IT-LOT-1", ceiling: 800m))).Id();

        var lot = await CreatedAsync(client, Lots, LotBody(Guid.Parse(authorization), product, FirstMrn));
        var lotId = lot.Id();
        Assert.Equal("342.00", lot.GetProperty("cgu_engaged_amount").GetString());
        Assert.Equal("IT-LOT-1", lot.GetProperty("authorization_code").GetString());
        var second = (await CreatedAsync(client, Lots, LotBody(Guid.Parse(authorization), product, SecondMrn, entry: "2030-02-10"))).Id();

        using var duplicate = await client.PostJsonAsync(Lots, LotBody(Guid.Parse(authorization), product, FirstMrn));
        using var overCeiling = await client.PostJsonAsync(Lots, LotBody(Guid.Parse(authorization), product, "30IT00000000000003"));
        using var wrongDeclaration = await client.PostJsonAsync(Lots, LotBody(Guid.Parse(authorization), product, "30IT00000000000004", "Passar_Import"));
        using var badMrn = await client.PostJsonAsync(Lots, LotBody(Guid.Parse(authorization), product, "BAD"));
        using var foreignAuthorization = await otherClient.PostJsonAsync(Lots, LotBody(Guid.Parse(authorization), product, FirstMrn));
        using var inUse = await client.DeleteAsync(new Uri($"{Root}/authorizations/{authorization}", UriKind.Relative));
        using var lowCeiling = await client.PutJsonAsync($"{Root}/authorizations/{authorization}", AuthorizationBody(warehouse, "IT-LOT-1", ceiling: 100m));
        using var foreignShow = await otherClient.GetAtAsync($"{Lots}/{lotId}");

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overCeiling.StatusCode);
        Assert.Contains("cgu_ceiling_exceeded", await overCeiling.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongDeclaration.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMrn.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignAuthorization.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, inUse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lowCeiling.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);

        var fifo = new
        {
            authorization_id = authorization,
            discharge_type = "IM4_FreeCirculation",
            allocation_method = "FIFO",
            discharge_date = "2030-03-01",
            product_id = product,
            quantity = 15,
            discharge_mrn_number = ExportMrn,
        };
        using var simulated = await client.PostJsonAsync($"{Lots}/discharge/simulate", fifo);
        var plan = (await simulated.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.True(plan.GetProperty("simulated").GetBoolean());
        Assert.Equal(2, plan.GetProperty("lines").GetArrayLength());
        Assert.Equal(513m, plan.GetProperty("summary").GetProperty("total_cgu_released").GetDecimal());
        Assert.Equal("10.0000", (await ReadDataAsync(client, $"{Lots}/{lotId}")).GetProperty("remaining_quantity").GetString());

        var executed = await CreatedAsync(client, $"{Lots}/discharge", fifo);
        Assert.Equal(2, executed.GetProperty("movement_ids").GetArrayLength());
        var first = await ReadDataAsync(client, $"{Lots}/{lotId}");
        Assert.Equal("FullyDischarged", first.GetProperty("customs_status").GetString());
        Assert.Equal(1, first.GetProperty("discharges").GetArrayLength());

        var handling = await CreatedAsync(client, $"{Lots}/discharge", new
        {
            authorization_id = authorization,
            discharge_type = "UsualHandling_Annex71_03",
            allocation_method = "Specific_MRN",
            discharge_date = "2030-03-02",
            allocations = new[] { new { mrn_lot_id = second, quantity = 1 } },
            usual_handling_code = "Labeling",
        });
        Assert.False(handling.GetProperty("summary").GetProperty("customs_debt_arises").GetBoolean());

        using var tooMuch = await client.PostJsonAsync($"{Lots}/discharge", new
        {
            authorization_id = authorization,
            discharge_type = "EX3_ReExport",
            allocation_method = "Specific_MRN",
            discharge_date = "2030-03-02",
            allocations = new[] { new { mrn_lot_id = second, quantity = 6 } },
            discharge_mrn_number = ExportMrn,
        });
        using var beforeEntry = await client.PostJsonAsync($"{Lots}/discharge", new
        {
            authorization_id = authorization,
            discharge_type = "EX3_ReExport",
            allocation_method = "Specific_MRN",
            discharge_date = "2030-01-01",
            allocations = new[] { new { mrn_lot_id = second, quantity = 1 } },
            discharge_mrn_number = ExportMrn,
        });
        using var invalid = await client.PostJsonAsync($"{Lots}/discharge", new { allocation_method = "FIFO" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, beforeEntry.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);

        var open = await ReadDataAsync(client, $"{Lots}?has_balance=1&mrn=0002&taric=7318&origin=cn&authorization_id={authorization}&product_id={product}&declaration_type=IM7&regime_type=CDU_Private_7100&status=UsualHandling_InProgress");
        Assert.Equal(JsonValueKind.Array, open.ValueKind);
        Assert.Equal(1, open.GetArrayLength());
        Assert.Equal(0, (await ReadDataAsync(otherClient, Lots)).GetArrayLength());
        var dashboard = await ReadDataAsync(client, $"{Root}/dashboard");
        Assert.Equal(1, dashboard.GetProperty("open_lots").GetInt32());
        Assert.Equal(1, dashboard.GetProperty("usual_handling_in_progress").GetInt32());
        Assert.Equal("171.00", dashboard.GetProperty("cgu")[0].GetProperty("utilized").GetString());
    }
}
