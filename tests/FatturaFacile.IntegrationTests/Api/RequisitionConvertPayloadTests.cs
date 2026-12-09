// <copyright file="RequisitionConvertPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Buying;
using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Exceptions;
using FluentValidation;

#pragma warning disable MA0136 // Raw JSON literals read better on several lines.

namespace FatturaFacile.IntegrationTests.Api;

public sealed class RequisitionConvertPayloadTests
{
    [Fact]
    public async Task ParseAsync_ReadsEveryField()
    {
        var (supplier, first, second, line) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var body = Json($$"""
            {
              "target_type": "rfq", "supplier_id": "{{supplier}}", "supplier_ids": ["{{first}}", "{{second}}"], "title": "Chairs RFQ",
              "submission_deadline": "2030-01-15T10:30:00Z", "expected_delivery_date": "2030-02-01", "notes": "Urgent", "consolidate_matching_items": true,
              "items": [ { "requisition_line_id": "{{line}}", "quantity": 2.5 } ]
            }
            """);

        var command = await RequisitionConvertPayload.ParseAsync(body, new PassThrough(), CancellationToken.None);

        Assert.Equal(("rfq", supplier, "Chairs RFQ", "Urgent", true), (command.TargetType, command.SupplierId, command.Title, command.Notes, command.ConsolidateMatchingItems));
        Assert.Equal([first, second], command.SupplierIds);
        Assert.Equal(new DateTime(2030, 1, 15, 10, 30, 0, DateTimeKind.Utc), command.SubmissionDeadline);
        Assert.Equal(new DateOnly(2030, 2, 1), command.ExpectedDeliveryDate);
        Assert.Equal(new ConversionItem(line, 2.5m), Assert.Single(command.Items!));
    }

    [Fact]
    public async Task ParseAsync_TakesADateOnlyDeadlineAsMidnightAndKeepsMissingFieldsEmpty()
    {
        var command = await RequisitionConvertPayload.ParseAsync(Json(/*lang=json,strict*/ """{ "target_type": "po", "submission_deadline": "2030-01-15" }"""), new PassThrough(), CancellationToken.None);

        Assert.Equal(new DateTime(2030, 1, 15, 0, 0, 0, DateTimeKind.Utc), command.SubmissionDeadline);
        Assert.Null(command.SupplierId);
        Assert.Null(command.SupplierIds);
        Assert.Null(command.ExpectedDeliveryDate);
        Assert.Null(command.Items);
        Assert.False(command.ConsolidateMatchingItems);
    }

    [Fact]
    public async Task ParseAsync_AnInvalidSupplierIdBecomesAnEmptyGuid()
    {
        var valid = Guid.NewGuid();

        var command = await RequisitionConvertPayload.ParseAsync(Json($$"""{ "supplier_ids": ["{{valid}}", "not-a-guid"] }"""), new PassThrough(), CancellationToken.None);

        Assert.Equal([valid, Guid.Empty], command.SupplierIds);
    }

    [Fact]
    public async Task ParseAsync_AnItemWithoutAQuantityKeepsItNull()
    {
        var command = await RequisitionConvertPayload.ParseAsync(Json($$"""{ "items": [ { "requisition_line_id": "{{Guid.NewGuid()}}" }, { "quantity": 1 } ] }"""), new PassThrough(), CancellationToken.None);

        Assert.Null(command.Items![0].Quantity);
        Assert.Equal(Guid.Empty, command.Items[1].RequisitionLineId);
    }

    [Fact]
    public async Task ParseAsync_ReportsTypeMistakesPerField()
    {
        var body = Json(/*lang=json,strict*/ """
            { "target_type": 5, "supplier_id": "nope", "submission_deadline": "soon", "expected_delivery_date": "later",
              "consolidate_matching_items": "yes", "items": [ { "requisition_line_id": "bad", "quantity": "many" } ] }
            """);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => RequisitionConvertPayload.ParseAsync(body, new PassThrough(), CancellationToken.None));

        Assert.Contains("target_type", error.Errors.Keys);
        Assert.Contains("supplier_id", error.Errors.Keys);
        Assert.Contains("submission_deadline", error.Errors.Keys);
        Assert.Contains("expected_delivery_date", error.Errors.Keys);
        Assert.Contains("consolidate_matching_items", error.Errors.Keys);
        Assert.Contains("items.0.requisition_line_id", error.Errors.Keys);
        Assert.Contains("items.0.quantity", error.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<ConvertRequisitionsCommand>;
}
