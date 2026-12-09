// <copyright file="RequisitionPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Buying;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Exceptions;
using FluentValidation;

#pragma warning disable MA0136 // Raw JSON literals read better on several lines.

namespace FatturaFacile.IntegrationTests.Api;

public sealed class RequisitionPayloadTests
{
    [Fact]
    public async Task V1Payload_ReadsTheHeaderAndTheLinesInTheV1Vocabulary()
    {
        var ids = Enumerable.Range(0, 7).Select(_ => Guid.NewGuid()).ToArray();
        var body = Json($$"""
            {
              "title": "Laptops", "department_id": "{{ids[0]}}", "cost_center_id": "{{ids[1]}}", "project_id": "{{ids[2]}}",
              "urgency": "high", "requested_delivery_date": "2030-03-01", "economic_justification": "Growth", "currency": "CHF", "notes": "N",
              "lines": [
                { "item_type": "catalog_item", "catalog_item_id": "{{ids[3]}}", "supplier_catalog_id": "{{ids[4]}}", "suggested_supplier_id": "{{ids[5]}}",
                  "description": "Laptop", "quantity": 2.5, "unit_of_measure": "PCS", "estimated_unit_price": "900.50", "cost_center_id": "{{ids[1]}}", "project_id": "{{ids[6]}}" },
                { "description": "Mouse", "quantity": 1 }
              ]
            }
            """);

        var command = await RequisitionPayload.Parse(body, legacy: false).EnsureTypesAsync(null, new PassThrough(), CancellationToken.None);

        Assert.False(command.Legacy);
        Assert.Null(command.Id);
        Assert.Equal(("Laptops", ids[0], ids[1], ids[2], "high"), (command.Title.Value, command.DepartmentId.Value, command.CostCenterId.Value, command.ProjectId.Value, command.Urgency.Value));
        Assert.Equal((new DateOnly(2030, 3, 1), "Growth", "CHF", "N"), (command.RequestedDeliveryDate.Value, command.EconomicJustification.Value, command.Currency.Value, command.Notes.Value));
        var lines = command.Lines.Value!;
        Assert.Equal(2, lines.Count);
        Assert.Equal(("catalog_item", ids[3], ids[4], ids[5], "Laptop"), (lines[0].ItemType, lines[0].CatalogItemId, lines[0].SupplierCatalogId, lines[0].SuggestedSupplierId, lines[0].Description));
        Assert.Equal((2.5m, "PCS", 900.50m, ids[1], ids[6]), (lines[0].Quantity, lines[0].UnitOfMeasure, lines[0].EstimatedUnitPrice, lines[0].CostCenterId, lines[0].ProjectId));
        Assert.Equal(("Mouse", 1m, null, null), (lines[1].Description, lines[1].Quantity, lines[1].UnitOfMeasure, lines[1].EstimatedUnitPrice));
    }

    [Fact]
    public async Task LegacyPayload_ReadsTheLegacyFieldNames()
    {
        var body = Json(/*lang=json,strict*/ """
            {
              "title": "Legacy", "required_by_date": "2030-02-01", "urgency": "medium",
              "requested_delivery_date": "2031-01-01",
              "lines": [ { "description": "Chairs", "quantity_requested": 4, "uom": "BOX", "estimated_unit_price": 25, "quantity": 99, "unit_of_measure": "X" } ]
            }
            """);
        var id = Guid.NewGuid();

        var command = await RequisitionPayload.Parse(body, legacy: true).EnsureTypesAsync(id, new PassThrough(), CancellationToken.None);

        Assert.True(command.Legacy);
        Assert.Equal(id, command.Id);
        Assert.Equal(new DateOnly(2030, 2, 1), command.RequestedDeliveryDate.Value);
        var line = Assert.Single(command.Lines.Value!);
        Assert.Equal((4m, "BOX", 25m), (line.Quantity, line.UnitOfMeasure, line.EstimatedUnitPrice));
    }

    [Fact]
    public async Task MissingFields_StayUnset()
    {
        var command = await RequisitionPayload.Parse(Json("{}"), legacy: false).EnsureTypesAsync(null, new PassThrough(), CancellationToken.None);

        Assert.False(command.Title.HasValue);
        Assert.False(command.Lines.HasValue);
        Assert.False(command.RequestedDeliveryDate.HasValue);
    }

    [Fact]
    public async Task NullFields_AreSuppliedAsNull()
    {
        var command = await RequisitionPayload.Parse(Json(/*lang=json,strict*/ """{ "title": null, "notes": "", "cost_center_id": null }"""), legacy: false).EnsureTypesAsync(null, new PassThrough(), CancellationToken.None);

        Assert.True(command.Title.HasValue);
        Assert.Null(command.Title.Value);
        Assert.True(command.CostCenterId.HasValue);
        Assert.Null(command.CostCenterId.Value);
    }

    [Fact]
    public async Task TypeMistakes_AreReportedPerField()
    {
        var body = Json(/*lang=json,strict*/ """
            { "title": 5, "cost_center_id": "nope", "requested_delivery_date": "01/03/2030",
              "lines": [ { "description": "d", "quantity": "many", "estimated_unit_price": "x", "catalog_item_id": "bad" } ] }
            """);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => RequisitionPayload.Parse(body, legacy: false).EnsureTypesAsync(null, new PassThrough(), CancellationToken.None));

        Assert.Contains("title", error.Errors.Keys);
        Assert.Contains("cost_center_id", error.Errors.Keys);
        Assert.Contains("requested_delivery_date", error.Errors.Keys);
        Assert.Contains("lines.0.quantity", error.Errors.Keys);
        Assert.Contains("lines.0.estimated_unit_price", error.Errors.Keys);
        Assert.Contains("lines.0.catalog_item_id", error.Errors.Keys);
    }

    [Fact]
    public async Task LegacyTypeMistakes_UseTheLegacyKeys()
    {
        var body = Json(/*lang=json,strict*/ """{ "lines": [ { "description": "d", "quantity_requested": "many", "uom": 3 } ] }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => RequisitionPayload.Parse(body, legacy: true).EnsureTypesAsync(null, new PassThrough(), CancellationToken.None));

        Assert.Contains("lines.0.quantity_requested", error.Errors.Keys);
        Assert.Contains("lines.0.uom", error.Errors.Keys);
    }

    [Fact]
    public void ReadLines_ReadsTheLinesOfABudgetPreviewBody()
    {
        var reader = new JsonFieldReader();

        var lines = RequisitionPayload.ReadLines(reader, Json(/*lang=json,strict*/ """{ "lines": [ { "quantity": 3, "estimated_unit_price": 10 } ] }"""), legacy: false);

        var line = Assert.Single(lines.Value!);
        Assert.Equal((3m, 10m), (line.Quantity, line.EstimatedUnitPrice));
        Assert.Empty(reader.TypeErrors);
    }

    [Fact]
    public void ReadLines_RejectsNullReaders() =>
        Assert.Throws<ArgumentNullException>(() => RequisitionPayload.ReadLines(null!, Json("{}"), legacy: false));

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<SaveRequisitionCommand>;
}
