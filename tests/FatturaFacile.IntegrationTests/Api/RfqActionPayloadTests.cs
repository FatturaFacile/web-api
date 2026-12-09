// <copyright file="RfqActionPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class RfqActionPayloadTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Award_ReadsTheFullAndTheSplitShape()
    {
        var line = Guid.NewGuid();
        var bidLine = Guid.NewGuid();
        var full = await RfqActionPayload.ParseAwardAsync(Route, Json($$"""{ "award_mode": "full", "supplier_id": "{{line}}", "bid_id": "{{bidLine}}", "expected_delivery_date": "2027-01-01", "notes": "n" }"""), new PassThrough<AwardRfqCommand>(), CancellationToken.None);
        var split = await RfqActionPayload.ParseAwardAsync(Route, Json($$"""{ "award_mode": "split", "line_awards": [ { "rfq_line_id": "{{line}}", "supplier_bid_line_id": "{{bidLine}}" } ] }"""), new PassThrough<AwardRfqCommand>(), CancellationToken.None);

        Assert.Equal((line, bidLine, false), (full.SupplierId, full.BidId, full.IsLegacyShape));
        Assert.Equal(new DateOnly(2027, 1, 1), full.ExpectedDeliveryDate);
        Assert.True(split.IsSplit);
        Assert.Equal(new RfqLineAward(line, bidLine), split.LineAwards[0]);
    }

    [Fact]
    public async Task Award_TreatsASupplierQuoteWithoutAModeAsTheLegacyShape()
    {
        var quote = Guid.NewGuid();

        var legacy = await RfqActionPayload.ParseAwardAsync(Route, Json($$"""{ "supplier_quote_id": "{{quote}}" }"""), new PassThrough<AwardRfqCommand>(), CancellationToken.None);
        var modern = await RfqActionPayload.ParseAwardAsync(Route, Json($$"""{ "award_mode": "full", "supplier_quote_id": "{{quote}}" }"""), new PassThrough<AwardRfqCommand>(), CancellationToken.None);

        Assert.True(legacy.IsLegacyShape);
        Assert.Equal(quote, legacy.BidId);
        Assert.False(modern.IsLegacyShape);
    }

    [Fact]
    public async Task Award_AcceptsAnEmptyBody()
    {
        var command = await RfqActionPayload.ParseAwardAsync(Route, default, new PassThrough<AwardRfqCommand>(), CancellationToken.None);

        Assert.Null(command.AwardMode);
        Assert.Empty(command.LineAwards);
    }

    [Fact]
    public async Task Award_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => RfqActionPayload.ParseAwardAsync(Route, Json(/*lang=json,strict*/ """{ "supplier_id": 5, "expected_delivery_date": "soon", "line_awards": "x" }"""), new PassThrough<AwardRfqCommand>(), CancellationToken.None));

        Assert.Contains("supplier_id", error.Errors.Keys);
        Assert.Contains("expected_delivery_date", error.Errors.Keys);
    }

    [Fact]
    public async Task Extend_ReadsTheDeadline()
    {
        var command = await RfqActionPayload.ParseExtendAsync(Route, Json(/*lang=json,strict*/ """{ "submission_deadline": "2026-12-31T10:00:00Z" }"""), new PassThrough<ExtendRfqDeadlineCommand>(), CancellationToken.None);
        var none = await RfqActionPayload.ParseExtendAsync(Route, default, new PassThrough<ExtendRfqDeadlineCommand>(), CancellationToken.None);

        Assert.Equal(new DateTime(2026, 12, 31, 10, 0, 0, DateTimeKind.Utc), command.SubmissionDeadline);
        Assert.Null(none.SubmissionDeadline);
    }

    [Fact]
    public async Task Cancel_AndDecline_ReadTheReason()
    {
        var cancel = await RfqActionPayload.ParseCancelAsync(Route, Json(/*lang=json,strict*/ """{ "reason": "Budget" }"""), new PassThrough<CancelRfqCommand>(), CancellationToken.None);
        var decline = await RfqActionPayload.ParseDeclineAsync("token", Json(/*lang=json,strict*/ """{ "reason": "Busy" }"""), new PassThrough<DeclineRfqInvitationCommand>(), CancellationToken.None);
        var none = await RfqActionPayload.ParseDeclineAsync("token", default, new PassThrough<DeclineRfqInvitationCommand>(), CancellationToken.None);

        Assert.Equal("Budget", cancel.Reason);
        Assert.Equal(("token", "Busy"), (decline.Token, decline.Reason));
        Assert.Null(none.Reason);
    }

    [Fact]
    public async Task Cancel_ReportsATypeError()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => RfqActionPayload.ParseCancelAsync(Route, Json(/*lang=json,strict*/ """{ "reason": 5 }"""), new PassThrough<CancelRfqCommand>(), CancellationToken.None));

        Assert.Equal(["reason"], error.Errors.Keys);
    }

    [Fact]
    public async Task Quote_ReadsTheHeaderAndTheLines()
    {
        var supplier = Guid.NewGuid();
        var body = Json($$"""{ "supplier_id": "{{supplier}}", "quote_reference": "Q-1", "quote_date": "2026-12-01", "valid_until": "2026-12-31", "lead_time_days": 5, "notes": "n", "lines": [ { "rfq_line_id": "{{Route}}", "unit_price": "9.5", "quantity": 3, "tax_rate": 22, "lead_time_days": 4 } ] }""");

        var command = await RfqActionPayload.ParseQuoteAsync(Route, body, new PassThrough<RecordLegacyQuoteCommand>(), CancellationToken.None);
        var empty = await RfqActionPayload.ParseQuoteAsync(Route, Json("{}"), new PassThrough<RecordLegacyQuoteCommand>(), CancellationToken.None);

        Assert.Equal((supplier, "Q-1", new DateOnly(2026, 12, 1), 5), (command.SupplierId, command.QuoteReference, command.QuoteDate, command.LeadTimeDays));
        Assert.Equal(new RfqLegacyQuoteLineInput { RfqLineId = Route, UnitPrice = 9.5m, Quantity = 3m, TaxRate = 22m, LeadTimeDays = 4 }, command.Lines[0]);
        Assert.Empty(empty.Lines);
    }

    [Fact]
    public async Task Quote_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => RfqActionPayload.ParseQuoteAsync(Route, Json(/*lang=json,strict*/ """{ "supplier_id": 1, "lines": [ { "unit_price": "x" } ] }"""), new PassThrough<RecordLegacyQuoteCommand>(), CancellationToken.None));

        Assert.Contains("supplier_id", error.Errors.Keys);
        Assert.Contains("lines.0.unit_price", error.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough<T> : AbstractValidator<T>;
}
