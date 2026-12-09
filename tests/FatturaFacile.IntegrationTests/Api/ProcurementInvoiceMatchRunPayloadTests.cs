// <copyright file="ProcurementInvoiceMatchRunPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementInvoiceMatchRunPayloadTests
{
    [Fact]
    public async Task Parse_ReadsTheInvoiceAndTheOrder()
    {
        var invoice = Guid.NewGuid();
        var order = Guid.NewGuid();

        var command = await InvoiceMatchRunPayload.Parse(Json($$"""{ "passive_invoice_id": "{{invoice}}", "purchase_order_id": "{{order}}" }""")).EnsureAsync(new PassThrough(), CancellationToken.None);

        Assert.Equal((invoice, order), (command.PassiveInvoiceId, command.PurchaseOrderId));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectHasNoFields()
    {
        var command = await InvoiceMatchRunPayload.Parse(Json("{}")).EnsureAsync(new PassThrough(), CancellationToken.None);

        Assert.Null(command.PassiveInvoiceId);
        Assert.Null(command.PurchaseOrderId);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => InvoiceMatchRunPayload.Parse(Json(/*lang=json,strict*/ """{ "passive_invoice_id": 5, "purchase_order_id": "x" }""")).EnsureAsync(new PassThrough(), CancellationToken.None));

        Assert.Equal(["passive_invoice_id", "purchase_order_id"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<RunInvoiceMatchCommand>;
}
