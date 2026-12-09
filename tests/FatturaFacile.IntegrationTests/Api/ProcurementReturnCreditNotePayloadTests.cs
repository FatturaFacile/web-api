// <copyright file="ProcurementReturnCreditNotePayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementReturnCreditNotePayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsTheDocumentAndTheReference()
    {
        var invoice = Guid.NewGuid();
        var body = Json($$"""{ "passive_invoice_id": "{{invoice}}", "credit_note_reference": " CN-7 " }""");

        var command = await ReturnCreditNotePayload.Parse(body).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Equal(Route, command.Id);
        Assert.Equal((invoice, "CN-7"), (command.Input.PassiveInvoiceId, command.Input.CreditNoteReference));
    }

    [Fact]
    public async Task Parse_AnAbsentBodyHasNoFields()
    {
        var command = await ReturnCreditNotePayload.Parse(default).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Equal((null, null), (command.Input.PassiveInvoiceId, command.Input.CreditNoteReference));
    }

    [Fact]
    public async Task Parse_BlankValuesBecomeMissingValues()
    {
        var command = await ReturnCreditNotePayload.Parse(Json(/*lang=json,strict*/ """{ "passive_invoice_id": "", "credit_note_reference": "  " }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None);

        Assert.Equal((null, null), (command.Input.PassiveInvoiceId, command.Input.CreditNoteReference));
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ReturnCreditNotePayload.Parse(Json(/*lang=json,strict*/ """{ "passive_invoice_id": "x", "credit_note_reference": 5 }""")).EnsureAsync(Route, new PassThrough(), CancellationToken.None));

        Assert.Equal(["credit_note_reference", "passive_invoice_id"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough : AbstractValidator<RecordReturnCreditNoteCommand>;
}
