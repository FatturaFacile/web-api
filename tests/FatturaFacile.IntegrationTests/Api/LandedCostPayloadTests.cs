// <copyright file="LandedCostPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.LandedCosts;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class LandedCostPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var invoice = Guid.NewGuid();
        var supplier = Guid.NewGuid();
        var receipt = Guid.NewGuid();
        var body = Json($$"""{ "cost_type": " freight ", "allocation_method": "value", "amount": "150.50", "currency": " chf ", "cost_date": "2026-12-05", "description": " Sea ", "passive_invoice_id": "{{invoice}}", "supplier_id": "{{supplier}}", "purchase_receipt_ids": [" {{receipt}} "] }""");

        var command = await LandedCostPayload.Parse(body).EnsureAsync(new PassThrough(), CancellationToken.None);

        var input = command.Input;
        Assert.Equal(("freight", "value", 150.50m, "chf", new DateOnly(2026, 12, 5), "Sea"), (input.CostType, input.AllocationMethod, input.Amount, input.Currency, input.CostDate, input.Description));
        Assert.Equal(invoice, input.PassiveInvoiceId);
        Assert.Equal(supplier, input.SupplierId);
        Assert.Equal([receipt.ToString()], input.PurchaseReceiptIds);
    }

    [Fact]
    public async Task Parse_AnAbsentBodyHasNoFields()
    {
        var command = await LandedCostPayload.Parse(default).EnsureAsync(new PassThrough(), CancellationToken.None);

        var input = command.Input;
        Assert.Null(input.CostType);
        Assert.Null(input.AllocationMethod);
        Assert.Null(input.Amount);
        Assert.Null(input.CostDate);
        Assert.Null(input.PassiveInvoiceId);
        Assert.Null(input.SupplierId);
        Assert.Null(input.PurchaseReceiptIds);
    }

    [Fact]
    public async Task Parse_ExplicitNullsAndBlankTextAreNull()
    {
        var body = Json(/*lang=json,strict*/ """{ "cost_type": " ", "amount": "", "cost_date": null, "passive_invoice_id": "", "purchase_receipt_ids": null }""");

        var command = await LandedCostPayload.Parse(body).EnsureAsync(new PassThrough(), CancellationToken.None);

        Assert.Null(command.Input.CostType);
        Assert.Null(command.Input.Amount);
        Assert.Null(command.Input.CostDate);
        Assert.Null(command.Input.PassiveInvoiceId);
        Assert.Null(command.Input.PurchaseReceiptIds);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var body = Json(/*lang=json,strict*/ """{ "cost_type": 1, "allocation_method": [], "amount": "abc", "currency": 5, "cost_date": "01/02/2026", "description": {}, "passive_invoice_id": "x", "supplier_id": "y", "purchase_receipt_ids": [1, "ok"] }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => LandedCostPayload.Parse(body).EnsureAsync(new PassThrough(), CancellationToken.None));

        Assert.Equal(["allocation_method", "amount", "cost_date", "cost_type", "currency", "description", "passive_invoice_id", "purchase_receipt_ids.0", "supplier_id"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Parse_AReceiptListThatIsNotAnArrayIsATypeError()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => LandedCostPayload.Parse(Json(/*lang=json,strict*/ """{ "purchase_receipt_ids": "x" }""")).EnsureAsync(new PassThrough(), CancellationToken.None));

        Assert.Equal("purchase_receipt_ids", Assert.Single(error.Errors.Keys));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<CreateLandedCostCommand>;
}
