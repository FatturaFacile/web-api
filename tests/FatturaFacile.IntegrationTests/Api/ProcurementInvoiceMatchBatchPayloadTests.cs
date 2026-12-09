// <copyright file="ProcurementInvoiceMatchBatchPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementInvoiceMatchBatchPayloadTests
{
    [Fact]
    public async Task Parse_ReadsTheFields()
    {
        var supplier = Guid.NewGuid();

        var command = await InvoiceMatchBatchPayload.Parse(Json($$"""{ "supplier_id": "{{supplier}}", "limit": 20, "include_unreferenced": true }""")).EnsureAsync(new PassThrough(), CancellationToken.None);

        Assert.Equal((supplier, 20, true), (command.SupplierId, command.Limit, command.IncludeUnreferenced));
    }

    [Fact]
    public async Task Parse_ARequestWithoutABodyHasNoFields()
    {
        var command = await InvoiceMatchBatchPayload.Parse(null).EnsureAsync(new PassThrough(), CancellationToken.None);

        Assert.Null(command.SupplierId);
        Assert.Null(command.Limit);
        Assert.Null(command.IncludeUnreferenced);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => InvoiceMatchBatchPayload.Parse(Json(/*lang=json,strict*/ """{ "supplier_id": 1, "limit": "x", "include_unreferenced": "maybe" }""")).EnsureAsync(new PassThrough(), CancellationToken.None));

        Assert.Equal(["include_unreferenced", "limit", "supplier_id"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<RunInvoiceMatchBatchCommand>;
}
