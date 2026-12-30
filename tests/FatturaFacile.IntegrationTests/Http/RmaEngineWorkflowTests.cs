// <copyright file="RmaEngineWorkflowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.RmaEngineSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The approval of a return of the RMA engine, the booking of its prepaid label and the refusals of the lifecycle.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class RmaEngineWorkflowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Rma_IsApprovedThenGetsItsLabelAndTravels()
    {
        var world = await factory.SeedReturnsWorldAsync("EngFlow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 5);
        var rma = await client.RequestEngineRmaAsync(world, sale, 2m);
        var id = rma.Id();

        using var earlyLabel = await client.PostAsJsonAsync($"{EngineRmas}/{id}/label", new { carrier_code = "swiss_post" });
        var approved = await client.DoEngineAsync(id, "approve", new { });
        using var missingCarrier = await client.PostAsJsonAsync($"{EngineRmas}/{id}/label", new { });
        using var badCarrier = await client.PostAsJsonAsync($"{EngineRmas}/{id}/label", new { carrier_code = "ups" });
        var traveling = await client.DoEngineAsync(id, "label", new { carrier_code = "swiss_post" });
        using var labelAgain = await client.PostAsJsonAsync($"{EngineRmas}/{id}/label", new { carrier_code = "dhl" });
        using var approveAgain = await client.PostAsJsonAsync($"{EngineRmas}/{id}/approve", new { });
        using var printed = await client.GetAtAsync($"{EngineRmas}/{id}/label");
        var html = await printed.Content.ReadAsStringAsync();

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "status", "rma_engine_label_not_approved"), (earlyLabel.StatusCode, string.Join(',', await earlyLabel.ErrorKeysAsync()), await earlyLabel.ProblemCodeAsync()));
        Assert.Equal(("approved", JsonValueKind.Null, 2m), (approved.GetProperty("status").GetString(), approved.GetProperty("tracking_number").ValueKind, approved.GetProperty("lines")[0].GetProperty("approved_qty").AsDecimal()));
        Assert.NotEqual(JsonValueKind.Null, approved.GetProperty("approved_at").ValueKind);
        Assert.Equal(["in_transit", "received"], [.. approved.GetProperty("allowed_transitions").EnumerateArray().Select(t => t.GetString()!)]);
        Assert.Equal(["carrier_code"], await missingCarrier.ErrorKeysAsync());
        Assert.Equal(["carrier_code"], await badCarrier.ErrorKeysAsync());

        var tracking = traveling.GetProperty("tracking_number").GetString()!;
        Assert.Equal(("in_transit", "swiss_post", 18, EngineNumber(1), $"/api/v1/rma-engine/rmas/{id}/label"), (traveling.GetProperty("status").GetString(), traveling.GetProperty("carrier_code").GetString(), tracking.Length, traveling.GetProperty("rma_barcode").GetString(), traveling.GetProperty("return_label_url").GetString()));
        Assert.StartsWith("99", tracking, StringComparison.Ordinal);
        Assert.NotEqual(JsonValueKind.Null, traveling.GetProperty("in_transit_at").ValueKind);
        Assert.Equal(["received"], [.. traveling.GetProperty("allowed_transitions").EnumerateArray().Select(t => t.GetString()!)]);

        var history = traveling.GetProperty("history");
        Assert.Equal([(null, "requested"), ("requested", "approved"), ("approved", "in_transit")], [.. history.EnumerateArray().Select(h => (h.GetProperty("from_status").GetString(), h.GetProperty("to_status").GetString()))]);
        Assert.Equal(tracking, history[2].GetProperty("metadata").GetProperty("tracking_number").GetString());
        var document = traveling.GetProperty("documents")[0];
        Assert.Equal(("return_label", tracking, "swiss_post"), (document.GetProperty("document_type").GetString(), document.GetProperty("reference").GetString(), document.GetProperty("meta").GetProperty("carrier_code").GetString()));
        Assert.Contains(tracking, document.GetProperty("meta").GetProperty("tracking_url").GetString(), StringComparison.Ordinal);

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "rma_engine_label_not_approved"), (labelAgain.StatusCode, await labelAgain.ProblemCodeAsync()));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "status", "rma_engine_transition"), (approveAgain.StatusCode, string.Join(',', await approveAgain.ErrorKeysAsync()), await approveAgain.ProblemCodeAsync()));
        Assert.Equal((HttpStatusCode.OK, "text/html"), (printed.StatusCode, printed.Content.Headers.ContentType?.MediaType));
        Assert.Contains(EngineNumber(1), html, StringComparison.Ordinal);
        Assert.Contains(tracking, html, StringComparison.Ordinal);
        Assert.Contains("Swiss Post", html, StringComparison.Ordinal);
        Assert.Equal(2, html.Split("<svg", StringSplitOptions.None).Length - 1);
    }

    [Fact]
    public async Task Approval_BooksTheLabelOfTheCarrierOfThePolicyOrOfTheRequest()
    {
        var world = await factory.SeedReturnsWorldAsync("EngCarrier");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        async Task<string> NewRmaAsync() => (await client.RequestEngineRmaAsync(world, await client.SellAsync(world, 3))).Id();

        var withCarrier = await NewRmaAsync();
        using var unknownWarehouse = await client.PostAsJsonAsync($"{EngineRmas}/{withCarrier}/approve", new { carrier_code = "gls", warehouse_id = Guid.NewGuid() });
        var shipped = await client.DoEngineAsync(withCarrier, "approve", new { carrier_code = "gls", warehouse_id = warehouse });
        var withoutLabel = await client.DoEngineAsync(await NewRmaAsync(), "approve", new { carrier_code = "dhl", generate_label = false });
        using var policy = await client.PutAsJsonAsync(EngineRoot + "/policies", new { fiscal_country = "IT", return_window_days = 30, warranty_months = 24, restocking_fee_percent = 0, default_carrier_code = "brt" });
        var byPolicy = await client.DoEngineAsync(await NewRmaAsync(), "approve", new { });

        Assert.Equal(("warehouse_id", "rma_engine_warehouse_unknown"), (string.Join(',', await unknownWarehouse.ErrorKeysAsync()), await unknownWarehouse.ProblemCodeAsync()));
        Assert.Equal(("in_transit", "gls", 11, warehouse.ToString()), (shipped.GetProperty("status").GetString(), shipped.GetProperty("carrier_code").GetString(), shipped.GetProperty("tracking_number").GetString()!.Length, shipped.GetProperty("warehouse_id").GetString()));
        Assert.Equal(("approved", JsonValueKind.Null), (withoutLabel.GetProperty("status").GetString(), withoutLabel.GetProperty("tracking_number").ValueKind));
        Assert.Equal(HttpStatusCode.OK, policy.StatusCode);
        Assert.Equal(("in_transit", "brt", 12), (byPolicy.GetProperty("status").GetString(), byPolicy.GetProperty("carrier_code").GetString(), byPolicy.GetProperty("tracking_number").GetString()!.Length));
        Assert.Equal(2, shipped.GetProperty("history").EnumerateArray().Count(h => h.GetProperty("from_status").ValueKind != JsonValueKind.Null));
    }

    [Fact]
    public async Task Approval_FixesTheApprovedQuantityOfEveryLineOrRefusesTheReturn()
    {
        var world = await factory.SeedReturnsWorldAsync("EngApprove");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        async Task<JsonElement> TwoLinesAsync()
        {
            var sale = await client.SellAsync(world, 3);
            using var response = await client.PostAsJsonAsync(EngineRmas, new
            {
                customer_id = world.Customer,
                return_channel = "portal",
                source_type = "invoice",
                source_id = sale.Invoice,
                lines = new[]
                {
                    new { source_line_id = sale.Item, requested_qty = 1, return_reason_code = "customer_remorse" },
                    new { source_line_id = sale.Item, requested_qty = 1, return_reason_code = "defective" },
                },
            });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            return (await response.ReadJsonAsync()).GetProperty("data").Clone();
        }

        var rma = await TwoLinesAsync();
        var id = rma.Id();
        var lines = rma.EngineLineIds();

        using var foreign = await client.PostAsJsonAsync($"{EngineRmas}/{id}/approve", new { lines = new[] { new { line_id = Guid.NewGuid(), approved_qty = 1 } } });
        using var tooMuch = await client.PostAsJsonAsync($"{EngineRmas}/{id}/approve", new { lines = new[] { new { line_id = lines[0], approved_qty = 2 } } });
        using var nothing = await client.PostAsJsonAsync($"{EngineRmas}/{id}/approve", new { lines = new[] { new { line_id = lines[0], approved_qty = 0 }, new { line_id = lines[1], approved_qty = 0 } } });
        using var invalid = await client.PostAsJsonAsync($"{EngineRmas}/{id}/approve", new { lines = new[] { new { line_id = lines[0] } }, carrier_code = "ups", generate_label = "yes" });
        var partial = await client.DoEngineAsync(id, "approve", new { lines = new[] { new { line_id = lines[0], approved_qty = 1 } } });

        Assert.Equal(("lines", "rma_engine_approve_line_not_of_rma"), (string.Join(',', await foreign.ErrorKeysAsync()), await foreign.ProblemCodeAsync()));
        Assert.Equal(("lines", "rma_engine_approve_quantity_exceeds"), (string.Join(',', await tooMuch.ErrorKeysAsync()), await tooMuch.ProblemCodeAsync()));
        Assert.Equal(("lines", "rma_engine_nothing_approved"), (string.Join(',', await nothing.ErrorKeysAsync()), await nothing.ProblemCodeAsync()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("approved", partial.GetProperty("status").GetString());
        Assert.Equal([1m, 0m], [.. partial.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("approved_qty").AsDecimal())]);

        var refused = await TwoLinesAsync();
        var refusedId = refused.Id();
        var rejected = await client.DoEngineAsync(refusedId, "approve", new { rejection_reason = "Out of policy" });
        using var rejectAgain = await client.PostAsJsonAsync($"{EngineRmas}/{refusedId}/approve", new { rejection_reason = "Again" });
        using var approveRejected = await client.PostAsJsonAsync($"{EngineRmas}/{refusedId}/approve", new { });
        using var labelRejected = await client.PostAsJsonAsync($"{EngineRmas}/{refusedId}/label", new { carrier_code = "dhl" });
        using var longReason = await client.PostAsJsonAsync($"{EngineRmas}/{refusedId}/approve", new { rejection_reason = new string('r', 2001) });

        Assert.Equal(("rejected", "Out of policy", JsonValueKind.Null, 0), (rejected.GetProperty("status").GetString(), rejected.GetProperty("rejection_reason").GetString(), rejected.GetProperty("approved_at").ValueKind, rejected.GetProperty("allowed_transitions").GetArrayLength()));
        Assert.NotEqual(JsonValueKind.Null, rejected.GetProperty("rejected_at").ValueKind);
        Assert.Equal(("rejected", "Out of policy"), (rejected.GetProperty("history")[1].GetProperty("to_status").GetString(), rejected.GetProperty("history")[1].GetProperty("note").GetString()));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "status", "rma_engine_transition"), (rejectAgain.StatusCode, string.Join(',', await rejectAgain.ErrorKeysAsync()), await rejectAgain.ProblemCodeAsync()));
        Assert.Equal("rma_engine_transition", await approveRejected.ProblemCodeAsync());
        Assert.Equal("rma_engine_label_not_approved", await labelRejected.ProblemCodeAsync());
        Assert.Equal(["rejection_reason"], await longReason.ErrorKeysAsync());
    }
}
