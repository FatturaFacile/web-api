// <copyright file="ProcurementThreeWayMatchPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.ThreeWayMatching;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementThreeWayMatchPayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsTheExecutionAndTheApproval()
    {
        var (order, receipt, invoice) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var payload = ThreeWayMatchPayload.Parse(Json($$"""{ "purchase_order_id": "{{order}}", "purchase_receipt_id": "{{receipt}}", "passive_invoice_id": "{{invoice}}", "invoice_total_amount": 99.5, "reason": "Freight" }"""));

        var execute = await payload.EnsureExecuteAsync(new Pass<ExecuteThreeWayMatchCommand>(), CancellationToken.None);
        var approval = await payload.EnsureApprovalAsync(Route, new Pass<ApproveThreeWayVarianceCommand>(), CancellationToken.None);

        Assert.Equal((order, receipt, invoice, 99.5m), (execute.PurchaseOrderId, execute.PurchaseReceiptId, execute.PassiveInvoiceId, execute.InvoiceTotalAmount));
        Assert.Equal((Route, "Freight"), (approval.Id, approval.Reason));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectHasNoFields()
    {
        var execute = await ThreeWayMatchPayload.Parse(Json("{}")).EnsureExecuteAsync(new Pass<ExecuteThreeWayMatchCommand>(), CancellationToken.None);

        Assert.Null(execute.PurchaseOrderId);
        Assert.Null(execute.InvoiceTotalAmount);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ThreeWayMatchPayload.Parse(Json(/*lang=json,strict*/ """{ "purchase_order_id": 1, "invoice_total_amount": "x" }""")).EnsureExecuteAsync(new Pass<ExecuteThreeWayMatchCommand>(), CancellationToken.None));

        Assert.Equal(["invoice_total_amount", "purchase_order_id"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass<T> : AbstractValidator<T>;
}
