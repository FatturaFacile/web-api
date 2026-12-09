// <copyright file="RfqPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class RfqPayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Create_ReadsEveryField()
    {
        var supplier = Guid.NewGuid();
        var body = Json($$"""{ "title": "Laptops", "description": "d", "currency_code": "CHF", "incoterms": "DAP", "submission_deadline": "2026-12-20T10:00:00Z", "response_deadline": "2026-12-21", "expected_delivery_date": "2027-01-10", "evaluation_weights": { "price_weight": 50, "lead_time_weight": 20, "supplier_rating_weight": 10, "payment_terms_weight": 20 }, "sealed_bidding": true, "purchase_requisition_id": "{{Route}}", "cost_center_id": "{{Route}}", "notes": "n", "supplier_ids": ["{{supplier}}", "bad"], "lines": [ { "item_id": "{{Route}}", "custom_item_code": "C", "internal_sku": "S", "description": "Laptop", "technical_specifications": "t", "quantity": "2.5", "unit_of_measure": "PCS", "target_unit_price": 10, "required_by_date": "2027-01-05", "source_requisition_line_id": "{{Route}}" } ] }""");

        var command = await RfqPayload.ParseCreateAsync(body, new PassThrough<CreateRfqCommand>(), CancellationToken.None);

        Assert.Equal(("Laptops", "CHF", "DAP", true), (command.Title, command.Currency, command.Incoterms, command.SealedBidding));
        Assert.Equal(new DateOnly(2026, 12, 21), command.ResponseDeadline);
        Assert.Equal(new RfqWeightsInput(50, 20, 10, 20), command.EvaluationWeights);
        Assert.Equal([supplier, Guid.Empty], command.SupplierIds);
        Assert.Equal(new DateOnly(2027, 1, 5), command.Lines[0].RequestedDeliveryDate);
        Assert.Equal(2.5m, command.Lines[0].Quantity);
        Assert.Equal("PCS", command.Lines[0].Uom);
        Assert.Equal(Route, command.PurchaseRequisitionId);
    }

    [Fact]
    public async Task Create_FallsBackToTheLegacyNames()
    {
        var body = Json(/*lang=json,strict*/ """{ "title": "T", "currency": "USD", "lines": [ { "description": "L", "quantity": 1, "uom": "BOX" } ] }""");

        var command = await RfqPayload.ParseCreateAsync(body, new PassThrough<CreateRfqCommand>(), CancellationToken.None);

        Assert.Equal("USD", command.Currency);
        Assert.Equal("BOX", command.Lines[0].Uom);
        Assert.Empty(command.SupplierIds);
        Assert.False(command.SealedBidding);
    }

    [Fact]
    public async Task Create_ReportsTheTypeErrorsByField()
    {
        var body = Json(/*lang=json,strict*/ """{ "title": 5, "sealed_bidding": "maybe", "supplier_ids": "x", "lines": "y", "evaluation_weights": { "price_weight": "heavy" } }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => RfqPayload.ParseCreateAsync(body, new PassThrough<CreateRfqCommand>(), CancellationToken.None));

        Assert.Contains("title", error.Errors.Keys);
        Assert.Contains("sealed_bidding", error.Errors.Keys);
    }

    [Fact]
    public async Task FromRequisitions_ReadsEveryField()
    {
        var body = Json($$"""{ "purchase_requisition_ids": ["{{Route}}"], "line_ids": ["{{Route}}"], "title": "T", "description": "d", "currency_code": "EUR", "incoterms": "EXW", "submission_deadline": "2026-12-20T10:00:00Z", "expected_delivery_date": "2027-01-10", "evaluation_weights": { "price_weight": 60, "lead_time_weight": 25, "supplier_rating_weight": 15 }, "sealed_bidding": true, "consolidate_matching_items": true, "supplier_ids": ["{{Route}}"], "notes": "n" }""");

        var command = await RfqPayload.ParseFromRequisitionsAsync(body, new PassThrough<CreateRfqFromRequisitionsCommand>(), CancellationToken.None);

        Assert.Equal([Route], command.PurchaseRequisitionIds);
        Assert.Equal([Route], command.LineIds);
        Assert.True(command.ConsolidateMatchingItems);
        Assert.True(command.SealedBidding);
        Assert.Null(command.EvaluationWeights!.PaymentTermsWeight);
    }

    [Fact]
    public async Task FromRequisitions_LeavesTheOptionalListsEmptyWhenAbsent()
    {
        var command = await RfqPayload.ParseFromRequisitionsAsync(Json("{}"), new PassThrough<CreateRfqFromRequisitionsCommand>(), CancellationToken.None);

        Assert.Null(command.LineIds);
        Assert.Empty(command.PurchaseRequisitionIds);
        Assert.Empty(command.SupplierIds);
    }

    [Fact]
    public async Task Update_TellsAbsentFieldsFromExplicitNulls()
    {
        var absent = await RfqPayload.ParseUpdateAsync(Route, Json("{}"), new PassThrough<UpdateRfqCommand>(), CancellationToken.None);
        var present = await RfqPayload.ParseUpdateAsync(Route, Json(/*lang=json,strict*/ """{ "title": null, "currency": "CHF", "submission_deadline": null }"""), new PassThrough<UpdateRfqCommand>(), CancellationToken.None);

        Assert.Equal(Route, absent.Id);
        Assert.False(absent.Title.HasValue);
        Assert.False(absent.Currency.HasValue);
        Assert.Null(absent.SupplierIds);
        Assert.Null(absent.Lines);
        Assert.True(present.Title.HasValue);
        Assert.Null(present.Title.Value);
        Assert.Equal("CHF", present.Currency.Value);
        Assert.True(present.SubmissionDeadline.HasValue);
    }

    [Fact]
    public async Task Update_PrefersTheCurrencyCodeAndReadsTheLines()
    {
        var body = Json($$"""{ "currency_code": "EUR", "currency": "CHF", "sealed_bidding": false, "supplier_ids": ["{{Route}}"], "lines": [ { "description": "L", "quantity": 1, "requested_delivery_date": "2027-01-01" } ] }""");

        var command = await RfqPayload.ParseUpdateAsync(Route, body, new PassThrough<UpdateRfqCommand>(), CancellationToken.None);

        Assert.Equal("EUR", command.Currency.Value);
        Assert.False(command.SealedBidding);
        Assert.Equal([Route], command.SupplierIds);
        Assert.Equal(new DateOnly(2027, 1, 1), command.Lines![0].RequestedDeliveryDate);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough<T> : AbstractValidator<T>;
}
