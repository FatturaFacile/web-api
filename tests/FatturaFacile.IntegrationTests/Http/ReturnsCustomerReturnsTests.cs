// <copyright file="ReturnsCustomerReturnsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The customer returns: eligibility, request, approval, receipt, label, fiscal check, credit note and dashboard.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ReturnsCustomerReturnsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string CustomerReturns = Root + "/customer-returns";

    [Fact]
    public async Task Eligibility_PricesTheLinesAndTheFeeFromTheSale()
    {
        var world = await factory.SeedReturnsWorldAsync("RetEligible");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var recent = await client.SellAsync(world, 10);
        var old = await client.SellAsync(world, 45);

        async Task<JsonElement> CheckAsync(object body)
        {
            using var response = await client.PostAsJsonAsync(Root + "/eligibility-check", body);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.ReadJsonAsync()).GetProperty("data").Clone();
        }

        var mind = await CheckAsync(new { contact_id = world.Customer, invoice_id = recent.Invoice, reason_code = "changed_mind", lines = new[] { new { invoice_item_id = recent.Item, quantity = 2 } } });
        var defect = await CheckAsync(new { contact_id = world.Customer, invoice_id = recent.Invoice, reason_code = "defective", lines = new[] { new { invoice_item_id = recent.Item, quantity = 2 } } });
        var late = await CheckAsync(new { contact_id = world.Customer, invoice_id = old.Invoice, reason_code = "changed_mind", lines = new[] { new { invoice_item_id = old.Item, quantity = 2 } } });
        var lateDefect = await CheckAsync(new { contact_id = world.Customer, invoice_id = old.Invoice, reason_code = "defective", lines = new[] { new { invoice_item_id = old.Item, quantity = 1 } } });
        var custom = await CheckAsync(new { contact_id = world.Customer, invoice_id = recent.Invoice, reason_code = "changed_mind", restocking_fee_percent = 20, requested_on = Day(Today.AddDays(-5)), lines = new[] { new { invoice_item_id = recent.Item, quantity = 2 } } });
        var product = await CheckAsync(new { contact_id = world.Customer, invoice_id = recent.Invoice, reason_code = "other", lines = new[] { new { product_id = world.Product, quantity = 1 } } });

        Assert.Equal((true, true, 10, 30, 730), (mind.GetProperty("eligible").GetBoolean(), mind.GetProperty("within_return_window").GetBoolean(), mind.GetProperty("days_since_purchase").GetInt32(), mind.GetProperty("return_window_days").GetInt32(), mind.GetProperty("warranty_window_days").GetInt32()));
        Assert.Equal((180m, 18m, 162m, 10m, true), (mind.GetProperty("gross_return_amount").AsDecimal(), mind.GetProperty("restocking_fee_amount").AsDecimal(), mind.GetProperty("net_refundable_amount").AsDecimal(), mind.GetProperty("restocking_fee_percent").AsDecimal(), mind.GetProperty("restocking_fee_applicable").GetBoolean()));
        Assert.Equal((90m, 22m, 180m), (mind.GetProperty("lines")[0].GetProperty("unit_price").AsDecimal(), mind.GetProperty("lines")[0].GetProperty("tax_rate").AsDecimal(), mind.GetProperty("lines")[0].GetProperty("line_total").AsDecimal()));
        Assert.Equal((false, 0m, 180m, true), (defect.GetProperty("restocking_fee_applicable").GetBoolean(), defect.GetProperty("restocking_fee_amount").AsDecimal(), defect.GetProperty("net_refundable_amount").AsDecimal(), defect.GetProperty("is_defect_reason").GetBoolean()));
        Assert.Equal((false, false, 45), (late.GetProperty("eligible").GetBoolean(), late.GetProperty("within_return_window").GetBoolean(), late.GetProperty("days_since_purchase").GetInt32()));
        Assert.Equal((true, true), (late.GetProperty("within_warranty_window").GetBoolean(), lateDefect.GetProperty("eligible").GetBoolean()));
        Assert.Equal((36m, 144m, 5), (custom.GetProperty("restocking_fee_amount").AsDecimal(), custom.GetProperty("net_refundable_amount").AsDecimal(), custom.GetProperty("days_since_purchase").GetInt32()));
        Assert.Equal((0m, false), (product.GetProperty("gross_return_amount").AsDecimal(), product.GetProperty("restocking_fee_applicable").GetBoolean()));
    }

    [Fact]
    public async Task Eligibility_ReadsADeliveryNoteAndRefusesWhatDoesNotBelong()
    {
        var world = await factory.SeedReturnsWorldAsync("RetEligibleRefuse");
        var (note, item) = await factory.AddDeliveryNoteAsync(world, world.Customer, 3);
        var (otherNote, _) = await factory.AddDeliveryNoteAsync(world, world.OtherCustomer, 3);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 2);
        var lines = new[] { new { delivery_note_item_id = item, quantity = 2 } };

        async Task<HttpResponseMessage> PostAsync(object body) => await client.PostAsJsonAsync(Root + "/eligibility-check", body);

        using var fromNote = await PostAsync(new { contact_id = world.Customer, delivery_note_id = note, reason_code = "wrong_item", lines });
        var noteData = (await fromNote.ReadJsonAsync()).GetProperty("data");
        using var noSource = await PostAsync(new { contact_id = world.Customer, reason_code = "other", lines });
        using var otherCustomerInvoice = await PostAsync(new { contact_id = world.OtherCustomer, invoice_id = sale.Invoice, reason_code = "other", lines = new[] { new { invoice_item_id = sale.Item, quantity = 1 } } });
        using var otherCustomerNote = await PostAsync(new { contact_id = world.Customer, delivery_note_id = otherNote, reason_code = "other", lines });
        using var unknownLine = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", lines = new[] { new { invoice_item_id = Guid.NewGuid(), quantity = 1 } } });
        using var unknownNoteLine = await PostAsync(new { contact_id = world.Customer, delivery_note_id = note, reason_code = "other", lines = new[] { new { delivery_note_item_id = Guid.NewGuid(), quantity = 1 } } });
        using var invalid = await PostAsync(new { });
        using var badLines = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", restocking_fee_percent = 101, lines = new[] { new { quantity = 0 } } });
        using var noLines = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", lines = Array.Empty<object>() });

        // Two of the delivered units at 40 each
        Assert.Equal((HttpStatusCode.OK, 80m, 3), (fromNote.StatusCode, noteData.GetProperty("gross_return_amount").AsDecimal(), noteData.GetProperty("days_since_purchase").GetInt32()));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "invoice_id", "return_source_required"), (noSource.StatusCode, await noSource.ErrorKeyListAsync(), await noSource.ProblemCodeAsync()));
        Assert.Equal(["invoice_id"], await otherCustomerInvoice.ErrorKeysAsync());
        Assert.Equal(["delivery_note_id"], await otherCustomerNote.ErrorKeysAsync());
        Assert.Equal(["lines.0.invoice_item_id"], await unknownLine.ErrorKeysAsync());
        Assert.Equal(["lines.0.delivery_note_item_id"], await unknownNoteLine.ErrorKeysAsync());
        Assert.Equal(["contact_id", "lines", "reason_code"], await invalid.ErrorKeysAsync());
        Assert.Equal(["lines.0.quantity", "restocking_fee_percent"], await badLines.ErrorKeysAsync());
        Assert.Equal(["lines"], await noLines.ErrorKeysAsync());
    }

    [Fact]
    public async Task Return_IsRequestedShownListedAndLabelled()
    {
        var world = await factory.SeedReturnsWorldAsync("RetRequest");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 10);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);

        using var created = await client.PostAsJsonAsync(CustomerReturns, new
        {
            contact_id = world.Customer,
            invoice_id = sale.Invoice,
            warehouse_id = warehouse,
            reason_code = "changed_mind",
            channel = "portal_b2c",
            carrier = "UPS",
            return_tracking_number = "1Z999",
            photo_urls = new[] { "https://photos.test/1.jpg" },
            customer_notes = "Not needed",
            internal_notes = "Check box",
            lines = new[] { new { invoice_item_id = sale.Item, quantity = 2, serial_number = "SN-1", lot_number = "L-1", reason_code = "other", photo_urls = new[] { "https://photos.test/2.jpg" } } },
        });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var id = data.Id();
        var second = await client.RequestReturnAsync(world, sale, "defective");
        using var shown = await client.GetAtAsync($"{CustomerReturns}/{id}");
        using var label = await client.GetAtAsync($"{CustomerReturns}/{id}/label");
        var labelData = (await label.ReadJsonAsync()).GetProperty("data");
        using var secondLabel = await client.GetAtAsync($"{CustomerReturns}/{second.Id()}/label");
        var secondLabelData = (await secondLabel.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);
        Assert.Equal((Rma(1), "requested", "portal_b2c", "UPS", "1Z999"), (data.GetProperty("rma_number").GetString(), data.GetProperty("status").GetString(), data.GetProperty("channel").GetString(), data.GetProperty("carrier").GetString(), data.GetProperty("return_tracking_number").GetString()));
        Assert.StartsWith("RMA-BC-CRMA", data.GetProperty("rma_barcode").GetString(), StringComparison.Ordinal);
        Assert.Equal(("Acme Returns", warehouse.ToString(), sale.Invoice, "changed_mind"), (data.GetProperty("customer_name").GetString(), data.GetProperty("warehouse_id").GetString(), data.GetProperty("invoice_id").GetString(), data.GetProperty("reason_code").GetString()));
        Assert.Equal((180m, 18m, 162m, true, false, 10), (data.GetProperty("gross_return_amount").AsDecimal(), data.GetProperty("restocking_fee_amount").AsDecimal(), data.GetProperty("net_refundable_amount").AsDecimal(), data.GetProperty("within_return_window").GetBoolean(), data.GetProperty("window_overridden").GetBoolean(), data.GetProperty("days_since_purchase").GetInt32()));
        Assert.Equal(("Not needed", "Check box", 1), (data.GetProperty("customer_notes").GetString(), data.GetProperty("internal_notes").GetString(), data.GetProperty("photo_urls").GetArrayLength()));
        var line = data.GetProperty("lines")[0];
        Assert.Equal(("Returned router", 2m, 90m, 22m, "SN-1", "L-1", "other", 0m), (line.GetProperty("description").GetString(), line.GetProperty("quantity").AsDecimal(), line.GetProperty("unit_price").AsDecimal(), line.GetProperty("tax_rate").AsDecimal(), line.GetProperty("serial_number").GetString(), line.GetProperty("lot_number").GetString(), line.GetProperty("reason_code").GetString(), line.GetProperty("quantity_received").AsDecimal()));
        Assert.Equal(world.Product.ToString(), line.GetProperty("product_id").GetString());
        Assert.Equal((Rma(2), "DHL Express Reverse", false), (second.GetProperty("rma_number").GetString(), second.GetProperty("carrier").GetString(), second.GetProperty("restocking_fee_applicable").GetBoolean()));
        Assert.StartsWith("TRK-CRMA-", second.GetProperty("return_tracking_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(("changed_mind", HttpStatusCode.OK), ((await shown.ReadJsonAsync()).GetProperty("data").GetProperty("reason_code").GetString(), shown.StatusCode));
        Assert.Equal((Rma(1), "CODE128", "UPS", "1Z999"), (labelData.GetProperty("rma_number").GetString(), labelData.GetProperty("barcode_format").GetString(), labelData.GetProperty("carrier").GetString(), labelData.GetProperty("tracking_number").GetString()));
        Assert.Equal(data.GetProperty("rma_barcode").GetString(), labelData.GetProperty("rma_barcode").GetString());
        Assert.Equal("DHL Express Reverse", secondLabelData.GetProperty("carrier").GetString());
    }

    [Fact]
    public async Task Return_IsListedWithItsFiltersAndTheReasonInUseIsDeactivated()
    {
        var world = await factory.SeedReturnsWorldAsync("RetList");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 4);
        var first = await client.RequestReturnAsync(world, sale, "changed_mind", new Dictionary<string, object?> { ["channel"] = "portal_b2b" });
        _ = await client.RequestReturnAsync(world, sale, "defective");

        async Task<JsonElement> ListAsync(string query)
        {
            using var response = await client.GetAtAsync(CustomerReturns + query);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.ReadJsonAsync()).Clone();
        }

        var all = await ListAsync(string.Empty);
        var requested = await ListAsync("?status=requested");
        var approved = await ListAsync("?status=approved");
        var channel = await ListAsync("?channel=portal_b2b");
        var search = await ListAsync("?search=0002");
        var sorted = await ListAsync("?sort_by=rma_number&sort_dir=asc");
        using var reasons = await client.GetAtAsync(Root + "/reason-codes");
        var mindReason = (await reasons.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(r => string.Equals(r.GetProperty("code").GetString(), "changed_mind", StringComparison.Ordinal));
        using var removal = await client.DeleteAtAsync($"{Root}/reason-codes/{mindReason.Id()}");
        using var after = await client.GetAtAsync(Root + "/reason-codes");
        var kept = (await after.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(r => string.Equals(r.GetProperty("code").GetString(), "changed_mind", StringComparison.Ordinal));
        using var inactive = await client.PostAsJsonAsync(CustomerReturns, new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "changed_mind", lines = new[] { new { invoice_item_id = sale.Item, quantity = 1 } } });

        Assert.Equal((2, 2, 0, 1, 1), (all.GetProperty("meta").GetProperty("total").GetInt32(), requested.GetProperty("meta").GetProperty("total").GetInt32(), approved.GetProperty("meta").GetProperty("total").GetInt32(), channel.GetProperty("meta").GetProperty("total").GetInt32(), search.GetProperty("meta").GetProperty("total").GetInt32()));
        Assert.Equal(first.Id(), channel.GetProperty("data")[0].Id());
        Assert.Equal([Rma(1), Rma(2)], [.. sorted.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("rma_number").GetString()!)]);
        Assert.Equal(HttpStatusCode.OK, removal.StatusCode);
        Assert.False(kept.GetProperty("is_active").GetBoolean());
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "reason_code", "return_reason_unknown"), (inactive.StatusCode, await inactive.ErrorKeyListAsync(), await inactive.ProblemCodeAsync()));
    }

    [Fact]
    public async Task Return_RefusesWhatIsInvalidOrDoesNotBelongToTheCompany()
    {
        var world = await factory.SeedReturnsWorldAsync("RetRefuse");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 4);
        var line = new[] { new { invoice_item_id = sale.Item, quantity = 1 } };

        async Task<HttpResponseMessage> PostAsync(object body) => await client.PostAsJsonAsync(CustomerReturns, body);

        using var unknownCustomer = await PostAsync(new { contact_id = world.ForeignCustomer, invoice_id = sale.Invoice, reason_code = "other", lines = line });
        using var unknownReason = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "nope", lines = line });
        using var unknownWarehouse = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", warehouse_id = Guid.NewGuid(), lines = line });
        using var unknownOrder = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", sales_order_id = Guid.NewGuid(), lines = line });
        using var noSource = await PostAsync(new { contact_id = world.Customer, reason_code = "other", lines = new[] { new { product_id = world.Product, quantity = 1 } } });
        using var foreignProduct = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", lines = new[] { new { product_id = world.ForeignProduct, quantity = 1 } } });
        using var invalid = await PostAsync(new { });
        using var badFields = await PostAsync(new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", channel = "phone", override_window = "yes", photo_urls = new[] { new string('x', 501) }, restocking_fee_percent = -1, customer_notes = new string('n', 2001), lines = new[] { new { invoice_item_id = sale.Item, quantity = 1, photo_urls = new[] { new string('y', 501) }, description = new string('d', 256) } } });
        using var missing = await client.GetAtAsync($"{CustomerReturns}/{Guid.NewGuid()}");
        using var missingLabel = await client.GetAtAsync($"{CustomerReturns}/{Guid.NewGuid()}/label");

        Assert.Equal(["contact_id"], await unknownCustomer.ErrorKeysAsync());
        Assert.Equal(["reason_code"], await unknownReason.ErrorKeysAsync());
        Assert.Equal(["warehouse_id"], await unknownWarehouse.ErrorKeysAsync());
        Assert.Equal(["sales_order_id"], await unknownOrder.ErrorKeysAsync());
        Assert.Equal(["invoice_id"], await noSource.ErrorKeysAsync());
        Assert.Equal(["lines.0.product_id"], await foreignProduct.ErrorKeysAsync());
        Assert.Equal(["contact_id", "lines", "reason_code"], await invalid.ErrorKeysAsync());
        Assert.Equal(["channel", "customer_notes", "lines.0.description", "lines.0.photo_urls.0", "override_window", "photo_urls.0", "restocking_fee_percent"], await badFields.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.NotFound, "customer_return_not_found", HttpStatusCode.NotFound), (missing.StatusCode, await missing.ProblemCodeAsync(), missingLabel.StatusCode));
    }

    [Fact]
    public async Task Return_AfterItsWindowNeedsAnApproverWhoOverridesIt()
    {
        var world = await factory.SeedReturnsWorldAsync("RetWindow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 60);
        var line = new[] { new { invoice_item_id = sale.Item, quantity = 1 } };

        using var late = await client.PostAsJsonAsync(CustomerReturns, new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "changed_mind", lines = line });
        using var overridden = await client.PostAsJsonAsync(CustomerReturns, new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "changed_mind", override_window = true, lines = line });
        var data = (await overridden.ReadJsonAsync()).GetProperty("data");
        using var defect = await client.PostAsJsonAsync(CustomerReturns, new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "defective", lines = line });

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "requested_on", "return_window_expired"), (late.StatusCode, await late.ErrorKeyListAsync(), await late.ProblemCodeAsync()));
        Assert.Equal((HttpStatusCode.Created, true, false, true), (overridden.StatusCode, data.GetProperty("window_overridden").GetBoolean(), data.GetProperty("within_return_window").GetBoolean(), data.GetProperty("within_warranty_window").GetBoolean()));
        Assert.Equal(HttpStatusCode.Created, defect.StatusCode);
    }

    [Fact]
    public async Task Return_IsApprovedAndReceivedByTheRules()
    {
        var world = await factory.SeedReturnsWorldAsync("RetFlow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 4);
        var created = await client.RequestReturnAsync(world, sale);
        var id = created.Id();
        var lineId = created.GetProperty("lines")[0].Id();

        using var noWarehouse = await client.PostAsJsonAsync($"{CustomerReturns}/{id}/receive", new { });
        using var unknownWarehouse = await client.PostAsJsonAsync($"{CustomerReturns}/{id}/approve", new { warehouse_id = Guid.NewGuid() });
        using var badApprove = await client.PostAsJsonAsync($"{CustomerReturns}/{id}/approve", new { warehouse_id = "x" });
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        using var approved = await client.PostAsJsonAsync($"{CustomerReturns}/{id}/approve", new { warehouse_id = warehouse });
        var approvedData = (await approved.ReadJsonAsync()).GetProperty("data");
        using var approveAgain = await client.PostAsJsonAsync($"{CustomerReturns}/{id}/approve", new { });
        using var tooMuch = await client.PostAsJsonAsync($"{CustomerReturns}/{id}/receive", new { lines = new[] { new { id = lineId, quantity_received = 3 } } });
        using var foreignLine = await client.PostAsJsonAsync($"{CustomerReturns}/{id}/receive", new { lines = new[] { new { id = Guid.NewGuid(), quantity_received = 1 } } });
        using var badLines = await client.PostAsJsonAsync($"{CustomerReturns}/{id}/receive", new { lines = new[] { new { quantity_received = -1 } } });
        using var received = await client.PostAsJsonAsync($"{CustomerReturns}/{id}/receive", new { lines = new[] { new { id = lineId, quantity_received = 1.5 } } });
        var receivedData = (await received.ReadJsonAsync()).GetProperty("data");
        using var receiveAgain = await client.PostAsJsonAsync($"{CustomerReturns}/{id}/receive", new { });
        using var approveReceived = await client.PostAsJsonAsync($"{CustomerReturns}/{id}/approve", new { });
        using var missing = await client.PostAsJsonAsync($"{CustomerReturns}/{Guid.NewGuid()}/approve", new { });

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "warehouse_id"), (noWarehouse.StatusCode, await noWarehouse.ErrorKeyListAsync()));
        Assert.Equal(["warehouse_id"], await unknownWarehouse.ErrorKeysAsync());
        Assert.Equal(["warehouse_id"], await badApprove.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.OK, "approved", warehouse.ToString()), (approved.StatusCode, approvedData.GetProperty("status").GetString(), approvedData.GetProperty("warehouse_id").GetString()));
        Assert.NotEqual(JsonValueKind.Null, approvedData.GetProperty("approved_at").ValueKind);
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "status", "return_status_transition"), (approveAgain.StatusCode, await approveAgain.ErrorKeyListAsync(), await approveAgain.ProblemCodeAsync()));
        Assert.Equal(["lines"], await tooMuch.ErrorKeysAsync());
        Assert.Equal(["lines.0.id"], await foreignLine.ErrorKeysAsync());
        Assert.Equal(["lines.0.id", "lines.0.quantity_received"], await badLines.ErrorKeysAsync());
        Assert.Equal((HttpStatusCode.OK, "received", 1.5m), (received.StatusCode, receivedData.GetProperty("status").GetString(), receivedData.GetProperty("lines")[0].GetProperty("quantity_received").AsDecimal()));
        Assert.NotEqual(JsonValueKind.Null, receivedData.GetProperty("received_at").ValueKind);
        Assert.Equal(["status"], await receiveAgain.ErrorKeysAsync());
        Assert.Equal(["status"], await approveReceived.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Receipt_UsesThePrimaryWarehouseAndReceivesEverythingByDefault()
    {
        var world = await factory.SeedReturnsWorldAsync("RetReceive");
        var primary = await factory.AddWarehouseAsync(world.Tenant, "Main", primary: true);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 4);
        var created = await client.RequestReturnAsync(world, sale);

        using var received = await client.PostAsJsonAsync($"{CustomerReturns}/{created.Id()}/receive", new { });
        var data = (await received.ReadJsonAsync()).GetProperty("data");

        Assert.Equal((HttpStatusCode.OK, primary.ToString(), 2m), (received.StatusCode, data.GetProperty("warehouse_id").GetString(), data.GetProperty("lines")[0].GetProperty("quantity_received").AsDecimal()));
    }

    [Fact]
    public async Task Return_ReadsAndWritesOnlyWithTheModuleAccess()
    {
        var world = await factory.SeedReturnsWorldAsync("RetAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var sale = await owner.SellAsync(world, 4);
        var created = await owner.RequestReturnAsync(world, sale);
        var id = created.Id();
        var one = new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", lines = new[] { new { invoice_item_id = sale.Item, quantity = 1 } } };

        async Task<HttpStatusCode[]> TryAsync(HttpClient client)
        {
            using var summary = await client.GetAtAsync(Root + "/summary");
            using var list = await client.GetAtAsync(CustomerReturns);
            using var show = await client.GetAtAsync($"{CustomerReturns}/{id}");
            using var label = await client.GetAtAsync($"{CustomerReturns}/{id}/label");
            using var eligibility = await client.PostAsJsonAsync(Root + "/eligibility-check", new { contact_id = world.Customer, invoice_id = sale.Invoice, reason_code = "other", one.lines });
            using var check = await client.PostAsJsonAsync(Root + "/credit-note-check", new { customer_return_id = id });
            using var store = await client.PostAsJsonAsync(CustomerReturns, one);
            using var approve = await client.PostAsJsonAsync($"{CustomerReturns}/{id}/approve", new { });
            using var receive = await client.PostAsJsonAsync($"{CustomerReturns}/{id}/receive", new { });
            using var note = await client.PostAsJsonAsync(Root + "/credit-notes", new { customer_return_id = id });
            return [summary.StatusCode, list.StatusCode, show.StatusCode, label.StatusCode, eligibility.StatusCode, check.StatusCode, store.StatusCode, approve.StatusCode, receive.StatusCode, note.StatusCode];
        }

        const HttpStatusCode forbidden = HttpStatusCode.Forbidden;
        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK, forbidden, forbidden, forbidden, forbidden], await TryAsync(reader));
        Assert.Equal(Enumerable.Repeat(forbidden, 10), await TryAsync(denied));
    }

    [Fact]
    public async Task Return_OfAnotherCompanyIsInvisible()
    {
        var world = await factory.SeedReturnsWorldAsync("RetTenantA");
        var other = await factory.SeedReturnsWorldAsync("RetTenantB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var sale = await client.SellAsync(world, 4);
        var created = await client.RequestReturnAsync(world, sale);

        using var show = await foreign.GetAtAsync($"{CustomerReturns}/{created.Id()}");
        using var list = await foreign.GetAtAsync(CustomerReturns);
        using var approve = await foreign.PostAsJsonAsync($"{CustomerReturns}/{created.Id()}/approve", new { });

        Assert.Equal((HttpStatusCode.NotFound, 0, HttpStatusCode.NotFound), (show.StatusCode, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength(), approve.StatusCode));
    }

    [Fact]
    public async Task CreditNote_IsCheckedIssuedAndSettlesTheReturn()
    {
        var world = await factory.SeedReturnsWorldAsync("RetCredit");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 10);
        var created = await client.RequestReturnAsync(world, sale, "defective");
        var id = created.Id();

        using var check = await client.PostAsJsonAsync(Root + "/credit-note-check", new { customer_return_id = id });
        var data = (await check.ReadJsonAsync()).GetProperty("data");
        using var issued = await client.PostAsJsonAsync(Root + "/credit-notes", new { customer_return_id = id, notes = "Defective router" });
        var note = (await issued.ReadJsonAsync()).GetProperty("data");
        using var again = await client.PostAsJsonAsync(Root + "/credit-notes", new { customer_return_id = id });
        using var shown = await client.GetAtAsync($"{CustomerReturns}/{id}");
        var settled = (await shown.ReadJsonAsync()).GetProperty("data");
        using var invoice = await client.GetAtAsync($"/api/v1/invoicing/invoices/{note.GetProperty("credit_note_id").GetString()}");
        var invoiceData = (await invoice.ReadJsonAsync()).GetProperty("data");

        Assert.Equal((HttpStatusCode.OK, "IT", true, false, "TD04", false), (check.StatusCode, data.GetProperty("jurisdiction").GetString(), data.GetProperty("vat_recoverable").GetBoolean(), data.GetProperty("art26_one_year_exceeded").GetBoolean(), data.GetProperty("proposed_document_type").GetString(), data.GetProperty("is_commercial_agreement").GetBoolean()));
        Assert.Equal((180m, 39.6m, 219.6m, 10), (data.GetProperty("totals").GetProperty("net").AsDecimal(), data.GetProperty("totals").GetProperty("vat").AsDecimal(), data.GetProperty("totals").GetProperty("gross").AsDecimal(), data.GetProperty("days_elapsed").GetInt32()));
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null), (data.GetProperty("warning_code").ValueKind, data.GetProperty("proposed_natura").ValueKind));
        Assert.Equal(created.GetProperty("rma_number").GetString(), data.GetProperty("dati_fatture_collegate").GetProperty("rma_number").GetString());
        Assert.Equal((HttpStatusCode.Created, "TD04", 180m, 39.6m, 219.6m), (issued.StatusCode, note.GetProperty("document_type").GetString(), note.GetProperty("total_net").AsDecimal(), note.GetProperty("total_tax").AsDecimal(), note.GetProperty("total_gross").AsDecimal()));
        Assert.Equal(id, note.GetProperty("customer_return_id").GetString());
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "customer_return_id", "return_credit_note_already_issued"), (again.StatusCode, await again.ErrorKeyListAsync(), await again.ProblemCodeAsync()));
        Assert.Equal(("resolved", "credit_note", note.GetProperty("invoice_number").GetString()), (settled.GetProperty("status").GetString(), settled.GetProperty("resolution_type").GetString(), settled.GetProperty("credit_note_reference").GetString()));
        Assert.Equal(("credit_note", sale.Invoice), (invoiceData.GetProperty("invoice_type").GetString(), invoiceData.GetProperty("related_invoice_id").GetString()));
    }

    [Fact]
    public async Task CreditNote_PastTheYearOfACommercialReturnHasNoVat()
    {
        var world = await factory.SeedReturnsWorldAsync("RetCreditOld");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 0, Day(Today.AddDays(-400)));
        var created = await client.RequestReturnAsync(world, sale, "changed_mind", new Dictionary<string, object?> { ["override_window"] = true });
        var id = created.Id();

        using var check = await client.PostAsJsonAsync(Root + "/credit-note-check", new { customer_return_id = id });
        var data = (await check.ReadJsonAsync()).GetProperty("data");
        using var early = await client.PostAsJsonAsync(Root + "/credit-note-check", new { customer_return_id = id, credit_note_date = Day(Today.AddDays(-399)) });
        var earlyData = (await early.ReadJsonAsync()).GetProperty("data");
        using var issued = await client.PostAsJsonAsync(Root + "/credit-notes", new { customer_return_id = id });
        var note = (await issued.ReadJsonAsync()).GetProperty("data");

        Assert.Equal((true, true, false, "N2.2", "IT_ART26_OVER_ONE_YEAR_N2_2"), (data.GetProperty("art26_one_year_exceeded").GetBoolean(), data.GetProperty("is_commercial_agreement").GetBoolean(), data.GetProperty("vat_recoverable").GetBoolean(), data.GetProperty("proposed_natura").GetString(), data.GetProperty("warning_code").GetString()));
        // The restocking fee of the commercial return (18 of 180) lowers the taxable base
        Assert.Equal((0m, 162m, 162m), (data.GetProperty("totals").GetProperty("vat").AsDecimal(), data.GetProperty("totals").GetProperty("net").AsDecimal(), data.GetProperty("totals").GetProperty("gross").AsDecimal()));
        Assert.False(string.IsNullOrWhiteSpace(data.GetProperty("warning_message").GetString()));
        Assert.Equal((false, true), (earlyData.GetProperty("art26_one_year_exceeded").GetBoolean(), earlyData.GetProperty("vat_recoverable").GetBoolean()));
        Assert.Equal((HttpStatusCode.Created, "N2.2", 0m), (issued.StatusCode, note.GetProperty("vat_nature").GetString(), note.GetProperty("total_tax").AsDecimal()));
    }

    [Fact]
    public async Task CreditNote_CanKeepTheVatAndNeedsTheOriginalInvoice()
    {
        var world = await factory.SeedReturnsWorldAsync("RetCreditChoice");
        var (otherNote, otherItem) = await factory.AddDeliveryNoteAsync(world, world.Customer, 2);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var old = await client.SellAsync(world, 0, Day(Today.AddDays(-400)));
        var oldReturn = await client.RequestReturnAsync(world, old, "defective", new Dictionary<string, object?> { ["override_window"] = true });
        using var fromNote = await client.PostAsJsonAsync(CustomerReturns, new { contact_id = world.Customer, delivery_note_id = otherNote, reason_code = "wrong_item", lines = new[] { new { delivery_note_item_id = otherItem, quantity = 1 } } });
        var noteReturn = (await fromNote.ReadJsonAsync()).GetProperty("data");

        using var noInvoice = await client.PostAsJsonAsync(Root + "/credit-note-check", new { customer_return_id = noteReturn.Id() });
        using var noInvoiceIssue = await client.PostAsJsonAsync(Root + "/credit-notes", new { customer_return_id = noteReturn.Id() });
        using var defectCheck = await client.PostAsJsonAsync(Root + "/credit-note-check", new { customer_return_id = oldReturn.Id() });
        var defectData = (await defectCheck.ReadJsonAsync()).GetProperty("data");
        using var forced = await client.PostAsJsonAsync(Root + "/credit-notes", new { customer_return_id = oldReturn.Id(), apply_n2_2 = true, date = Day(Today) });
        var forcedData = (await forced.ReadJsonAsync()).GetProperty("data");
        using var unknown = await client.PostAsJsonAsync(Root + "/credit-note-check", new { customer_return_id = Guid.NewGuid() });
        using var invalid = await client.PostAsJsonAsync(Root + "/credit-notes", new { apply_n2_2 = "maybe", date = "yesterday", notes = new string('n', 2001) });
        using var invalidCheck = await client.PostAsJsonAsync(Root + "/credit-note-check", new { credit_note_date = "soon" });

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "invoice_id", "return_credit_note_original_invoice_required"), (noInvoice.StatusCode, await noInvoice.ErrorKeyListAsync(), await noInvoice.ProblemCodeAsync()));
        Assert.Equal(["invoice_id"], await noInvoiceIssue.ErrorKeysAsync());
        Assert.Equal((false, true, JsonValueKind.Null), (defectData.GetProperty("is_commercial_agreement").GetBoolean(), defectData.GetProperty("vat_recoverable").GetBoolean(), defectData.GetProperty("proposed_natura").ValueKind));
        Assert.Equal((HttpStatusCode.Created, "N2.2", 0m), (forced.StatusCode, forcedData.GetProperty("vat_nature").GetString(), forcedData.GetProperty("total_tax").AsDecimal()));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(["apply_n2_2", "customer_return_id", "date", "notes"], await invalid.ErrorKeysAsync());
        Assert.Equal(["credit_note_date", "customer_return_id"], await invalidCheck.ErrorKeysAsync());
    }

    [Fact]
    public async Task CreditNoteCheck_NotesTheSwissTraceability()
    {
        var world = await factory.SeedReturnsWorldAsync("RetCreditSwiss");
        var invoice = await factory.AddSwissInvoiceAsync(world);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await client.PostAsJsonAsync(CustomerReturns, new { contact_id = world.Customer, invoice_id = invoice, reason_code = "defective", lines = new[] { new { product_id = world.Product, quantity = 1 } } });
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();

        using var check = await client.PostAsJsonAsync(Root + "/credit-note-check", new { customer_return_id = id });
        var data = (await check.ReadJsonAsync()).GetProperty("data");

        Assert.Equal((HttpStatusCode.Created, "CH", "credit_note", "CH_ART41_LIVA_TRACEABILITY"), (created.StatusCode, data.GetProperty("jurisdiction").GetString(), data.GetProperty("proposed_document_type").GetString(), data.GetProperty("warning_code").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(data.GetProperty("warning_message").GetString()));
    }

    [Fact]
    public async Task Summary_CountsTheReturnsOfThePeriod()
    {
        var world = await factory.SeedReturnsWorldAsync("RetSummary");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main", primary: true);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 5);
        var first = await client.RequestReturnAsync(world, sale, "changed_mind");
        var second = await client.RequestReturnAsync(world, sale, "defective");
        _ = await client.PostAsJsonAsync($"{CustomerReturns}/{second.Id()}/approve", new { warehouse_id = warehouse });
        using var credit = await client.PostAsJsonAsync(Root + "/credit-notes", new { customer_return_id = first.Id() });
        _ = await factory.AddPersonAsync(world.Tenant, "Maria", "Rossi");
        _ = await client.RegisterWarrantyAsync(world, "SN-SUM", Today, Today.AddDays(30));

        using var summary = await client.GetAtAsync(Root + "/summary");
        var data = (await summary.ReadJsonAsync()).GetProperty("data");
        using var empty = await client.GetAtAsync(Root + $"/summary?from={Day(Today.AddDays(-400))}&to={Day(Today.AddDays(-390))}");
        var emptyData = (await empty.ReadJsonAsync()).GetProperty("data");
        using var invalid = await client.GetAtAsync(Root + "/summary?from=2026-02-01&to=2026-01-01");
        using var badFormat = await client.GetAtAsync(Root + "/summary?from=yesterday");

        Assert.Equal(HttpStatusCode.Created, credit.StatusCode);
        var totals = data.GetProperty("totals");
        Assert.Equal((2, 1, 162m, 1, 0, 0m), (totals.GetProperty("rma_count").GetInt32(), totals.GetProperty("open_rma_count").GetInt32(), totals.GetProperty("refund_value").AsDecimal(), totals.GetProperty("active_warranties").GetInt32(), totals.GetProperty("open_warranty_claims").GetInt32(), totals.GetProperty("supplier_credit_expected").AsDecimal()));
        Assert.Equal(Day(Today), data.GetProperty("period").GetProperty("to").GetString());
        var reasons = data.GetProperty("by_reason").EnumerateArray().Select(r => (r.GetProperty("reason_code").GetString(), r.GetProperty("rma_count").GetInt32(), r.GetProperty("quantity").AsDecimal())).ToArray();
        Assert.Equal([("changed_mind", 1, 2m), ("defective", 1, 2m)], reasons);
        var product = data.GetProperty("by_product")[0];
        Assert.Equal((world.Product.ToString(), 4m, 3m, 133.33m), (product.GetProperty("product_id").GetString(), product.GetProperty("returned_quantity").AsDecimal(), product.GetProperty("sold_quantity").AsDecimal(), product.GetProperty("return_rate").AsDecimal()));
        Assert.Equal(["0_7", "8_30", "31_60", "over_60"], [.. data.GetProperty("ageing").EnumerateArray().Select(a => a.GetProperty("bucket").GetString()!)]);
        Assert.Equal(1, data.GetProperty("ageing")[0].GetProperty("count").GetInt32());
        Assert.Equal((1, 1, 0), (data.GetProperty("by_status").GetProperty("approved").GetInt32(), data.GetProperty("by_status").GetProperty("resolved").GetInt32(), data.GetProperty("by_status").GetProperty("closed").GetInt32()));
        Assert.Equal((0, 0, 0), (emptyData.GetProperty("totals").GetProperty("rma_count").GetInt32(), emptyData.GetProperty("by_reason").GetArrayLength(), emptyData.GetProperty("by_product").GetArrayLength()));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "to", "from"), (invalid.StatusCode, await invalid.ErrorKeyListAsync(), await badFormat.ErrorKeyListAsync()));
    }

    private static string Rma(int number) => string.Create(CultureInfo.InvariantCulture, $"CRMA-{Today.Year}-{number:0000}");
}
