// <copyright file="RmaEngineRequestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ReturnsTestSupport;
using static FatturaFacile.IntegrationTests.Support.RmaEngineSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The return requests of the RMA engine: request, detail, the policies that shape them, the eligibility rules (window, warranty,
/// lots, serial numbers, returnable quantities) and the sources a return can refer to.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class RmaEngineRequestTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Policies = EngineRoot + "/policies";

    [Fact]
    public async Task Rma_IsRequestedAndShownWithItsSale()
    {
        var world = await factory.SeedReturnsWorldAsync("EngRequest");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 10);

        using var created = await client.PostAsJsonAsync(EngineRmas, new
        {
            customer_id = world.Customer,
            return_channel = "portal",
            source_type = "invoice",
            source_id = sale.Invoice,
            notes = "Not needed",
            lines = new[] { new { source_line_id = sale.Item, requested_qty = 2, return_reason_code = "customer_remorse", photo_attachments = new[] { new { path = "photos/a.jpg", name = "front", kind = "customer" } } } },
        });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var second = await client.RequestEngineRmaAsync(world, sale, 1m, "defective", "ecommerce");
        using var shown = await client.GetAtAsync($"{EngineRmas}/{data.Id()}");
        var detail = (await shown.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);
        Assert.Equal((EngineNumber(1), "requested", "portal", "IT", "EUR", "Acme Returns", sale.Invoice), (data.GetProperty("rma_number").GetString(), data.GetProperty("status").GetString(), data.GetProperty("return_channel").GetString(), data.GetProperty("fiscal_country").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("customer_name").GetString(), data.GetProperty("original_sales_invoice_id").GetString()));
        Assert.Equal((world.Customer.ToString(), JsonValueKind.Null, JsonValueKind.Null, "Not needed", false, 0m), (data.GetProperty("customer_id").GetString(), data.GetProperty("original_sales_order_id").ValueKind, data.GetProperty("legal_entity_id").ValueKind, data.GetProperty("notes").GetString(), data.GetProperty("window_overridden").GetBoolean(), data.GetProperty("total_refund_amount").AsDecimal()));
        Assert.Equal(["approved", "rejected"], [.. data.GetProperty("allowed_transitions").EnumerateArray().Select(t => t.GetString()!)]);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("approved_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("requested_at").ValueKind);
        var line = data.GetProperty("lines")[0];
        Assert.Equal((world.Product.ToString(), "Returned router", 2m, 0m, 0m, 90m, 22m, "customer_remorse", 0m), (line.GetProperty("product_id").GetString(), line.GetProperty("description").GetString(), line.GetProperty("requested_qty").AsDecimal(), line.GetProperty("approved_qty").AsDecimal(), line.GetProperty("received_qty").AsDecimal(), line.GetProperty("unit_price").AsDecimal(), line.GetProperty("tax_rate").AsDecimal(), line.GetProperty("return_reason_code").GetString(), line.GetProperty("restocking_fee_percent").AsDecimal()));
        Assert.Equal((sale.Item, JsonValueKind.Null), (line.GetProperty("original_invoice_line_id").GetString(), line.GetProperty("original_order_line_id").ValueKind));
        var photo = line.GetProperty("photo_attachments")[0];
        Assert.Equal(("photos/a.jpg", "front", "customer"), (photo.GetProperty("path").GetString(), photo.GetProperty("name").GetString(), photo.GetProperty("kind").GetString()));
        Assert.Equal(0, second.GetProperty("lines")[0].GetProperty("photo_attachments").GetArrayLength());
        Assert.Equal((EngineNumber(2), HttpStatusCode.OK, data.Id()), (second.GetProperty("rma_number").GetString(), shown.StatusCode, detail.Id()));
        var history = detail.GetProperty("history");
        Assert.Equal(1, history.GetArrayLength());
        Assert.Equal((JsonValueKind.Null, "requested"), (history[0].GetProperty("from_status").ValueKind, history[0].GetProperty("to_status").GetString()));
        Assert.NotEqual(JsonValueKind.Null, history[0].GetProperty("actor_id").ValueKind);
        Assert.Equal(0, detail.GetProperty("documents").GetArrayLength());
    }

    [Fact]
    public async Task Policies_ShapeTheFeesTheCarrierAndTheWindow()
    {
        var world = await factory.SeedReturnsWorldAsync("EngPolicy");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var legal = Guid.NewGuid();

        using var none = await client.GetAtAsync(Policies);
        using var saved = await client.PutAsJsonAsync(Policies, new { fiscal_country = "IT", return_window_days = 30, warranty_months = 24, restocking_fee_percent = 10, default_carrier_code = "dhl" });
        var policy = (await saved.ReadJsonAsync()).GetProperty("data");
        using var changed = await client.PutAsJsonAsync(Policies, new { fiscal_country = "IT", return_window_days = 30, warranty_months = 24, restocking_fee_percent = 15, default_carrier_code = "dhl", require_lot_match = true, is_active = true });
        var again = (await changed.ReadJsonAsync()).GetProperty("data");
        using var entity = await client.PutAsJsonAsync(Policies, new { legal_entity_id = legal, fiscal_country = "CH", return_window_days = 60, warranty_months = 12, restocking_fee_percent = 5, require_lot_match = false });
        using var listed = await client.GetAtAsync(Policies);
        var all = (await listed.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(0, (await none.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal((HttpStatusCode.OK, JsonValueKind.Null, "IT", 30, 24, 10m, "dhl", true, true), (saved.StatusCode, policy.GetProperty("legal_entity_id").ValueKind, policy.GetProperty("fiscal_country").GetString(), policy.GetProperty("return_window_days").GetInt32(), policy.GetProperty("warranty_months").GetInt32(), policy.GetProperty("restocking_fee_percent").AsDecimal(), policy.GetProperty("default_carrier_code").GetString(), policy.GetProperty("require_lot_match").GetBoolean(), policy.GetProperty("is_active").GetBoolean()));
        Assert.Equal((policy.Id(), 15m), (again.Id(), again.GetProperty("restocking_fee_percent").AsDecimal()));
        Assert.Equal(2, all.GetArrayLength());
        Assert.Equal((JsonValueKind.Null, legal.ToString(), "CH", false), (all[0].GetProperty("legal_entity_id").ValueKind, all[1].GetProperty("legal_entity_id").GetString(), all[1].GetProperty("fiscal_country").GetString(), all[1].GetProperty("require_lot_match").GetBoolean()));

        async Task<JsonElement> RequestAsync(ReturnSale sale, object? legalEntity)
        {
            using var response = await client.PostAsJsonAsync(EngineRmas, new
            {
                customer_id = world.Customer,
                return_channel = "b2b_call",
                source_type = "invoice",
                source_id = sale.Invoice,
                legal_entity_id = legalEntity,
                lines = new[]
                {
                    new { source_line_id = sale.Item, requested_qty = 1, return_reason_code = "customer_remorse" },
                    new { source_line_id = sale.Item, requested_qty = 1, return_reason_code = "defective" },
                },
            });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            return (await response.ReadJsonAsync()).GetProperty("data").Clone();
        }

        var company = await RequestAsync(await client.SellAsync(world, 3), null);
        var entityRma = await RequestAsync(await client.SellAsync(world, 3), legal);
        static string FeesOf(JsonElement rma) => string.Join("/", rma.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("restocking_fee_percent").AsDecimal().ToString("0.##", CultureInfo.InvariantCulture)));

        Assert.Equal(("15/0", "dhl"), (FeesOf(company), company.GetProperty("carrier_code").GetString()));
        Assert.Equal(("5/0", JsonValueKind.Null, legal.ToString()), (FeesOf(entityRma), entityRma.GetProperty("carrier_code").ValueKind, entityRma.GetProperty("legal_entity_id").GetString()));

        using var sources = await client.GetAtAsync($"{EngineRoot}/sources?customer_id={world.Customer}&legal_entity_id={legal}");
        using var companySources = await client.GetAtAsync($"{EngineRoot}/sources?customer_id={world.Customer}");
        Assert.All((await sources.ReadJsonAsync()).GetProperty("data").EnumerateArray(), s => Assert.Equal(60, s.GetProperty("window_days").GetInt32()));
        Assert.All((await companySources.ReadJsonAsync()).GetProperty("data").EnumerateArray(), s => Assert.Equal(30, s.GetProperty("window_days").GetInt32()));

        using var off = await client.PutAsJsonAsync(Policies, new { legal_entity_id = legal, fiscal_country = "CH", return_window_days = 60, warranty_months = 12, restocking_fee_percent = 5, is_active = false });
        var fallback = await RequestAsync(await client.SellAsync(world, 3), legal);
        Assert.Equal((HttpStatusCode.OK, "15/0"), (off.StatusCode, FeesOf(fallback)));
    }

    [Fact]
    public async Task Policies_AreValidatedAndKeptByApproversOnly()
    {
        var world = await factory.SeedReturnsWorldAsync("EngPolicyRules");
        var writerEmail = await factory.AddEngineWriterAsync(world);
        var approverEmail = await factory.AddEngineApproverAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var writer = await factory.CreateBearerClientAsync(writerEmail);
        using var approver = await factory.CreateBearerClientAsync(approverEmail);
        var body = new { fiscal_country = "CH", return_window_days = 14, warranty_months = 6, restocking_fee_percent = 0 };

        using var empty = await owner.PutAsJsonAsync(Policies, new { });
        using var outOfRange = await owner.PutAsJsonAsync(Policies, new { fiscal_country = "DE", return_window_days = 731, warranty_months = 121, restocking_fee_percent = 101, default_carrier_code = "ups" });
        using var wrongTypes = await owner.PutAsJsonAsync(Policies, new { fiscal_country = "IT", return_window_days = "soon", warranty_months = 12.5, restocking_fee_percent = 1, is_active = "yes" });
        using var byWriter = await writer.PutAsJsonAsync(Policies, body);
        using var readByWriter = await writer.GetAtAsync(Policies);
        using var byApprover = await approver.PutAsJsonAsync(Policies, body);

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "fiscal_country,restocking_fee_percent,return_window_days,warranty_months"), (empty.StatusCode, string.Join(",", await empty.ErrorKeysAsync())));
        Assert.Equal(["default_carrier_code", "fiscal_country", "restocking_fee_percent", "return_window_days", "warranty_months"], await outOfRange.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.Contains("return_window_days", await wrongTypes.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.Forbidden, HttpStatusCode.OK, HttpStatusCode.OK), (byWriter.StatusCode, readByWriter.StatusCode, byApprover.StatusCode));
    }

    [Fact]
    public async Task Sources_ShowWhatCanStillBeReturnedOfEveryLine()
    {
        var world = await factory.SeedReturnsWorldAsync("EngSources");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 5);
        var old = await client.SellAsync(world, 40);
        var (order, orderItem) = await factory.AddSalesOrderAsync(world, world.Customer, 5, confirmed: true);
        _ = await factory.AddSalesOrderAsync(world, world.Customer, 5, confirmed: false);

        async Task<JsonElement> SourcesAsync(string query)
        {
            using var response = await client.GetAtAsync($"{EngineRoot}/sources{query}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.ReadJsonAsync()).GetProperty("data").Clone();
        }

        static JsonElement Pick(JsonElement list, string id) => list.EnumerateArray().Single(s => string.Equals(s.GetProperty("id").GetString(), id, StringComparison.Ordinal));

        var all = await SourcesAsync($"?customer_id={world.Customer}");
        var source = Pick(all, sale.Invoice);
        var line = source.GetProperty("lines")[0];
        var number = source.GetProperty("number").GetString()!;
        var expiry = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-5).AddMonths(24);

        Assert.Equal(4, all.GetArrayLength());
        Assert.Equal(("invoice", "IT", "EUR", 30, true, true, 5, world.Customer.ToString(), Day(expiry)), (source.GetProperty("type").GetString(), source.GetProperty("fiscal_country").GetString(), source.GetProperty("currency").GetString(), source.GetProperty("window_days").GetInt32(), source.GetProperty("within_window").GetBoolean(), source.GetProperty("within_warranty").GetBoolean(), source.GetProperty("days_since_sale").GetInt32(), source.GetProperty("customer_id").GetString(), source.GetProperty("warranty_ends_on").GetString()));
        Assert.Equal((sale.Item, world.Product.ToString(), 3m, 0m, 3m, 90m, 22m), (line.GetProperty("source_line_id").GetString(), line.GetProperty("product_id").GetString(), line.GetProperty("quantity_sold").AsDecimal(), line.GetProperty("quantity_returned").AsDecimal(), line.GetProperty("quantity_available").AsDecimal(), line.GetProperty("unit_price").AsDecimal(), line.GetProperty("tax_rate").AsDecimal()));
        Assert.Equal((false, 40), (Pick(all, old.Invoice).GetProperty("within_window").GetBoolean(), Pick(all, old.Invoice).GetProperty("days_since_sale").GetInt32()));
        Assert.Equal(("sales_order", orderItem.ToString()), (Pick(all, order.ToString()).GetProperty("type").GetString(), Pick(all, order.ToString()).GetProperty("lines")[0].GetProperty("source_line_id").GetString()));

        var rma = await client.RequestEngineRmaAsync(world, sale, 2m);
        var legacy = await client.RequestRmaAsync(world, sale, 1m, "changed_mind");
        var after = Pick(await SourcesAsync($"?customer_id={world.Customer}&type=invoice"), sale.Invoice).GetProperty("lines")[0];
        using var rejected = await client.PostAsJsonAsync($"{EngineRmas}/{rma.Id()}/approve", new { rejection_reason = "No" });
        var freed = Pick(await SourcesAsync($"?customer_id={world.Customer}&type=invoice"), sale.Invoice).GetProperty("lines")[0];

        Assert.Equal((3m, 0m), (after.GetProperty("quantity_returned").AsDecimal(), after.GetProperty("quantity_available").AsDecimal()));
        Assert.Equal((1m, 2m), (freed.GetProperty("quantity_returned").AsDecimal(), freed.GetProperty("quantity_available").AsDecimal()));
        Assert.NotEqual(JsonValueKind.Null, legacy.GetProperty("created_at").ValueKind);
        Assert.Equal(1, (await SourcesAsync($"?customer_id={world.Customer}&type=sales_order")).GetArrayLength());
        Assert.Equal(1, (await SourcesAsync($"?search={number.ToUpperInvariant()}")).GetArrayLength());
        Assert.Equal(0, (await SourcesAsync($"?customer_id={world.OtherCustomer}")).GetArrayLength());
        Assert.Equal(0, (await SourcesAsync("?search=" + Guid.NewGuid().ToString("N"))).GetArrayLength());

        using var badType = await client.GetAtAsync($"{EngineRoot}/sources?type=pos_sale");
        using var badCustomer = await client.GetAtAsync($"{EngineRoot}/sources?customer_id=x&legal_entity_id=y");
        Assert.Equal((HttpStatusCode.UnprocessableEntity, HttpStatusCode.UnprocessableEntity), (badType.StatusCode, badCustomer.StatusCode));
        Assert.Equal(["customer_id", "legal_entity_id"], await badCustomer.ErrorKeysAsync());
    }

    [Fact]
    public async Task Request_RefusesWhatIsInvalidOrDoesNotBelongToTheCompany()
    {
        var world = await factory.SeedReturnsWorldAsync("EngRefuse");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 4);
        var line = new { source_line_id = sale.Item, requested_qty = 1, return_reason_code = "customer_remorse" };

        async Task<HttpResponseMessage> PostAsync(object body) => await client.PostAsJsonAsync(EngineRmas, body);

        static object Body(Guid customer, Guid source, object[] lines, string type = "invoice") => new { customer_id = customer, return_channel = "portal", source_type = type, source_id = source, lines };

        using var unknownCustomer = await PostAsync(Body(world.ForeignCustomer, Guid.Parse(sale.Invoice), [line]));
        using var mismatch = await PostAsync(Body(world.OtherCustomer, Guid.Parse(sale.Invoice), [line]));
        using var unknownSource = await PostAsync(Body(world.Customer, Guid.NewGuid(), [line]));
        using var unknownOrder = await PostAsync(Body(world.Customer, Guid.NewGuid(), [line], "sales_order"));
        using var foreignLine = await PostAsync(Body(world.Customer, Guid.Parse(sale.Invoice), [new { source_line_id = Guid.NewGuid(), requested_qty = 1, return_reason_code = "defective" }]));
        using var tooMuch = await PostAsync(Body(world.Customer, Guid.Parse(sale.Invoice), [new { source_line_id = sale.Item, requested_qty = 4, return_reason_code = "customer_remorse" }]));
        using var twice = await PostAsync(Body(world.Customer, Guid.Parse(sale.Invoice), [new { source_line_id = sale.Item, requested_qty = 2, return_reason_code = "customer_remorse" }, new { source_line_id = sale.Item, requested_qty = 2, return_reason_code = "customer_remorse" }]));
        using var empty = await PostAsync(new { });
        using var posSource = await PostAsync(new { customer_id = world.Customer, return_channel = "portal", source_type = "pos_sale", source_id = sale.Invoice, lines = new[] { line } });
        using var badFields = await PostAsync(new { customer_id = world.Customer, return_channel = "fax", source_type = "invoice", source_id = sale.Invoice, override_window = "yes", notes = new string('n', 2001), lines = new[] { new { source_line_id = "x", requested_qty = 0, return_reason_code = "nope" } } });
        using var badChannel = await PostAsync(new { customer_id = world.Customer, return_channel = "fax", source_type = "invoice", source_id = sale.Invoice, lines = new[] { line } });
        using var noLines = await PostAsync(new { customer_id = world.Customer, return_channel = "portal", source_type = "invoice", source_id = sale.Invoice, lines = Array.Empty<object>() });

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "customer_id", "rma_engine_customer_unknown"), (unknownCustomer.StatusCode, string.Join(",", await unknownCustomer.ErrorKeysAsync()), await unknownCustomer.ProblemCodeAsync()));
        Assert.Equal(("customer_id", "rma_engine_customer_mismatch"), (string.Join(",", await mismatch.ErrorKeysAsync()), await mismatch.ProblemCodeAsync()));
        Assert.Equal(("source_id", "rma_engine_source_not_found"), (string.Join(",", await unknownSource.ErrorKeysAsync()), await unknownSource.ProblemCodeAsync()));
        Assert.Equal(["source_id"], await unknownOrder.ErrorKeysAsync());
        Assert.Equal(("lines.0.source_line_id", "rma_engine_line_not_of_source"), (string.Join(",", await foreignLine.ErrorKeysAsync()), await foreignLine.ProblemCodeAsync()));
        Assert.Equal(("lines.0.requested_qty", "rma_engine_quantity_exceeds"), (string.Join(",", await tooMuch.ErrorKeysAsync()), await tooMuch.ProblemCodeAsync()));
        Assert.Equal(["lines.1.requested_qty"], await twice.ErrorKeysAsync());
        Assert.Equal(["customer_id", "lines", "return_channel", "source_id", "source_type"], await empty.ErrorKeysAsync());
        Assert.Equal(["source_type"], await posSource.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFields.StatusCode);
        Assert.Equal(["return_channel"], await badChannel.ErrorKeysAsync());
        Assert.Equal(["lines"], await noLines.ErrorKeysAsync());
    }

    [Fact]
    public async Task Request_AfterTheWindowNeedsAnApproverAndTheWarrantyAllowsDefects()
    {
        var world = await factory.SeedReturnsWorldAsync("EngWindow");
        var writerEmail = await factory.AddEngineWriterAsync(world);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var writer = await factory.CreateBearerClientAsync(writerEmail);
        var late = await owner.SellAsync(world, 40);
        var ancient = await owner.SellAsync(world, 900);

        object Body(ReturnSale sale, string reason, bool? overrideWindow = null) => new
        {
            customer_id = world.Customer,
            return_channel = "pos",
            source_type = "invoice",
            source_id = sale.Invoice,
            override_window = overrideWindow,
            lines = new[] { new { source_line_id = sale.Item, requested_qty = 1, return_reason_code = reason } },
        };

        using var expired = await owner.PostAsJsonAsync(EngineRmas, Body(late, "customer_remorse"));
        using var refused = await writer.PostAsJsonAsync(EngineRmas, Body(late, "customer_remorse", overrideWindow: true));
        using var overridden = await owner.PostAsJsonAsync(EngineRmas, Body(late, "customer_remorse", overrideWindow: true));
        using var defect = await writer.PostAsJsonAsync(EngineRmas, Body(late, "defective"));
        using var claim = await writer.PostAsJsonAsync(EngineRmas, Body(late, "warranty_claim"));
        using var wrongItem = await writer.PostAsJsonAsync(EngineRmas, Body(late, "wrong_item_sent"));
        using var outOfWarranty = await owner.PostAsJsonAsync(EngineRmas, Body(ancient, "defective"));
        using var ancientRemorse = await owner.PostAsJsonAsync(EngineRmas, Body(ancient, "customer_remorse", overrideWindow: true));

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "override_window", "rma_engine_window_expired"), (expired.StatusCode, string.Join(",", await expired.ErrorKeysAsync()), await expired.ProblemCodeAsync()));
        Assert.Equal(("override_window", "rma_engine_override_not_allowed"), (string.Join(",", await refused.ErrorKeysAsync()), await refused.ProblemCodeAsync()));
        Assert.Equal((HttpStatusCode.Created, true), (overridden.StatusCode, (await overridden.ReadJsonAsync()).GetProperty("data").GetProperty("window_overridden").GetBoolean()));
        Assert.Equal((HttpStatusCode.Created, false), (defect.StatusCode, (await defect.ReadJsonAsync()).GetProperty("data").GetProperty("window_overridden").GetBoolean()));
        Assert.Equal(HttpStatusCode.Created, claim.StatusCode);
        Assert.Equal(("override_window", "rma_engine_window_expired"), (string.Join(",", await wrongItem.ErrorKeysAsync()), await wrongItem.ProblemCodeAsync()));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "lines.0.return_reason_code", "rma_engine_warranty_expired"), (outOfWarranty.StatusCode, string.Join(",", await outOfWarranty.ErrorKeysAsync()), await outOfWarranty.ProblemCodeAsync()));
        Assert.Equal(HttpStatusCode.Created, ancientRemorse.StatusCode);
    }

    [Fact]
    public async Task Request_CountsWhatTheReturnsModuleAndRejectedReturnsTook()
    {
        var world = await factory.SeedReturnsWorldAsync("EngQuantities");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 5);

        var legacy = await client.RequestRmaAsync(world, sale, 2m, "changed_mind");
        using var tooMuch = await client.PostAsJsonAsync(EngineRmas, new { customer_id = world.Customer, return_channel = "portal", source_type = "invoice", source_id = sale.Invoice, lines = new[] { new { source_line_id = sale.Item, requested_qty = 2, return_reason_code = "customer_remorse" } } });
        var engine = await client.RequestEngineRmaAsync(world, sale, 1m);
        using var legacyTooMuch = await client.PostAsJsonAsync(Root + "/rmas", new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "changed_mind", lines = new[] { new { invoice_item_id = sale.Item, quantity = 1 } } });
        using var rejected = await client.PostAsJsonAsync($"{EngineRmas}/{engine.Id()}/approve", new { rejection_reason = "No" });
        var again = await client.RequestEngineRmaAsync(world, sale, 1m);

        Assert.NotEqual(JsonValueKind.Null, legacy.GetProperty("created_at").ValueKind);
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "lines.0.requested_qty"), (tooMuch.StatusCode, string.Join(",", await tooMuch.ErrorKeysAsync())));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "lines.0.quantity"), (legacyTooMuch.StatusCode, string.Join(",", await legacyTooMuch.ErrorKeysAsync())));
        Assert.Equal("requested", again.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Request_CanReferToASalesOrder()
    {
        var world = await factory.SeedReturnsWorldAsync("EngOrder");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (order, item) = await factory.AddSalesOrderAsync(world, world.Customer, 5, confirmed: true);

        using var created = await client.PostAsJsonAsync(EngineRmas, new { customer_id = world.Customer, return_channel = "ecommerce", source_type = "sales_order", source_id = order, lines = new[] { new { source_line_id = item, requested_qty = 4, return_reason_code = "damaged_in_transit" } } });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        using var tooMuch = await client.PostAsJsonAsync(EngineRmas, new { customer_id = world.Customer, return_channel = "ecommerce", source_type = "sales_order", source_id = order, lines = new[] { new { source_line_id = item, requested_qty = 7, return_reason_code = "damaged_in_transit" } } });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal((order.ToString(), JsonValueKind.Null, "EUR", "CH"), (data.GetProperty("original_sales_order_id").GetString(), data.GetProperty("original_sales_invoice_id").ValueKind, data.GetProperty("currency").GetString(), data.GetProperty("fiscal_country").GetString()));
        Assert.Equal((item.ToString(), 50m), (data.GetProperty("lines")[0].GetProperty("original_order_line_id").GetString(), data.GetProperty("lines")[0].GetProperty("unit_price").AsDecimal()));
        Assert.Equal(["lines.0.requested_qty"], await tooMuch.ErrorKeysAsync());
    }

    [Fact]
    public async Task Request_ChecksLotsAndSerialNumbersAgainstTheStock()
    {
        var world = await factory.SeedReturnsWorldAsync("EngTrace");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var stock = await factory.AddEngineStockItemAsync(world);
        var lot = await factory.AddEngineLotAsync(world, stock, "LOT-1");
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        await factory.AddEngineSerialAsync(world, stock, "SN-OK", world.Customer, today.AddDays(30));
        await factory.AddEngineSerialAsync(world, stock, "SN-OTHER", world.OtherCustomer, today.AddDays(30));
        await factory.AddEngineSerialAsync(world, stock, "SN-EXPIRED", world.Customer, today.AddDays(-1));
        await factory.AddEngineSerialAsync(world, stock, "SN-INVOICE", world.Customer, today.AddDays(30), invoice: Guid.NewGuid());

        async Task<HttpResponseMessage> RequestAsync(string? lotNumber, string? serial, string reason = "defective")
        {
            var sale = await client.SellAsync(world, 5);
            return await client.PostAsJsonAsync(EngineRmas, new
            {
                customer_id = world.Customer,
                return_channel = "portal",
                source_type = "invoice",
                source_id = sale.Invoice,
                lines = new[] { new { source_line_id = sale.Item, requested_qty = 1, return_reason_code = reason, lot_number = lotNumber, serial_number = serial } },
            });
        }

        using var unknownLot = await RequestAsync("NOPE", null);
        using var knownLot = await RequestAsync("LOT-1", null);
        using var unknownSerial = await RequestAsync(null, "SN-NOPE");
        using var foreignSerial = await RequestAsync(null, "SN-OTHER");
        using var foreignInvoice = await RequestAsync(null, "SN-INVOICE");
        using var okSerial = await RequestAsync(null, "SN-OK");
        using var openSerial = await RequestAsync(null, "SN-OK");
        using var expiredSerial = await RequestAsync(null, "SN-EXPIRED");
        using var expiredRemorse = await RequestAsync(null, "SN-EXPIRED", "customer_remorse");

        var lotLine = (await knownLot.ReadJsonAsync()).GetProperty("data").GetProperty("lines")[0];
        var serialLine = (await okSerial.ReadJsonAsync()).GetProperty("data").GetProperty("lines")[0];
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "lines", "rma_engine_lot_unknown"), (unknownLot.StatusCode, string.Join(",", await unknownLot.ErrorKeysAsync()), await unknownLot.ProblemCodeAsync()));
        Assert.Equal((lot.ToString(), "LOT-1"), (lotLine.GetProperty("lot_or_serial_id").GetString(), lotLine.GetProperty("lot_number").GetString()));
        Assert.Equal(("lines", "rma_engine_serial_unknown"), (string.Join(",", await unknownSerial.ErrorKeysAsync()), await unknownSerial.ProblemCodeAsync()));
        Assert.Equal("rma_engine_serial_not_sold", await foreignSerial.ProblemCodeAsync());
        Assert.Equal("rma_engine_serial_not_sold", await foreignInvoice.ProblemCodeAsync());
        Assert.Equal((HttpStatusCode.Created, "SN-OK"), (okSerial.StatusCode, serialLine.GetProperty("serial_number").GetString()));
        Assert.Equal(("lines.0.serial_number", "rma_engine_serial_already_returned"), (string.Join(",", await openSerial.ErrorKeysAsync()), await openSerial.ProblemCodeAsync()));
        Assert.Equal(("lines.0.return_reason_code", "rma_engine_warranty_expired"), (string.Join(",", await expiredSerial.ErrorKeysAsync()), await expiredSerial.ProblemCodeAsync()));
        Assert.Equal(HttpStatusCode.Created, expiredRemorse.StatusCode);

        using var relaxed = await client.PutAsJsonAsync(Policies, new { fiscal_country = "IT", return_window_days = 30, warranty_months = 24, restocking_fee_percent = 0, require_lot_match = false });
        using var looseLot = await RequestAsync("NOPE", null);
        using var looseSerial = await RequestAsync(null, "SN-NOPE");
        var looseLine = (await looseLot.ReadJsonAsync()).GetProperty("data").GetProperty("lines")[0];

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.Created, HttpStatusCode.Created), (relaxed.StatusCode, looseLot.StatusCode, looseSerial.StatusCode));
        Assert.Equal((JsonValueKind.Null, "NOPE"), (looseLine.GetProperty("lot_or_serial_id").ValueKind, looseLine.GetProperty("lot_number").GetString()));
    }
}
