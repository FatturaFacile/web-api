// <copyright file="QualityInspectionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Control plans and inspections over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class QualityInspectionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/quality";
    private const string Plans = $"{Root}/control-plans";
    private const string Inspections = $"{Root}/inspections";

    /// <summary>Plans are created, listed, changed, versioned and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ControlPlans_AreCreated_Changed_Versioned_AndDeleted()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("QiPlan");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var checkedPart = await factory.AddQualityProductAsync(world.Tenant);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var plan = await client.CreateAsync(Plans, Plan("P-1", checkedPart));
        var id = plan.Id();
        using var invalid = await client.PostAsJsonAsync(Plans, new { aql = 3, product_id = "x" });
        using var duplicate = await client.PostAsJsonAsync(Plans, Plan("P-1", checkedPart));
        using var unscoped = await client.PostAsJsonAsync(Plans, new { code = "P-2", name = "x", trigger_stage = "pre_shipment", sampling_method = "every_unit" });
        using var unknown = await client.PostAsJsonAsync(Plans, Plan("P-3", Guid.NewGuid()));
        using var denied = await reader.PostAsJsonAsync(Plans, Plan("P-4", checkedPart));
        using var inverted = await client.PutAsJsonAsync($"{Plans}/{id}", new { parameters = new[] { new { name = "d", check_type = "quantitative_measurement", lower_limit = 2, upper_limit = 1 } } });
        using var changed = await client.PutAsJsonAsync($"{Plans}/{id}", new { name = "Changed" });
        using var version = await client.PostAtAsync($"{Plans}/{id}/new-version");
        using var listed = await reader.GetAtAsync($"{Plans}?q=p-1&active=true");
        using var lookups = await reader.GetAtAsync($"{Root}/inspection-lookups");
        using var sampling = await reader.GetAtAsync($"{Root}/control-plans-aql?lot_size=1000&aql=1.0");
        using var badSampling = await reader.GetAtAsync($"{Root}/control-plans-aql?lot_size=0");
        using var deleted = await client.DeleteAsync(new Uri($"{Plans}/{id}", UriKind.Relative));
        using var missing = await client.GetAtAsync($"{Plans}/{id}");

        Assert.Equal(2, plan.GetProperty("parameters").GetArrayLength());
        foreach (var response in new[] { invalid, duplicate, unscoped, unknown, inverted, badSampling })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal("Changed", (await changed.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());
        var copy = (await version.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, copy.GetProperty("version").GetInt32());
        Assert.Equal(2, copy.GetProperty("parameters").GetArrayLength());
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, lookups.StatusCode);
        Assert.Equal(80, (await sampling.ReadJsonAsync()).GetProperty("data").GetProperty("sample_size").GetInt32());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>A failed inbound inspection holds the lot and raises a non-conformity; a concession releases it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Inspections_HoldTheLot_RaiseANonconformity_AndAreConceded()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("QiInspection");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var checkedPart = await factory.AddQualityProductAsync(world.Tenant);
        var lot = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new StockLot(world.LotItem, "QI-LOT");
            row.AssignTenant(world.Tenant);
            _ = ctx.StockLots.Add(row);
            _ = await ctx.SaveChangesAsync();
            return row.Id;
        });
        var plan = await client.CreateAsync(Plans, Plan("IN-1", checkedPart));
        var parameters = plan.GetProperty("parameters");
        var (diameter, visual) = (parameters[0].Id(), parameters[1].Id());
        var source = Guid.NewGuid();
        object trigger = new { trigger_stage = "inbound_goods_receipt", product_id = checkedPart, quantity = 2, lot_id = lot, source_type = "purchase_receipt", source_id = source, supplier_id = world.Supplier };

        using var opened = await client.PostAsJsonAsync(Inspections, trigger);
        using var again = await client.PostAsJsonAsync(Inspections, trigger);
        using var noPlan = await client.PostAsJsonAsync(Inspections, new { trigger_stage = "pre_shipment", quantity = 1 });
        using var wrongStage = await client.PostAsJsonAsync(Inspections, new { trigger_stage = "pre_shipment", quantity = 1, control_plan_id = plan.Id() });
        using var invalid = await client.PostAsJsonAsync(Inspections, new { quantity = 0 });
        var id = (await opened.ReadJsonAsync()).GetProperty("data")[0].Id();
        var held = await LotStatusAsync(lot);
        using var blocked = await client.GetAtAsync($"{Root}/release-check?source_type=purchase_receipt&source_id={source}");
        using var locked = await client.PutAsJsonAsync($"{Plans}/{plan.Id()}", new { parameters = Array.Empty<object>() });
        using var inUse = await client.DeleteAsync(new Uri($"{Plans}/{plan.Id()}", UriKind.Relative));
        using var incomplete = await client.PostAsJsonAsync($"{Inspections}/{id}/measurements", new { complete = true, measurements = new[] { new { parameter_id = diameter, measured_value = 10m } } });
        using var outOfRange = await client.PostAsJsonAsync($"{Inspections}/{id}/measurements", new { measurements = new[] { new { parameter_id = diameter, sample_index = 9, measured_value = 10m } } });
        using var early = await client.PostAsJsonAsync($"{Inspections}/{id}/concede", new { concession_notes = "too early" });
        using var failed = await client.PostAsJsonAsync($"{Inspections}/{id}/measurements", new
        {
            complete = true,
            measurements = new object[] { new { parameter_id = diameter, measured_value = 12m }, new { parameter_id = visual, passed = true } },
        });
        using var closed = await client.PostAtAsync($"{Inspections}/{id}/cancel");
        using var conceded = await client.PostAsJsonAsync($"{Inspections}/{id}/concede", new { concession_notes = "Usable" });
        using var released = await client.GetAtAsync($"{Root}/release-check?source_type=purchase_receipt&source_id={source}");
        using var listed = await client.GetAtAsync($"{Inspections}?lot_id={lot}&status=completed");
        using var shown = await client.GetAtAsync($"{Inspections}/{id}");

        Assert.Equal(HttpStatusCode.Created, opened.StatusCode);
        Assert.Equal(id, (await again.ReadJsonAsync()).GetProperty("data")[0].Id());
        foreach (var response in new[] { noPlan, wrongStage, invalid, locked, inUse, incomplete, outOfRange, early, closed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(StockLot.ComplianceQuarantine, held);
        Assert.False((await blocked.ReadJsonAsync()).GetProperty("data").GetProperty("releasable").GetBoolean());
        var result = (await failed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("fail", result.GetProperty("result").GetString());
        Assert.NotEqual(JsonValueKind.Null, result.GetProperty("ncr_id").ValueKind);
        Assert.Equal("conditional_pass", (await conceded.ReadJsonAsync()).GetProperty("data").GetProperty("result").GetString());
        Assert.True((await released.ReadJsonAsync()).GetProperty("data").GetProperty("releasable").GetBoolean());
        Assert.Equal(StockLot.ComplianceReleased, await LotStatusAsync(lot));
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("measurements").GetArrayLength());
    }

    /// <summary>A category plan applies to its products; passing and cancelling leave nothing blocked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Inspections_UseCategoryPlans_Pass_AndCancel()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("QiCategory");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (category, product) = await factory.InGlobalScopeAsync(async ctx =>
        {
            var group = new ProductCategory("Checked");
            group.AssignTenant(world.Tenant);
            _ = ctx.Set<ProductCategory>().Add(group);
            var part = new CatalogProduct("QI-CAT", "Checked part");
            part.AssignTenant(world.Tenant);
            part.Classify(group.Id, null, null);
            _ = ctx.Set<CatalogProduct>().Add(part);
            _ = await ctx.SaveChangesAsync();
            return (group.Id, part.Id);
        });
        var plan = await client.CreateAsync(Plans, new
        {
            code = "CAT-1",
            name = "Category",
            product_category_id = category,
            trigger_stage = "pre_shipment",
            sampling_method = "periodic_every_n",
            sampling_every_n = 4,
            parameters = new[] { new { name = "Look", check_type = "pass_fail_visual" }, new { name = "Photo", check_type = "photo_evidence" } },
        });
        var parameters = plan.GetProperty("parameters");
        object Trigger() => new { trigger_stage = "pre_shipment", product_id = product, quantity = 6 };

        var first = await OpenAsync(client, Trigger());
        var second = await OpenAsync(client, Trigger());
        using var noOutcome = await client.PostAsJsonAsync($"{Inspections}/{first.Id()}/measurements", new { measurements = new[] { new { parameter_id = parameters[0].Id() } } });
        using var noFile = await client.PostAsJsonAsync($"{Inspections}/{first.Id()}/measurements", new { measurements = new[] { new { parameter_id = parameters[1].Id(), passed = true } } });
        using var failedPhoto = await client.PostAsJsonAsync($"{Inspections}/{first.Id()}/measurements", new { measurements = new[] { new { parameter_id = parameters[1].Id(), passed = false } } });
        using var cancelled = await client.PostAtAsync($"{Inspections}/{second.Id()}/cancel");

        Assert.Equal(2, first.GetProperty("sample_size").GetInt32());
        Assert.NotEqual(first.GetProperty("number").GetString(), second.GetProperty("number").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noOutcome.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFile.StatusCode);
        Assert.Equal("in_progress", (await failedPhoto.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.False((await cancelled.ReadJsonAsync()).GetProperty("data").GetProperty("blocks_release").GetBoolean());
    }

    private static object Plan(string code, Guid product) => new
    {
        code,
        name = "Inbound checks",
        product_id = product,
        trigger_stage = "inbound_goods_receipt",
        sampling_method = "iso2859_aql",
        aql = 1.0m,
        parameters = new object[]
        {
            new { name = "Diameter", check_type = "quantitative_measurement", lower_limit = 9m, upper_limit = 11m, unit = "mm", is_critical = true },
            new { name = "Surface", check_type = "pass_fail_visual" },
        },
    };

    private static async Task<JsonElement> OpenAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Inspections, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data")[0];
    }

    private Task<string?> LotStatusAsync(Guid lot) =>
        factory.InGlobalScopeAsync(async ctx => (await ctx.StockLots.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == lot))!.ComplianceStatus);
}
