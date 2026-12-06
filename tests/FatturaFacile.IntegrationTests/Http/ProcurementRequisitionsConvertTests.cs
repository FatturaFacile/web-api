// <copyright file="ProcurementRequisitionsConvertTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementRequisitionsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

#pragma warning disable IDE0042 // The named tuple members read better than a deconstruction here.

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementRequisitionsConvertTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Convert = V1 + "/convert";

    [Fact]
    public async Task ConvertToOrder_CreatesADraftOrderAndTracksThePartialQuantity()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqConvertPo");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var requisition = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved, new RequisitionSeed { LineCount = 2 });
        var lines = await factory.RequisitionLineIdsAsync(requisition);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Convert, ConvertBody("po", supplier, (lines[0], 4m)));
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("po", data.GetProperty("target_type").GetString());
        var order = Assert.Single(await factory.OrdersOfRequisitionAsync(requisition));
        Assert.Equal((order.Id.ToString(), order.Number), (data.GetProperty("target_document_id").GetString(), data.GetProperty("target_document_number").GetString()));
        Assert.Equal(("draft", 1), (order.Status, order.Lines));
        Assert.True(order.Total > 0m);
        var link = Assert.Single(data.GetProperty("links").EnumerateArray());
        Assert.Equal(("po_mod_046", lines[0].ToString(), 4m), (link.GetProperty("target_document_type").GetString(), link.GetProperty("purchase_requisition_line_id").GetString(), link.GetProperty("converted_quantity").AsDecimal()));
        var touched = Assert.Single(data.GetProperty("requisitions").EnumerateArray());
        Assert.Equal(("partially_converted", requisition.ToString()), (touched.GetProperty("status").GetString(), touched.Id()));
        var rows = await factory.RequisitionLinesAsync(requisition);
        Assert.Equal((4m, 4m, "partially_converted"), (rows[0].Converted, rows[0].Ordered, rows[0].Status));
        Assert.Equal((0m, "unconverted"), (rows[1].Converted, rows[1].Status));
        var state = await factory.RequisitionStateAsync(requisition);
        Assert.Equal(("partially_converted", true, null), (state.Status, state.IsLocked, state.ConvertedAt));
    }

    [Fact]
    public async Task ConvertToOrder_TheRemainingQuantityCompletesTheRequisition()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqConvertFull");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var requisition = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved, new RequisitionSeed { LineCount = 2 });
        var lines = await factory.RequisitionLineIdsAsync(requisition);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await http.PostAsJsonAsync(Convert, ConvertBody("po", supplier, (lines[0], 10m)));
        using var second = await http.PostAsJsonAsync(Convert, ConvertBody("po", supplier, (lines[1], 10m)));
        using var exhausted = await http.PostAsJsonAsync(Convert, ConvertBody("po", supplier, (lines[1], 1m)));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        var touched = (await second.ReadJsonAsync()).GetProperty("data").GetProperty("requisitions")[0];
        Assert.Equal("converted", touched.GetProperty("status").GetString());
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, touched.GetProperty("converted_at").ValueKind);
        var state = await factory.RequisitionStateAsync(requisition);
        Assert.Equal(("converted", true), (state.Status, state.ConvertedAt is not null));
        Assert.Equal(2, (await factory.OrdersOfRequisitionAsync(requisition)).Length);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, exhausted.StatusCode);
    }

    [Fact]
    public async Task ConvertToRfq_CreatesADraftRfqWithItsInvitationsAndLocksTheQuantity()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqConvertRfq");
        var first = await factory.AddSupplierAsync(world.Tenant, "SUP-1", "Alpha");
        var second = await factory.AddSupplierAsync(world.Tenant, "SUP-2", "Beta");
        var requisition = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        var line = (await factory.RequisitionLineIdsAsync(requisition))[0];
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Convert, new
        {
            target_type = "rfq",
            supplier_ids = new[] { first, second },
            title = "Chairs RFQ",
            submission_deadline = "2030-01-15",
            expected_delivery_date = "2030-02-01",
            notes = "Urgent",
            items = new[] { new { requisition_line_id = line, quantity = 6 } },
        });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var rfq = Assert.Single(await factory.RfqsOfTenantAsync(world.Tenant));
        Assert.StartsWith("RFQ-", rfq.Number, StringComparison.Ordinal);
        Assert.Equal(("draft", 1, 2), (rfq.Status, rfq.Lines, rfq.Invitations));
        Assert.Equal(("rfq", rfq.Number), (data.GetProperty("target_type").GetString(), data.GetProperty("target_document_number").GetString()));
        Assert.Equal("rfq_mod_045", data.GetProperty("links")[0].GetProperty("target_document_type").GetString());
        var row = Assert.Single(await factory.RequisitionLinesAsync(requisition));
        Assert.Equal((6m, 0m, 6m), (row.Converted, row.Ordered, row.Quoted));
        Assert.Equal(0, await factory.OrderCountAsync(world.Tenant));
        Assert.Equal("partially_converted", (await factory.RequisitionStateAsync(requisition)).Status);
    }

    [Fact]
    public async Task ConvertToRfq_WithoutSuppliers_InvitesTheFirstActiveSupplierOrFails()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqConvertRfqDefault");
        var requisition = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        var line = (await factory.RequisitionLineIdsAsync(requisition))[0];
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var noSupplier = await http.PostAsJsonAsync(Convert, ConvertBody("rfq", null, (line, 1m)));
        _ = await factory.AddSupplierAsync(world.Tenant, "SUP-1", "Zeta");
        _ = await factory.AddSupplierAsync(world.Tenant, "SUP-2", "Alpha");
        using var invited = await http.PostAsJsonAsync(Convert, ConvertBody("rfq", null, (line, 1m)));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noSupplier.StatusCode);
        Assert.Equal(["supplier_ids"], await noSupplier.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.Created, invited.StatusCode);
        Assert.Equal(1, Assert.Single(await factory.RfqsOfTenantAsync(world.Tenant)).Invitations);
    }

    [Fact]
    public async Task ConvertToOrder_ConsolidatesMatchingLinesWhenAsked()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqConsolidate");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var merged = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved, new RequisitionSeed { LineCount = 2 });
        var separate = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved, new RequisitionSeed { LineCount = 2 });
        var mergedLines = await factory.RequisitionLineIdsAsync(merged);
        var separateLines = await factory.RequisitionLineIdsAsync(separate);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var consolidated = await http.PostAsJsonAsync(Convert, new { target_type = "po", supplier_id = supplier, consolidate_matching_items = true, items = mergedLines.Select(l => new { requisition_line_id = l, quantity = 5 }).ToArray() });
        using var plain = await http.PostAsJsonAsync(Convert, new { target_type = "po", supplier_id = supplier, items = separateLines.Select(l => new { requisition_line_id = l, quantity = 5 }).ToArray() });

        Assert.Equal(HttpStatusCode.Created, consolidated.StatusCode);
        Assert.Equal(HttpStatusCode.Created, plain.StatusCode);
        Assert.Equal(1, Assert.Single(await factory.OrdersOfRequisitionAsync(merged)).Lines);
        Assert.Equal(2, Assert.Single(await factory.OrdersOfRequisitionAsync(separate)).Lines);
        Assert.Equal(2, (await consolidated.ReadJsonAsync()).GetProperty("data").GetProperty("links").GetArrayLength());
        Assert.Equal(2, await factory.LinkCountAsync(merged));
    }

    [Fact]
    public async Task ConvertToOrder_CanMergeSeveralRequisitionsIntoOneOrder()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqConvertMany");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var one = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        var two = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.PartiallyConverted);
        var lineOne = (await factory.RequisitionLineIdsAsync(one))[0];
        var lineTwo = (await factory.RequisitionLineIdsAsync(two))[0];
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Convert, ConvertBody("po", supplier, (lineOne, 10m), (lineTwo, 3m)));
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(2, data.GetProperty("requisitions").GetArrayLength());
        Assert.Empty(await factory.OrdersOfRequisitionAsync(one));
        Assert.Equal(1, await factory.OrderCountAsync(world.Tenant));
        Assert.Equal((1, 1), (await factory.LinkCountAsync(one), await factory.LinkCountAsync(two)));
        Assert.Equal("converted", (await factory.RequisitionStateAsync(one)).Status);
        Assert.Equal("partially_converted", (await factory.RequisitionStateAsync(two)).Status);
    }

    [Fact]
    public async Task Convert_RefusesWhatCannotBeConverted()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqConvertRules");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var approved = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        var draft = await factory.AddRequisitionAsync(world.Tenant);
        var chf = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved, new RequisitionSeed { Currency = "CHF" });
        var approvedLine = (await factory.RequisitionLineIdsAsync(approved))[0];
        var draftLine = (await factory.RequisitionLineIdsAsync(draft))[0];
        var chfLine = (await factory.RequisitionLineIdsAsync(chf))[0];
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var tooMuch = await http.PostAsJsonAsync(Convert, ConvertBody("po", supplier, (approvedLine, 11m)));
        using var notApproved = await http.PostAsJsonAsync(Convert, ConvertBody("po", supplier, (draftLine, 1m)));
        using var mixed = await http.PostAsJsonAsync(Convert, ConvertBody("po", supplier, (approvedLine, 1m), (chfLine, 1m)));
        using var unknownLine = await http.PostAsJsonAsync(Convert, ConvertBody("po", supplier, (Guid.NewGuid(), 1m)));

        Assert.All([tooMuch, notApproved, mixed, unknownLine], response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal(["items.0.quantity"], await tooMuch.ErrorKeysAsync());
        Assert.Equal(["items.0.requisition_line_id"], await notApproved.ErrorKeysAsync());
        Assert.Equal(["items"], await mixed.ErrorKeysAsync());
        Assert.Equal(["items"], await unknownLine.ErrorKeysAsync());
        Assert.Equal(0, await factory.OrderCountAsync(world.Tenant));
        Assert.Equal(0m, (await factory.RequisitionLinesAsync(approved))[0].Converted);
    }

    [Fact]
    public async Task Convert_ValidatesTheRequestShape()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqConvertShape");
        var requisition = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        var line = (await factory.RequisitionLineIdsAsync(requisition))[0];
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.PostAsJsonAsync(Convert, new { });
        using var badTarget = await http.PostAsJsonAsync(Convert, ConvertBody("PO", null, (line, 1m)));
        using var noSupplier = await http.PostAsJsonAsync(Convert, ConvertBody("po", null, (line, 1m)));
        using var noItems = await http.PostAsJsonAsync(Convert, new { target_type = "rfq", items = Array.Empty<object>() });
        using var duplicate = await http.PostAsJsonAsync(Convert, ConvertBody("rfq", null, (line, 1m), (line, 2m)));
        using var badQuantity = await http.PostAsJsonAsync(Convert, new { target_type = "rfq", items = new[] { new { requisition_line_id = line, quantity = 0 } } });
        using var missingQuantity = await http.PostAsJsonAsync(Convert, new { target_type = "rfq", items = new[] { new { requisition_line_id = line } } });
        using var badTypes = await http.PostAsJsonAsync(Convert, new { target_type = "rfq", items = new[] { new { requisition_line_id = "nope", quantity = "many" } } });

        Assert.All([empty, badTarget, noSupplier, noItems, duplicate, badQuantity, missingQuantity, badTypes], response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal(["items", "target_type"], await empty.ErrorKeysAsync());
        Assert.Equal(["target_type"], await badTarget.ErrorKeysAsync());
        Assert.Equal(["supplier_id"], await noSupplier.ErrorKeysAsync());
        Assert.Equal(["items"], await noItems.ErrorKeysAsync());
        Assert.Equal(["items.1.requisition_line_id"], await duplicate.ErrorKeysAsync());
        Assert.Equal(["items.0.quantity"], await badQuantity.ErrorKeysAsync());
        Assert.Equal(["items.0.quantity"], await missingQuantity.ErrorKeysAsync());
        Assert.Contains("items.0.requisition_line_id", await badTypes.ErrorKeysAsync());
    }

    [Fact]
    public async Task ConvertToOrder_RefusesUnknownAndForeignSuppliers()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqConvertSupplier");
        var foreignWorld = await factory.SeedProcurementWorldAsync("ReqConvertSupplierOther");
        var foreignSupplier = await factory.AddSupplierAsync(foreignWorld.Tenant, "FOR-1");
        var requisition = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        var line = (await factory.RequisitionLineIdsAsync(requisition))[0];
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await http.PostAsJsonAsync(Convert, ConvertBody("po", Guid.NewGuid(), (line, 1m)));
        using var foreign = await http.PostAsJsonAsync(Convert, ConvertBody("po", foreignSupplier, (line, 1m)));
        using var foreignInvited = await http.PostAsJsonAsync(Convert, new { target_type = "rfq", supplier_ids = new[] { foreignSupplier }, items = new[] { new { requisition_line_id = line, quantity = 1 } } });

        Assert.Equal(["supplier_id"], await unknown.ErrorKeysAsync());
        Assert.Equal(["supplier_id"], await foreign.ErrorKeysAsync());
        Assert.Equal(["supplier_ids.0"], await foreignInvited.ErrorKeysAsync());
        Assert.Equal(0, await factory.OrderCountAsync(world.Tenant));
        Assert.Empty(await factory.RfqsOfTenantAsync(world.Tenant));
    }

    [Fact]
    public async Task Convert_CannotTouchTheLinesOfAnotherTenant()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqConvertTenancy");
        var foreignWorld = await factory.SeedProcurementWorldAsync("ReqConvertTenancyOther");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var foreign = await factory.AddRequisitionAsync(foreignWorld.Tenant, RequisitionStatuses.Approved);
        var foreignLine = (await factory.RequisitionLineIdsAsync(foreign))[0];
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Convert, ConvertBody("po", supplier, (foreignLine, 1m)));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["items"], await response.ErrorKeysAsync());
        Assert.Equal(0m, (await factory.RequisitionLinesAsync(foreign))[0].Converted);
        Assert.Equal(0, await factory.OrderCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Convert_NeedsAProcurementRole()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqConvertRole");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var requisition = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        var line = (await factory.RequisitionLineIdsAsync(requisition))[0];
        var (_, memberEmail) = await factory.AddRoleUserAsync(world.Tenant, TenantRoles.Member);
        var (_, adminEmail) = await factory.AddRoleUserAsync(world.Tenant, TenantRoles.Admin);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var admin = await factory.CreateBearerClientAsync(adminEmail);

        using var asMember = await member.PostAsJsonAsync(Convert, ConvertBody("po", supplier, (line, 1m)));
        using var asReader = await reader.PostAsJsonAsync(Convert, ConvertBody("po", supplier, (line, 1m)));
        using var asAdmin = await admin.PostAsJsonAsync(Convert, ConvertBody("po", supplier, (line, 1m)));

        Assert.Equal(HttpStatusCode.Forbidden, asMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asReader.StatusCode);
        Assert.Equal(HttpStatusCode.Created, asAdmin.StatusCode);
        Assert.Equal(1, await factory.OrderCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Convert_WithAnIdempotencyKey_ReplaysTheFirstConversion()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqConvertIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var requisition = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        var line = (await factory.RequisitionLineIdsAsync(requisition))[0];
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(Convert, ConvertBody("po", supplier, (line, 2m)), key);
        using var second = await http.PostIdempotentAsync(Convert, ConvertBody("po", supplier, (line, 2m)), key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(
            (await first.ReadJsonAsync()).GetProperty("data").GetProperty("target_document_id").GetString(),
            (await second.ReadJsonAsync()).GetProperty("data").GetProperty("target_document_id").GetString());
        Assert.Equal(1, await factory.OrderCountAsync(world.Tenant));
        Assert.Equal(2m, (await factory.RequisitionLinesAsync(requisition))[0].Converted);
    }
}
