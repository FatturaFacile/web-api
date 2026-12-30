// <copyright file="ProcurementGoodsReceiptInspectionPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementGoodsReceiptInspectionPayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsEveryResult()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var body = Json($$"""{ "results": [ { "purchase_receipt_line_id": "{{first}}", "quantity_released": "4.5", "notes": " Scratched " }, { "purchase_receipt_line_id": "{{second}}", "quantity_released": 0 } ] }""");

        var command = await GoodsReceiptInspectionPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Equal(Route, command.Id);
        var results = command.Input.Results!;
        Assert.Equal(2, results.Count);
        Assert.Equal((first, 4.5m, "Scratched"), (results[0].PurchaseReceiptLineId, results[0].QuantityReleased, results[0].Notes));
        Assert.Equal((second, 0m, null), (results[1].PurchaseReceiptLineId, results[1].QuantityReleased, results[1].Notes));
    }

    [Fact]
    public async Task Parse_AnAbsentOrNullResultsFieldLeavesTheListEmpty()
    {
        var absent = await GoodsReceiptInspectionPayload.Parse(Json("{}")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);
        var empty = await GoodsReceiptInspectionPayload.Parse(Json(/*lang=json,strict*/ """{ "results": null }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);
        var array = await GoodsReceiptInspectionPayload.Parse(Json("[1]")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Null(absent.Input.Results);
        Assert.Null(empty.Input.Results);
        Assert.Null(array.Input.Results);
    }

    [Fact]
    public async Task Parse_BlankValuesBecomeMissingValues()
    {
        var body = Json(/*lang=json,strict*/ """{ "results": [ { "purchase_receipt_line_id": "", "quantity_released": "", "notes": "  " } ] }""");

        var command = await GoodsReceiptInspectionPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        var result = Assert.Single(command.Input.Results!);
        Assert.Equal((null, null, null), (result.PurchaseReceiptLineId, result.QuantityReleased, result.Notes));
    }

    [Fact]
    public async Task Parse_ReportsAResultsFieldThatIsNotAnArray()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => GoodsReceiptInspectionPayload.Parse(Json(/*lang=json,strict*/ """{ "results": "x" }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None));

        Assert.Equal(["results"], error.Errors.Keys);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsOfAResultByIndexedField()
    {
        var body = Json(/*lang=json,strict*/ """{ "results": [ { "purchase_receipt_line_id": "x", "quantity_released": "abc", "notes": 3 } ] }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => GoodsReceiptInspectionPayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None));

        Assert.Equal(["results.0.notes", "results.0.purchase_receipt_line_id", "results.0.quantity_released"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task EnsureAsync_AddsTheRulesOfTheValidatorToTheTypeErrors()
    {
        // Without a type error the validator runs in the request pipeline instead
        var payload = GoodsReceiptInspectionPayload.Parse(Json(/*lang=json,strict*/ """{ "results": "x" }"""));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => payload.EnsureAsync(Guid.Empty, new RequiresId(), CancellationToken.None));

        Assert.Equal(["id", "results"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<InspectGoodsReceiptCommand>;

    private sealed class RequiresId : AbstractValidator<InspectGoodsReceiptCommand>
    {
        public RequiresId()
        {
            _ = RuleFor(c => c.Id).NotEmpty().OverridePropertyName("id");
        }
    }
}
