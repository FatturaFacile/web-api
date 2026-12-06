// <copyright file="ProcurementContractsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementContractsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_ReturnsADraftContract()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrCreate");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(ContractsRoot, Body(supplier));
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.Equal(("C-1", "draft", "EUR", 0m, 80m, false), (data.GetProperty("contract_number").GetString(), data.GetProperty("status").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("total_committed_amount").GetDecimal(), data.GetProperty("alert_threshold_percent").GetDecimal(), data.GetProperty("is_locked").GetBoolean()));
    }

    [Fact]
    public async Task Create_StoresTheAmountsAndTerms()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrAmounts");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(ContractsRoot, new { supplier_id = supplier, contract_number = "C-2", title = "T", contract_type = "blanket", status = "active", starts_at = DateText(0), ends_at = DateText(100), total_committed_amount = 5000, consumed_amount = 10.5, minimum_spend_amount = 1000, alert_threshold_percent = 90, currency = "chf", payment_terms_code = "NET30", incoterms = "EXW" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("active", "CHF", 5000m, 10.5m, 1000m, 90m), (data.GetProperty("status").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("total_committed_amount").GetDecimal(), data.GetProperty("consumed_amount").GetDecimal(), data.GetProperty("minimum_spend_amount").GetDecimal(), data.GetProperty("alert_threshold_percent").GetDecimal()));
    }

    [Fact]
    public async Task Create_RejectsInvalidPayloadsWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrInvalid");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.PostAsJsonAsync(ContractsRoot, new { });
        using var unknownSupplier = await http.PostAsJsonAsync(ContractsRoot, Body(Guid.NewGuid()));
        using var reversed = await http.PostAsJsonAsync(ContractsRoot, new { supplier_id = supplier, contract_number = "C", title = "T", contract_type = "framework", starts_at = DateText(10), ends_at = DateText(1) });
        using var vocabulary = await http.PostAsJsonAsync(ContractsRoot, new { supplier_id = supplier, contract_number = "C", title = "T", contract_type = "other", status = "gone", starts_at = DateText(0), ends_at = DateText(1) });
        using var wrongType = await http.PostAsJsonAsync(ContractsRoot, new { supplier_id = supplier, contract_number = 7, title = "T", contract_type = "framework", starts_at = "31/12/2026", ends_at = DateText(1) });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownSupplier.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, vocabulary.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).GetProperty("errors").TryGetProperty("contract_number", out _));
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_CreatesTheContractOnlyOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "ctr-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(ContractsRoot, Body(supplier), key);
        using var replay = await http.PostIdempotentAsync(ContractsRoot, Body(supplier), key);
        var list = await http.ReadDataAsync(ContractsRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Show_ReturnsTheContractOr404()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrShow");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, "SHOW");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync($"{ContractsRoot}/{contract}");
        using var missing = await http.GetAtAsync($"{ContractsRoot}/{Guid.NewGuid()}");

        Assert.Equal(("SHOW", supplier.ToString()), (data.GetProperty("contract_number").GetString(), data.GetProperty("supplier_id").GetString()));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task List_FiltersSortsByEndDateAndPages()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrList");
        var one = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var two = await factory.AddSupplierAsync(world.Tenant, "SUP-2");
        _ = await factory.AddContractAsync(world.Tenant, one, "LATE", endOffset: 400, configure: c => c.ChangeStatus("active"));
        _ = await factory.AddContractAsync(world.Tenant, one, "SOON", endOffset: 100);
        _ = await factory.AddContractAsync(world.Tenant, two, "OTHER", endOffset: 200);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var all = await http.ReadDataAsync(ContractsRoot);
        var bySupplier = await http.ReadDataAsync($"{ContractsRoot}?supplier_id={two}");
        var byStatus = await http.ReadDataAsync($"{ContractsRoot}?status=active");
        var paged = await http.ReadDataAsync(ContractsRoot + "?per_page=1&page=2");

        Assert.Equal(["SOON", "OTHER", "LATE"], all.EnumerateArray().Select(c => c.GetProperty("contract_number").GetString()));
        Assert.Equal("OTHER", Assert.Single(bySupplier.EnumerateArray()).GetProperty("contract_number").GetString());
        Assert.Equal("LATE", Assert.Single(byStatus.EnumerateArray()).GetProperty("contract_number").GetString());
        Assert.Equal(1, paged.GetArrayLength());
    }

    [Fact]
    public async Task Update_ChangesTheContractThroughPutAndPatch()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrUpdate");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, "UPD");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var put = await http.PutAsJsonAsync($"{ContractsRoot}/{contract}", new { title = "Renamed", total_committed_amount = 900 });
        using var patch = await http.PatchAsJsonAsync($"{ContractsRoot}/{contract}", new { status = "active" });
        using var period = await http.PutAsJsonAsync($"{ContractsRoot}/{contract}", new { ends_at = DateText(-90) });
        using var nullTitle = await http.PutAsJsonAsync($"{ContractsRoot}/{contract}", new { title = (string?)null });
        using var missing = await http.PutAsJsonAsync($"{ContractsRoot}/{Guid.NewGuid()}", new { title = "X" });

        var updated = (await put.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal(("Renamed", 900m), (updated.GetProperty("title").GetString(), updated.GetProperty("total_committed_amount").GetDecimal()));
        Assert.Equal("active", (await patch.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, period.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullTitle.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Update_Delete_AndLineChanges_AreForbiddenForALockedContract()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrLocked");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, "LOCK", configure: c => c.SetLocked(locked: true));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var update = await http.PutAsJsonAsync($"{ContractsRoot}/{contract}", new { title = "X" });
        using var delete = await http.DeleteAsync($"{ContractsRoot}/{contract}");
        using var line = await http.PostAsJsonAsync($"{ContractsRoot}/{contract}/lines", new { description = "X", unit_price = 1, price_valid_from = DateText(0) });

        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, line.StatusCode);
        Assert.True(await factory.ContractExistsAsync(contract));
    }

    [Fact]
    public async Task Delete_RemovesTheContractAndReturnsTheEnvelope()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrDelete");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, "DEL");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var delete = await http.DeleteAsync($"{ContractsRoot}/{contract}");
        using var show = await http.GetAtAsync($"{ContractsRoot}/{contract}");
        using var again = await http.DeleteAsync($"{ContractsRoot}/{contract}");

        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.False(await factory.ContractExistsAsync(contract));
    }

    [Fact]
    public async Task Lines_AddAndListThemInValidityOrder()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrLines");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var catalog = await factory.AddCatalogAsync(world.Tenant, supplier);
        var contract = await factory.AddContractAsync(world.Tenant, supplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{ContractsRoot}/{contract}/lines";

        using var later = await http.PostAsJsonAsync(path, new { description = "Later", unit_price = 2, price_valid_from = DateText(10) });
        using var first = await http.PostAsJsonAsync(path, new { description = "First", unit_price = 1.5, price_valid_from = DateText(0), price_valid_to = DateText(9), supplier_catalog_id = catalog, uom = "BOX", tax_rate = 7.7, committed_quantity = 100 });
        var list = await http.ReadDataAsync(path);

        var data = (await first.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, later.StatusCode);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(("1.5000", "BOX", "7.70", "100.0000", "100.0000"), (data.GetProperty("unit_price").GetString(), data.GetProperty("uom").GetString(), data.GetProperty("tax_rate").GetString(), data.GetProperty("committed_quantity").GetString(), data.GetProperty("remaining_quantity").GetString()));
        Assert.Equal(["First", "Later"], list.EnumerateArray().Select(l => l.GetProperty("description").GetString()));
    }

    [Fact]
    public async Task Lines_RejectInvalidPayloadsAndForeignCatalogEntries()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrLineBad");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var other = await factory.AddSupplierAsync(world.Tenant, "SUP-2");
        var foreign = await factory.AddCatalogAsync(world.Tenant, other, "FOR");
        var contract = await factory.AddContractAsync(world.Tenant, supplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{ContractsRoot}/{contract}/lines";

        using var empty = await http.PostAsJsonAsync(path, new { });
        using var anotherSupplier = await http.PostAsJsonAsync(path, new { description = "X", unit_price = 1, price_valid_from = DateText(0), supplier_catalog_id = foreign });
        using var before = await http.PostAsJsonAsync(path, new { description = "X", unit_price = 1, price_valid_from = DateText(-60) });
        using var after = await http.PostAsJsonAsync(path, new { description = "X", unit_price = 1, price_valid_from = DateText(0), price_valid_to = DateText(400) });
        using var range = await http.PostAsJsonAsync(path, new { description = "X", unit_price = -1, price_valid_from = DateText(0), tax_rate = 101 });
        using var missing = await http.PostAsJsonAsync($"{ContractsRoot}/{Guid.NewGuid()}/lines", new { description = "X", unit_price = 1, price_valid_from = DateText(0) });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, anotherSupplier.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, before.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, after.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, range.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Lines_WithAnIdempotencyKey_AreAddedOnlyOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrLineIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var contract = await factory.AddContractAsync(world.Tenant, supplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "line-" + Guid.NewGuid().ToString("N");
        var body = new { description = "Once", unit_price = 1, price_valid_from = DateText(0) };

        using var first = await http.PostIdempotentAsync($"{ContractsRoot}/{contract}/lines", body, key);
        using var replay = await http.PostIdempotentAsync($"{ContractsRoot}/{contract}/lines", body, key);
        var list = await http.ReadDataAsync($"{ContractsRoot}/{contract}/lines");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Balance_ShowsTheCeilingTheLinesAndNoOrdersYet()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrBalance");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, configure: c => c.SetAmounts(1000m, 0m, null));
        _ = await factory.AddContractLineAsync(world.Tenant, contract, "Bolts", configure: l => l.SetCommittedQuantity(10m));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var balance = await http.ReadDataAsync($"{ContractsRoot}/{contract}/balance");
        using var missing = await http.GetAtAsync($"{ContractsRoot}/{Guid.NewGuid()}/balance");

        Assert.Equal(("1000.00", "0.00", "1000.00"), (balance.GetProperty("ceiling_amount").GetString(), balance.GetProperty("ordered_amount").GetString(), balance.GetProperty("remaining_ceiling").GetString()));
        Assert.Equal("10.0000", Assert.Single(balance.GetProperty("lines").EnumerateArray()).GetProperty("remaining_quantity").GetString());
        Assert.Equal(0, balance.GetProperty("alerts").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task CallOff_CreatesADraftBlanketReleaseOrderThatConsumesTheAgreement()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrCallOff");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, configure: c => c.ChangeStatus("active"));
        var line = await factory.AddContractLineAsync(world.Tenant, contract);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{ContractsRoot}/{contract}/call-offs", new { expected_delivery_date = DateText(20), lines = new[] { new { supplier_contract_line_id = line, quantity_ordered = 5 } } });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var (consumed, released) = await factory.ContractUsageAsync(contract, line);
        var order = await http.ReadDataAsync($"{OrdersRoot}/{data.Id()}");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Matches(@"^PO-\d{4}-\d{4}$", data.GetProperty("order_number").GetString());
        Assert.Equal(("blanket_release", "draft", supplier.ToString(), contract.ToString(), 50m), (data.GetProperty("order_type").GetString(), data.GetProperty("status").GetString(), data.GetProperty("supplier_id").GetString(), data.GetProperty("supplier_contract_id").GetString(), data.GetProperty("net_amount").GetDecimal()));
        Assert.Equal((50m, 5m), (consumed, released));
        Assert.Equal(("blanket_release", "draft", contract.ToString(), "50.00"), (order.GetProperty("order_type").GetString(), order.GetProperty("status").GetString(), order.GetProperty("supplier_contract_id").GetString(), order.GetProperty("net_amount").GetString()));
        Assert.Equal(line.ToString(), Assert.Single(order.GetProperty("lines").EnumerateArray()).GetProperty("supplier_contract_line_id").GetString());
    }

    [Fact]
    public async Task Balance_IncludesTheCallOffOrderUntilItIsCancelled()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrCallOffBalance");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, configure: c => c.ChangeStatus("active"));
        var line = await factory.AddContractLineAsync(world.Tenant, contract, configure: l => l.SetCommittedQuantity(10m));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var callOff = await http.PostAsJsonAsync($"{ContractsRoot}/{contract}/call-offs", new { expected_delivery_date = DateText(20), lines = new[] { new { supplier_contract_line_id = line, quantity_ordered = 5 } } });
        var orderId = (await callOff.ReadJsonAsync()).GetProperty("data").Id();

        var ordered = await http.ReadDataAsync($"{ContractsRoot}/{contract}/balance");
        using var cancel = await http.PostAsJsonAsync($"{OrdersRoot}/{orderId}/cancel", new { reason = "Changed plans" });
        var cancelled = await http.ReadDataAsync($"{ContractsRoot}/{contract}/balance");
        var usage = await factory.ContractUsageAsync(contract, line);

        Assert.Equal("50.00", ordered.GetProperty("ordered_amount").GetString());
        Assert.Equal("50.00", Assert.Single(ordered.GetProperty("lines").EnumerateArray()).GetProperty("ordered_amount").GetString());
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        Assert.Equal("0.00", cancelled.GetProperty("ordered_amount").GetString());
        Assert.Equal("0.00", Assert.Single(cancelled.GetProperty("lines").EnumerateArray()).GetProperty("ordered_amount").GetString());
        Assert.Equal((0m, 0m), usage);
    }

    [Fact]
    public async Task CallOff_BrokenRulesAreRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrCallOffBad");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var draft = await factory.AddContractAsync(world.Tenant, supplier, "DRAFT");
        var active = await factory.AddContractAsync(world.Tenant, supplier, "ACTIVE", configure: c => c.ChangeStatus("active"));
        var limited = await factory.AddContractLineAsync(world.Tenant, active, "Limited", configure: l => l.SetCommittedQuantity(5m));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draftLine = await factory.AddContractLineAsync(world.Tenant, draft);

        using var notActive = await http.PostAsJsonAsync($"{ContractsRoot}/{draft}/call-offs", new { expected_delivery_date = DateText(20), lines = new[] { new { supplier_contract_line_id = draftLine, quantity_ordered = 1 } } });
        using var tooMuch = await http.PostAsJsonAsync($"{ContractsRoot}/{active}/call-offs", new { expected_delivery_date = DateText(20), lines = new[] { new { supplier_contract_line_id = limited, quantity_ordered = 6 } } });
        using var foreignLine = await http.PostAsJsonAsync($"{ContractsRoot}/{active}/call-offs", new { expected_delivery_date = DateText(20), lines = new[] { new { supplier_contract_line_id = draftLine, quantity_ordered = 1 } } });
        using var empty = await http.PostAsJsonAsync($"{ContractsRoot}/{active}/call-offs", new { });
        using var noLines = await http.PostAsJsonAsync($"{ContractsRoot}/{active}/call-offs", new { expected_delivery_date = DateText(20), lines = Array.Empty<object>() });
        using var wrongType = await http.PostAsJsonAsync($"{ContractsRoot}/{active}/call-offs", new { expected_delivery_date = DateText(20), lines = new[] { new { supplier_contract_line_id = "x", quantity_ordered = "many" } } });
        using var missing = await http.PostAsJsonAsync($"{ContractsRoot}/{Guid.NewGuid()}/call-offs", new { expected_delivery_date = DateText(20), lines = new[] { new { supplier_contract_line_id = limited, quantity_ordered = 1 } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notActive.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignLine.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noLines.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.True((await tooMuch.ReadJsonAsync()).GetProperty("errors").TryGetProperty("lines.0.supplier_contract_line_id", out _));
        Assert.True((await wrongType.ReadJsonAsync()).GetProperty("errors").TryGetProperty("lines.0.quantity_ordered", out _));
    }

    [Fact]
    public async Task Anonymous_DeniedAndReadOnlyUsers_AreRejected()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrAccess");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var contract = await factory.AddContractAsync(world.Tenant, supplier);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var line = new { description = "X", unit_price = 1, price_valid_from = DateText(0) };

        using var anonymousList = await anonymous.GetAtAsync(ContractsRoot);
        using var deniedList = await denied.GetAtAsync(ContractsRoot);
        using var deniedBalance = await denied.GetAtAsync($"{ContractsRoot}/{contract}/balance");
        using var deniedCreate = await denied.PostAsJsonAsync(ContractsRoot, Body(supplier));
        using var readerList = await reader.GetAtAsync(ContractsRoot);
        using var readerShow = await reader.GetAtAsync($"{ContractsRoot}/{contract}");
        using var readerLines = await reader.GetAtAsync($"{ContractsRoot}/{contract}/lines");
        using var readerBalance = await reader.GetAtAsync($"{ContractsRoot}/{contract}/balance");
        using var readerCreate = await reader.PostAsJsonAsync(ContractsRoot, Body(supplier));
        using var readerUpdate = await reader.PutAsJsonAsync($"{ContractsRoot}/{contract}", new { title = "X" });
        using var readerDelete = await reader.DeleteAsync($"{ContractsRoot}/{contract}");
        using var readerLine = await reader.PostAsJsonAsync($"{ContractsRoot}/{contract}/lines", line);
        using var readerCallOff = await reader.PostAsJsonAsync($"{ContractsRoot}/{contract}/call-offs", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedBalance.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedCreate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerLines.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerBalance.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerLine.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCallOff.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var create = await client.PostAsJsonAsync(ContractsRoot, new { });
        using var update = await client.PutAsJsonAsync($"{ContractsRoot}/{id}", new { });
        using var patch = await client.PatchAsJsonAsync($"{ContractsRoot}/{id}", new { });
        using var delete = await client.DeleteAsync($"{ContractsRoot}/{id}");
        using var line = await client.PostAsJsonAsync($"{ContractsRoot}/{id}/lines", new { });
        using var callOff = await client.PostAsJsonAsync($"{ContractsRoot}/{id}/call-offs", new { });

        Assert.Equal(419, (int)create.StatusCode);
        Assert.Equal(419, (int)update.StatusCode);
        Assert.Equal(419, (int)patch.StatusCode);
        Assert.Equal(419, (int)delete.StatusCode);
        Assert.Equal(419, (int)line.StatusCode);
        Assert.Equal(419, (int)callOff.StatusCode);
    }

    [Fact]
    public async Task DataOfAnotherTenant_IsInvisible()
    {
        var world = await factory.SeedProcurementWorldAsync("CtrTenancy");
        var foreignWorld = await factory.SeedProcurementWorldAsync("CtrForeign");
        var foreignSupplier = await factory.AddSupplierAsync(foreignWorld.Tenant, "FOR-1");
        var foreignContract = await factory.AddContractAsync(foreignWorld.Tenant, foreignSupplier, "FOR", configure: c => c.ChangeStatus("active"));
        var foreignLine = await factory.AddContractLineAsync(foreignWorld.Tenant, foreignContract);
        var ownSupplier = await factory.AddSupplierAsync(world.Tenant, "OWN-1");
        _ = await factory.AddContractAsync(world.Tenant, ownSupplier, "OWN");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var show = await http.GetAtAsync($"{ContractsRoot}/{foreignContract}");
        using var update = await http.PutAsJsonAsync($"{ContractsRoot}/{foreignContract}", new { title = "X" });
        using var delete = await http.DeleteAsync($"{ContractsRoot}/{foreignContract}");
        using var balance = await http.GetAtAsync($"{ContractsRoot}/{foreignContract}/balance");
        using var lines = await http.GetAtAsync($"{ContractsRoot}/{foreignContract}/lines");
        using var addLine = await http.PostAsJsonAsync($"{ContractsRoot}/{foreignContract}/lines", new { description = "X", unit_price = 1, price_valid_from = DateText(0) });
        using var callOff = await http.PostAsJsonAsync($"{ContractsRoot}/{foreignContract}/call-offs", new { expected_delivery_date = DateText(20), lines = new[] { new { supplier_contract_line_id = foreignLine, quantity_ordered = 1 } } });
        using var foreignSupplierCreate = await http.PostAsJsonAsync(ContractsRoot, Body(foreignSupplier, "X"));
        var own = await http.ReadDataAsync(ContractsRoot);

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, balance.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, lines.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, addLine.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, callOff.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignSupplierCreate.StatusCode);
        Assert.Equal(1, own.GetArrayLength());
        Assert.True(await factory.ContractExistsAsync(foreignContract));
    }

    private static object Body(Guid supplier, string number = "C-1") => new
    {
        supplier_id = supplier,
        contract_number = number,
        title = "Master agreement",
        contract_type = "framework",
        starts_at = DateText(-30),
        ends_at = DateText(300),
    };
}
