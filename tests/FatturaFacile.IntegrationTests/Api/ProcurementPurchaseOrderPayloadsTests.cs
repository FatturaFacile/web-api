// <copyright file="ProcurementPurchaseOrderPayloadsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FluentValidation;

#pragma warning disable MA0136 // Raw JSON literals read better on several lines.

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementPurchaseOrderPayloadsTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Create_ReadsEveryHeaderField()
    {
        var ids = Enumerable.Range(0, 7).Select(_ => Guid.NewGuid()).ToArray();
        var body = Json($$"""
            {
              "supplier_id": "{{ids[0]}}", "po_number": "PO-1", "order_date": "2026-12-01", "expected_delivery_date": "2026-12-20",
              "order_type": "standard", "currency": "chf", "exchange_rate": "1.25", "exchange_rate_date": "2026-11-30",
              "exchange_rate_source": "manual", "supplier_contract_id": "{{ids[1]}}", "purchase_requisition_id": "{{ids[2]}}",
              "project_id": "{{ids[3]}}", "cost_center_id": "{{ids[4]}}", "department_id": "{{ids[5]}}", "branch_id": "{{ids[6]}}",
              "payment_terms_code": " NET30 ", "incoterms": "EXW", "notes": "Rush", "lines": []
            }
            """);

        var command = await PurchaseOrderPayload.Parse(body).EnsureCreateAsync(new PassThrough<CreateProcurementOrderCommand>(), CancellationToken.None);

        var input = command.Input;
        Assert.Equal((ids[0], "PO-1", new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 20), "standard", "chf"), (input.SupplierId.Value, input.PoNumber.Value, input.OrderDate.Value, input.ExpectedDeliveryDate.Value, input.OrderType.Value, input.Currency.Value));
        Assert.Equal((1.25m, new DateOnly(2026, 11, 30), "manual", ids[1], ids[2]), (input.ExchangeRate.Value, input.ExchangeRateDate.Value, input.ExchangeRateSource.Value, input.SupplierContractId.Value, input.PurchaseRequisitionId.Value));
        Assert.Equal((ids[3], ids[4], ids[5], ids[6]), (input.ProjectId.Value, input.CostCenterId.Value, input.DepartmentId.Value, input.BranchId.Value));
        Assert.Equal(("NET30", "EXW", "Rush"), (input.PaymentTermsCode.Value, input.Incoterms.Value, input.Notes.Value));
        Assert.Empty(input.Lines.Value!);
    }

    [Fact]
    public async Task Update_CarriesTheRouteIdentifierAndTheSameInput()
    {
        var supplier = Guid.NewGuid();

        var command = await PurchaseOrderPayload.Parse(Json($$"""{ "supplier_id": "{{supplier}}", "notes": "N" }""")).EnsureUpdateAsync(Route, new PassThrough<UpdateProcurementOrderCommand>(), CancellationToken.None);

        Assert.Equal((Route, supplier, "N"), (command.Id, command.Input.SupplierId.Value, command.Input.Notes.Value));
    }

    [Fact]
    public async Task Create_ReadsEveryLineFieldAndKeepsTheOrderOfTheLines()
    {
        var catalog = Guid.NewGuid();
        var contractLine = Guid.NewGuid();
        var body = Json($$"""
            {
              "lines": [
                {
                  "description": " Bolts ", "quantity_ordered": 5, "unit_price": "1.5", "uom": "BOX", "tax_rate": 7.7,
                  "supplier_catalog_id": "{{catalog}}", "supplier_contract_line_id": "{{contractLine}}", "base_uom": "PCE",
                  "uom_conversion_factor": 12, "discount_cascade": [10, "5"], "unit_weight": 0.25, "expected_delivery_date": "2026-12-22"
                },
                { "quantity_ordered": "2.5" }
              ]
            }
            """);

        var command = await PurchaseOrderPayload.Parse(body).EnsureCreateAsync(new PassThrough<CreateProcurementOrderCommand>(), CancellationToken.None);

        var lines = command.Input.Lines.Value!;
        Assert.Equal(2, lines.Count);
        Assert.Equal(("Bolts", 5m, 1.5m, "BOX", 7.7m, catalog, contractLine), (lines[0].Description, lines[0].QuantityOrdered, lines[0].UnitPrice, lines[0].Uom, lines[0].TaxRate, lines[0].SupplierCatalogId, lines[0].SupplierContractLineId));
        Assert.Equal(("PCE", 12m, 0.25m, new DateOnly(2026, 12, 22)), (lines[0].BaseUom, lines[0].UomConversionFactor, lines[0].UnitWeight, lines[0].ExpectedDeliveryDate));
        Assert.Equal([10m, 5m], lines[0].DiscountCascade);
        Assert.Equal((2.5m, null, null, null), (lines[1].QuantityOrdered, lines[1].Description, lines[1].UnitPrice, lines[1].DiscountCascade));
    }

    [Fact]
    public async Task Create_AnAbsentFieldIsNotPresentAndAnExplicitNullIs()
    {
        var absent = await PurchaseOrderPayload.Parse(Json("{}")).EnsureCreateAsync(new PassThrough<CreateProcurementOrderCommand>(), CancellationToken.None);
        var nulls = await PurchaseOrderPayload.Parse(Json(/*lang=json,strict*/ """{ "notes": null, "lines": null, "shipping_address": null, "supplier_id": "", "exchange_rate": "  " }""")).EnsureCreateAsync(new PassThrough<CreateProcurementOrderCommand>(), CancellationToken.None);

        Assert.False(absent.Input.Notes.HasValue);
        Assert.False(absent.Input.Lines.HasValue);
        Assert.False(absent.Input.ShippingAddress.HasValue);
        Assert.False(absent.Input.SupplierId.HasValue);
        Assert.True(nulls.Input.Notes.HasValue);
        Assert.Null(nulls.Input.Notes.Value);
        Assert.True(nulls.Input.Lines.HasValue);
        Assert.Null(nulls.Input.Lines.Value);
        Assert.True(nulls.Input.ShippingAddress.HasValue);
        Assert.Null(nulls.Input.ShippingAddress.Value);
        Assert.True(nulls.Input.SupplierId.HasValue);
        Assert.Null(nulls.Input.SupplierId.Value);
        Assert.Null(nulls.Input.ExchangeRate.Value);
    }

    [Fact]
    public async Task Create_KeepsTheShippingAddressAsRawJsonWhetherItIsAnObjectOrAList()
    {
        var asObject = await PurchaseOrderPayload.Parse(Json(/*lang=json,strict*/ """{ "shipping_address": {"city":"Zurich","zip":"8000"} }""")).EnsureCreateAsync(new PassThrough<CreateProcurementOrderCommand>(), CancellationToken.None);
        var asList = await PurchaseOrderPayload.Parse(Json(/*lang=json,strict*/ """{ "shipping_address": [{"city":"A"},{"city":"B"}] }""")).EnsureCreateAsync(new PassThrough<CreateProcurementOrderCommand>(), CancellationToken.None);

        Assert.Equal(/*lang=json,strict*/ """{"city":"Zurich","zip":"8000"}""", asObject.Input.ShippingAddress.Value);
        Assert.Equal(/*lang=json,strict*/ """[{"city":"A"},{"city":"B"}]""", asList.Input.ShippingAddress.Value);
    }

    [Fact]
    public async Task Create_ReportsTheHeaderTypeErrorsByField()
    {
        var body = Json(/*lang=json,strict*/ """
            {
              "supplier_id": "not-a-guid", "po_number": 5, "order_date": "01/12/2026", "expected_delivery_date": 5, "order_type": [],
              "currency": 3, "exchange_rate": "fast", "exchange_rate_date": "x", "exchange_rate_source": {}, "supplier_contract_id": 1,
              "purchase_requisition_id": true, "project_id": "p", "cost_center_id": "c", "department_id": "d", "branch_id": "b",
              "payment_terms_code": 7, "incoterms": 8, "shipping_address": "Main street", "notes": 9, "lines": "none"
            }
            """);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => PurchaseOrderPayload.Parse(body).EnsureCreateAsync(new PassThrough<CreateProcurementOrderCommand>(), CancellationToken.None));

        Assert.Equal(
            ["branch_id", "cost_center_id", "currency", "department_id", "exchange_rate", "exchange_rate_date", "exchange_rate_source", "expected_delivery_date", "incoterms", "lines", "notes", "order_date", "order_type", "payment_terms_code", "po_number", "project_id", "purchase_requisition_id", "shipping_address", "supplier_contract_id", "supplier_id"],
            error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Create_ReportsTheLineTypeErrorsWithTheirIndex()
    {
        var body = Json(/*lang=json,strict*/ """
            {
              "lines": [
                { "quantity_ordered": 1 },
                {
                  "description": 1, "quantity_ordered": "many", "unit_price": {}, "uom": 2, "tax_rate": "x", "supplier_catalog_id": "x",
                  "supplier_contract_line_id": 3, "base_uom": 4, "uom_conversion_factor": [], "discount_cascade": [1, "x", true],
                  "unit_weight": "heavy", "expected_delivery_date": "soon"
                }
              ]
            }
            """);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => PurchaseOrderPayload.Parse(body).EnsureCreateAsync(new PassThrough<CreateProcurementOrderCommand>(), CancellationToken.None));

        Assert.Equal(
            ["lines.1.base_uom", "lines.1.description", "lines.1.discount_cascade.1", "lines.1.discount_cascade.2", "lines.1.expected_delivery_date", "lines.1.quantity_ordered", "lines.1.supplier_catalog_id", "lines.1.supplier_contract_line_id", "lines.1.tax_rate", "lines.1.unit_price", "lines.1.unit_weight", "lines.1.uom", "lines.1.uom_conversion_factor"],
            error.Errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["The lines.1.discount cascade.1 field must be a number."], error.Errors["lines.1.discount_cascade.1"]);
    }

    [Fact]
    public async Task Create_ALineDiscountCascadeThatIsNotAListIsReportedUnderTheLineKey()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => PurchaseOrderPayload.Parse(Json(/*lang=json,strict*/ """{ "lines": [ { "discount_cascade": "10" } ] }""")).EnsureCreateAsync(new PassThrough<CreateProcurementOrderCommand>(), CancellationToken.None));

        Assert.Equal(["lines.0.discount_cascade"], error.Errors.Keys);
    }

    [Fact]
    public async Task Create_ALinesFieldThatIsNotAnArrayIsReported()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => PurchaseOrderPayload.Parse(Json(/*lang=json,strict*/ """{ "lines": { "description": "X" } }""")).EnsureCreateAsync(new PassThrough<CreateProcurementOrderCommand>(), CancellationToken.None));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    [Fact]
    public async Task Create_ALineThatIsNotAnObjectReadsAsAnEmptyLine()
    {
        var command = await PurchaseOrderPayload.Parse(Json(/*lang=json,strict*/ """{ "lines": [5, null] }""")).EnsureCreateAsync(new PassThrough<CreateProcurementOrderCommand>(), CancellationToken.None);

        var lines = command.Input.Lines.Value!;
        Assert.Equal(2, lines.Count);
        Assert.All(lines, line => Assert.Null(line.QuantityOrdered));
    }

    [Fact]
    public async Task Create_ABodyThatIsNotAnObjectHasNoFields()
    {
        var command = await PurchaseOrderPayload.Parse(Json("[1, 2]")).EnsureCreateAsync(new PassThrough<CreateProcurementOrderCommand>(), CancellationToken.None);

        Assert.False(command.Input.SupplierId.HasValue);
        Assert.False(command.Input.Lines.HasValue);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough<T> : AbstractValidator<T>;
}
