// <copyright file="Us1099PaymentPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Us1099;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class Us1099PaymentPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryFieldAndTheId()
    {
        var id = Guid.NewGuid();
        var recipient = Guid.NewGuid();
        var supplierPayment = Guid.NewGuid();
        var payload = Us1099PaymentPayload.Parse(Json($$"""{ "recipient_id": "{{recipient}}", "supplier_payment_id": "{{supplierPayment}}", "paid_on": "2026-03-10", "amount": 125.5, "form_type": "1099-NEC", "box": "1", "payment_method": "check", "reference": "REF" }"""));

        var command = await payload.ToCommandAsync(id, new Pass(), CancellationToken.None);

        Assert.Equal(id, command.Id);
        Assert.Equal((recipient, supplierPayment, new DateOnly(2026, 3, 10), 125.5m), (command.RecipientId.Value, command.SupplierPaymentId.Value, command.PaidOn.Value, command.Amount.Value));
        Assert.Equal(("1099-NEC", "1", "check", "REF"), (command.FormType.Value, command.Box.Value, command.PaymentMethod.Value, command.Reference.Value));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await Us1099PaymentPayload.Parse(Json("{}")).ToCommandAsync(id: null, new Pass(), CancellationToken.None);

        Assert.Equal(new SaveUs1099PaymentCommand(), command);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            Us1099PaymentPayload.Parse(Json(/*lang=json,strict*/ """{ "recipient_id": "x", "supplier_payment_id": "y", "paid_on": "z", "amount": "w", "form_type": 1, "box": 2, "payment_method": 3, "reference": 4 }""")).ToCommandAsync(id: null, new Pass(), CancellationToken.None));

        Assert.Equal(["amount", "box", "form_type", "paid_on", "payment_method", "recipient_id", "reference", "supplier_payment_id"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<SaveUs1099PaymentCommand>;
}
