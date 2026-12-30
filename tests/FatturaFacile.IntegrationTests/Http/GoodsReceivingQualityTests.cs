// <copyright file="GoodsReceivingQualityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.GoodsReceivingTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The incoming inspection of quarantined goods and the supplier-defect reports raised from receipt lines.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class GoodsReceivingQualityTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Post_SendsInspectedGoodsToQuarantineAndApprovalReleasesThem()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrQuarantine");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m), (world.LotCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await RequireInspectionAsync(client, world.PlainItem);
        await RequireInspectionAsync(client, world.LotItem);
        var draft = await client.DraftAsync(
            world,
            order,
            new { purchase_order_line_id = lines[0], received_quantity = 6m, destination_location_id = world.Bin },
            new { purchase_order_line_id = lines[1], received_quantity = 3m, destination_location_id = world.Bin, tracking = new[] { new { lot_number = "Q-1", quantity = 3m } } });
        var id = draft.Id();

        var posted = await client.PostReceiptAsync(id);
        var plain = posted.GetProperty("lines")[0];
        var lot = posted.GetProperty("lines")[1];

        Assert.Equal(("in_quality_inspection", true), (posted.GetProperty("status").GetString(), posted.GetProperty("has_quality_control").GetBoolean()));
        Assert.Equal((0m, 6m, "pending_inspection", true), (plain.GetProperty("accepted_quantity").GetDecimal(), plain.GetProperty("quarantined_quantity").GetDecimal(), plain.GetProperty("quality_status").GetString(), posted.GetProperty("abilities").GetProperty("resolve_quality").GetBoolean()));
        Assert.Equal([6m, 0m, 3m, 0m], [await factory.OnHandAsync(world.PlainItem, world.QuarantineBin), await factory.OnHandAsync(world.PlainItem, world.Bin), await factory.OnHandAsync(world.LotItem, world.QuarantineBin), await factory.OnHandAsync(world.LotItem, world.Bin)]);
        var inspectionRequired = await factory.ReadAsync(async ctx => await ctx.Set<PurchaseReceipt>().IgnoreQueryFilters([QueryFilterNames.Tenant]).AsNoTracking().Where(r => r.PurchaseOrderId == order).Select(r => r.InspectionRequired).SingleAsync());
        Assert.True(inspectionRequired);

        var partial = await ResolveAsync(client, id, plain.Id(), new { outcome = "approve", quantity = 4m, notes = "  Good enough " });
        var partialLine = partial.Body.GetProperty("lines")[0];
        Assert.Equal(("passed", 4m, 0m, 2m, "in_quality_inspection", "Good enough"), (partialLine.GetProperty("quality_status").GetString(), partialLine.GetProperty("accepted_quantity").GetDecimal(), partialLine.GetProperty("quarantined_quantity").GetDecimal(), partialLine.GetProperty("rejected_quantity").GetDecimal(), partial.Body.GetProperty("status").GetString(), partialLine.GetProperty("quality_resolution_notes").GetString()));
        Assert.Equal([2m, 4m], [await factory.OnHandAsync(world.PlainItem, world.QuarantineBin), await factory.OnHandAsync(world.PlainItem, world.Bin)]);

        var repeated = await ResolveAsync(client, id, plain.Id(), new { outcome = "approve" });
        var finished = await ResolveAsync(client, id, lot.Id(), new { outcome = "approve" });
        var afterwards = await ResolveAsync(client, id, lot.Id(), new { outcome = "approve" });
        Assert.Equal((HttpStatusCode.Conflict, "qc_not_pending"), (repeated.Status, repeated.Code));
        Assert.Equal(("posted", "passed"), (finished.Body.GetProperty("status").GetString(), finished.Body.GetProperty("lines")[1].GetProperty("quality_status").GetString()));
        Assert.Equal([0m, 3m], [await factory.OnHandAsync(world.LotItem, world.QuarantineBin), await factory.OnHandAsync(world.LotItem, world.Bin)]);
        Assert.Equal(HttpStatusCode.Forbidden, afterwards.Status);
    }

    [Fact]
    public async Task Resolution_DowngradesToTheChosenBinAndRejectionKeepsTheGoodsInQuarantine()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrDowngrade");
        var other = await factory.AddExtraBinAsync(world, "storage");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m), (world.LotCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await RequireInspectionAsync(client, world.PlainItem);
        await RequireInspectionAsync(client, world.LotItem);
        var draft = await client.DraftAsync(
            world,
            order,
            new { purchase_order_line_id = lines[0], received_quantity = 5m, destination_location_id = world.Bin },
            new { purchase_order_line_id = lines[1], received_quantity = 4m, destination_location_id = world.Bin, tracking = new[] { new { lot_number = "Q-2", quantity = 4m } } });
        var id = draft.Id();
        var posted = await client.PostReceiptAsync(id);
        var plain = posted.GetProperty("lines")[0].Id();
        var lot = posted.GetProperty("lines")[1].Id();

        var missing = await ResolveAsync(client, id, plain, new { outcome = "downgrade" });
        var wrong = await ResolveAsync(client, id, plain, new { outcome = "downgrade", destination_location_id = world.OtherBin });
        var tooMany = await ResolveAsync(client, id, plain, new { outcome = "approve", quantity = 9m });
        var downgraded = await ResolveAsync(client, id, plain, new { outcome = "downgrade", destination_location_id = other });
        var rejected = await ResolveAsync(client, id, lot, new { outcome = "reject_return", quantity = 3m, notes = "Damaged" });

        Assert.Equal(("destination_required_for_downgrade", "location_wrong_warehouse", "resolution_quantity_invalid"), (missing.Code, wrong.Code, tooMany.Code));
        var downgradedLine = downgraded.Body.GetProperty("lines")[0];
        Assert.Equal(("downgraded", other.ToString()), (downgradedLine.GetProperty("quality_status").GetString(), downgradedLine.GetProperty("destination_location_id").GetString()));
        Assert.Equal([0m, 5m], [await factory.OnHandAsync(world.PlainItem, world.QuarantineBin), await factory.OnHandAsync(world.PlainItem, other)]);
        var rejectedLine = rejected.Body.GetProperty("lines")[1];
        Assert.Equal(("rejected_to_return", 0m, 4m, "posted"), (rejectedLine.GetProperty("quality_status").GetString(), rejectedLine.GetProperty("accepted_quantity").GetDecimal(), rejectedLine.GetProperty("rejected_quantity").GetDecimal(), rejected.Body.GetProperty("status").GetString()));
        Assert.Equal([4m, 0m], [await factory.OnHandAsync(world.LotItem, world.QuarantineBin), await factory.OnHandAsync(world.LotItem, world.Bin)]);
    }

    [Fact]
    public async Task Resolution_RefusesTheWrongRequests()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrResolveRules");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        await RequireInspectionAsync(client, world.PlainItem);
        var draft = await client.DraftAsync(world, order, new { purchase_order_line_id = lines[0], received_quantity = 5m, destination_location_id = world.Bin });
        var id = draft.Id();
        var line = draft.GetProperty("lines")[0].Id();
        var beforePosting = await ResolveAsync(client, id, line, new { outcome = "approve" });
        _ = await client.PostReceiptAsync(id);

        var unknownOutcome = await ResolveAsync(client, id, line, new { outcome = "burn" });
        var noOutcome = await ResolveAsync(client, id, line, new { quantity = 1 });
        var unknownLine = await ResolveAsync(client, id, Guid.NewGuid().ToString(), new { outcome = "approve" });
        var unknownReceipt = await ResolveAsync(client, Guid.NewGuid().ToString(), line, new { outcome = "approve" });
        var asReader = await ResolveAsync(reader, id, line, new { outcome = "approve" });

        Assert.Equal(HttpStatusCode.Forbidden, beforePosting.Status);
        Assert.Equal(
            [HttpStatusCode.UnprocessableEntity, HttpStatusCode.UnprocessableEntity, HttpStatusCode.NotFound, HttpStatusCode.NotFound, HttpStatusCode.Forbidden],
            [unknownOutcome.Status, noOutcome.Status, unknownLine.Status, unknownReceipt.Status, asReader.Status]);
    }

    [Fact]
    public async Task Ncr_IsRaisedOncePerLineOnAPostedReceipt()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrNcr");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m), (world.LotCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var draft = await client.DraftAsync(
            world,
            order,
            new { purchase_order_line_id = lines[0], received_quantity = 5m, destination_location_id = world.Bin },
            new { purchase_order_line_id = lines[1], received_quantity = 2m, destination_location_id = world.Bin, tracking = new[] { new { lot_number = "N-1", quantity = 2m } } });
        var id = draft.Id();
        var first = draft.GetProperty("lines")[0].Id();
        var second = draft.GetProperty("lines")[1].Id();

        var onDraft = await RaiseAsync(client, id, first, new { severity = "minor" });
        _ = await client.PostReceiptAsync(id);
        var raised = await RaiseAsync(client, id, first, new { severity = "major", title = "  Cracked cases ", description = "Three cases cracked", quantity = 3m });
        var defaults = await RaiseAsync(client, id, second, new { severity = "critical" });
        var again = await RaiseAsync(client, id, first, new { severity = "minor" });
        var badSeverity = await RaiseAsync(client, id, second, new { severity = "dire" });
        var unknownLine = await RaiseAsync(client, id, Guid.NewGuid().ToString(), new { severity = "minor" });
        var asReader = await RaiseAsync(reader, id, second, new { severity = "minor" });

        Assert.Equal(HttpStatusCode.Forbidden, onDraft.Status);
        Assert.Equal(HttpStatusCode.Created, raised.Status);
        var ncrLine = raised.Body.GetProperty("lines")[0];
        Assert.StartsWith("NCR-", ncrLine.GetProperty("ncr_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(("major", JsonValueKind.String), (ncrLine.GetProperty("ncr_severity").GetString(), ncrLine.GetProperty("ncr_raised_at").ValueKind));
        var stored = await factory.ReadAsync(async ctx => await ctx.Set<GoodsReceivingLine>().IgnoreQueryFilters([QueryFilterNames.Tenant]).AsNoTracking().SingleAsync(l => l.Id == Guid.Parse(first)));
        Assert.Equal(("Cracked cases", "Three cases cracked", 3m), (stored.NcrTitle, stored.NcrDescription, stored.NcrQuantity));
        Assert.Equal(HttpStatusCode.Created, defaults.Status);
        var defaultStored = await factory.ReadAsync(async ctx => await ctx.Set<GoodsReceivingLine>().IgnoreQueryFilters([QueryFilterNames.Tenant]).AsNoTracking().SingleAsync(l => l.Id == Guid.Parse(second)));
        Assert.Equal((2m, true), (defaultStored.NcrQuantity, defaultStored.NcrTitle!.EndsWith(" / 2", StringComparison.Ordinal)));
        Assert.Equal((HttpStatusCode.Conflict, "ncr_already_raised"), (again.Status, again.Code));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSeverity.Status);
        Assert.Equal(HttpStatusCode.NotFound, unknownLine.Status);
        Assert.Equal(HttpStatusCode.Forbidden, asReader.Status);
    }

    [Fact]
    public async Task Ncr_RefusesAQuantityAboveTheReceivedOne()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrNcrQty");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await client.DraftAsync(world, order, new { purchase_order_line_id = lines[0], received_quantity = 2m, destination_location_id = world.Bin });
        _ = await client.PostReceiptAsync(draft.Id());

        var response = await RaiseAsync(client, draft.Id(), draft.GetProperty("lines")[0].Id(), new { severity = "minor", quantity = 3m });

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "ncr_quantity_invalid"), (response.Status, response.Code));
    }

    private static Task<GoodsReceivingReply> ResolveAsync(HttpClient client, string receipt, string line, object body) =>
        client.CallAsync(HttpMethod.Post, $"{Root}/{receipt}/lines/{line}/quality-resolution", body);

    private static Task<GoodsReceivingReply> RaiseAsync(HttpClient client, string receipt, string line, object body) =>
        client.CallAsync(HttpMethod.Post, $"{Root}/{receipt}/lines/{line}/ncr", body);

    private static async Task RequireInspectionAsync(HttpClient client, Guid item)
    {
        var rule = await client.CallAsync(HttpMethod.Put, $"{Root}/qc-rules", new { scope_type = "item", scope_id = item, is_required = true });
        Assert.Equal(HttpStatusCode.OK, rule.Status);
    }
}
