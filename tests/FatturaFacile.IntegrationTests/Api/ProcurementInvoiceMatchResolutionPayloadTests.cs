// <copyright file="ProcurementInvoiceMatchResolutionPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementInvoiceMatchResolutionPayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Parse_BuildsEveryResolutionFromItsFields()
    {
        var line = Guid.NewGuid().ToString();
        var payload = InvoiceMatchResolutionPayload.Parse(Json($$"""{ "reason": "Because", "expected_credit_amount": 12.5, "line_ids": ["{{line}}"] }"""));

        var credit = await payload.EnsureCreditNoteAsync(Route, new Pass<RequestInvoiceMatchCreditNoteCommand>(), CancellationToken.None);
        var rematch = await payload.EnsureRematchAsync(Route, new Pass<RematchInvoiceMatchCommand>(), CancellationToken.None);
        var partial = await payload.EnsurePartialAsync(Route, new Pass<ResolveInvoiceMatchPartiallyCommand>(), CancellationToken.None);
        var overridden = await payload.EnsureOverrideAsync(Route, new Pass<OverrideInvoiceMatchCommand>(), CancellationToken.None);

        Assert.Equal((Route, "Because", 12.5m), (credit.Id, credit.Reason, credit.ExpectedCreditAmount));
        Assert.Equal("Because", rematch.Reason);
        Assert.Equal([line], partial.LineIds);
        Assert.Equal((Route, "Because"), (overridden.Id, overridden.Reason));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectHasNoFields()
    {
        var partial = await InvoiceMatchResolutionPayload.Parse(Json("{}")).EnsurePartialAsync(Route, new Pass<ResolveInvoiceMatchPartiallyCommand>(), CancellationToken.None);

        Assert.Null(partial.Reason);
        Assert.Null(partial.LineIds);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => InvoiceMatchResolutionPayload.Parse(Json(/*lang=json,strict*/ """{ "reason": 5, "expected_credit_amount": "x", "line_ids": "y" }""")).EnsureCreditNoteAsync(Route, new Pass<RequestInvoiceMatchCreditNoteCommand>(), CancellationToken.None));

        Assert.Equal(["expected_credit_amount", "line_ids", "reason"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass<T> : AbstractValidator<T>;
}
