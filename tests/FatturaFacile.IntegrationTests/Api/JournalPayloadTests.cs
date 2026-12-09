// <copyright file="JournalPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class JournalPayloadTests
{
    [Fact]
    public async Task Journal_ReadsEveryFieldAndEveryLine()
    {
        var period = Guid.NewGuid();
        var account = Guid.NewGuid();
        var body = $$"""{ "fiscal_period_id": "{{period}}", "posting_date": "2026-03-31", "document_date": "2026-03-30", "auto_reverse_on": "2026-04-01", "ledger_type": "tax", "post_to_ledgers": ["02"], "journal_type": "adjusting", "description": "Sale", "status": "draft", "source_document_type": "invoice", "lines": [ { "account_id": "{{account}}", "debit_amount": "10.5", "credit_amount": null, "description": "Line", "partner_type": "customer", "competence_start_date": "2026-03-01", "competence_end_date": "2026-03-31" } ] }""";

        var command = await JournalPayload.Parse(Json(body)).EnsureTypesAsync(new Pass<CreateJournalCommand>(), CancellationToken.None);

        Assert.Equal((period, new DateOnly(2026, 3, 31), new DateOnly(2026, 3, 30), new DateOnly(2026, 4, 1)), (command.FiscalPeriodId, command.PostingDate, command.DocumentDate, command.AutoReverseOn));
        Assert.Equal(("tax", "adjusting", "Sale", "draft", "invoice"), (command.LedgerType, command.JournalType, command.Description, command.Status, command.SourceDocumentType));
        Assert.Equal(["02"], command.PostToLedgers);
        var line = Assert.Single(command.Lines!);
        Assert.Equal((account, 10.5m, "Line", "customer"), (line.AccountId, line.DebitAmount, line.Description, line.PartnerType));
        Assert.Null(line.CreditAmount);
        Assert.Equal((new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31)), (line.CompetenceStartDate, line.CompetenceEndDate));
    }

    [Fact]
    public async Task Journal_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await JournalPayload.Parse(Json("{}")).EnsureTypesAsync(new Pass<CreateJournalCommand>(), CancellationToken.None);

        Assert.Null(command.PostingDate);
        Assert.Null(command.Lines);
        Assert.Null(command.Status);
    }

    [Fact]
    public async Task Journal_ReportsTheTypeErrorsOfTheFieldsAndOfTheLinesAtOnce()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            JournalPayload.Parse(Json(/*lang=json,strict*/ """{ "posting_date": "soon", "fiscal_period_id": 3, "lines": [ { "account_id": "x", "debit_amount": "abc" }, { "credit_amount": [] } ] }"""))
                .EnsureTypesAsync(new Pass<CreateJournalCommand>(), CancellationToken.None));

        Assert.Equal(
            ["fiscal_period_id", "lines.0.account_id", "lines.0.debit_amount", "lines.1.credit_amount", "posting_date"],
            error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Journal_LinesThatAreNotAnArrayAreReported()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            JournalPayload.Parse(Json(/*lang=json,strict*/ """{ "lines": "none" }""")).EnsureTypesAsync(new Pass<CreateJournalCommand>(), CancellationToken.None));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    [Fact]
    public async Task Reason_ReadsTheReasonAndTheReversalDate()
    {
        var id = Guid.NewGuid();
        var payload = JournalReasonPayload.Parse(Json(/*lang=json,strict*/ """{ "reason": "Wrong", "reversal_date": "2026-04-01" }"""));

        var reject = await payload.ToRejectAsync(id, new Pass<RejectJournalCommand>(), CancellationToken.None);
        var reverse = await payload.ToReverseAsync(id, new Pass<ReverseJournalCommand>(), CancellationToken.None);

        Assert.Equal((id, "Wrong"), (reject.Id, reject.Reason));
        Assert.Equal((id, "Wrong", new DateOnly(2026, 4, 1)), (reverse.Id, reverse.Reason, reverse.ReversalDate));
    }

    [Fact]
    public async Task Reason_ReportsTypeErrors()
    {
        var payload = JournalReasonPayload.Parse(Json(/*lang=json,strict*/ """{ "reason": 5, "reversal_date": "x" }"""));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => payload.ToReverseAsync(Guid.NewGuid(), new Pass<ReverseJournalCommand>(), CancellationToken.None));

        Assert.Equal(["reason", "reversal_date"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Recurring_ReadsTheTemplateAndItsStatus()
    {
        var account = Guid.NewGuid();
        var body = $$"""{ "name": "Rent", "description": "Monthly rent", "frequency": "monthly", "start_date": "2026-01-31", "end_date": "2026-12-31", "reverse_next_day": true, "lines": [ { "account_id": "{{account}}", "debit_amount": 10 } ] }""";

        var command = await RecurringJournalPayload.Parse(Json(body)).EnsureTypesAsync(new Pass<CreateRecurringJournalCommand>(), CancellationToken.None);
        var status = await RecurringJournalPayload.ToStatusAsync(Guid.NewGuid(), Json(/*lang=json,strict*/ """{ "status": "paused" }"""), new Pass<ChangeRecurringJournalStatusCommand>(), CancellationToken.None);

        Assert.Equal(("Rent", "monthly", new DateOnly(2026, 1, 31), true), (command.Name, command.Frequency, command.StartDate, command.ReverseNextDay));
        Assert.Equal(account, Assert.Single(command.Lines!).AccountId);
        Assert.Equal("paused", status.Status);
    }

    [Fact]
    public async Task Recurring_ReportsTypeErrors()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            RecurringJournalPayload.Parse(Json(/*lang=json,strict*/ """{ "name": 1, "start_date": "x", "reverse_next_day": "maybe" }""")).EnsureTypesAsync(new Pass<CreateRecurringJournalCommand>(), CancellationToken.None));
        var status = await Assert.ThrowsAsync<RequestValidationException>(() =>
            RecurringJournalPayload.ToStatusAsync(Guid.NewGuid(), Json(/*lang=json,strict*/ """{ "status": 1 }"""), new Pass<ChangeRecurringJournalStatusCommand>(), CancellationToken.None));

        Assert.Equal(["name", "reverse_next_day", "start_date"], error.Errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["status"], status.Errors.Keys);
    }

    [Fact]
    public void AsOf_ReadsTheDateAndIgnoresAMissingOne()
    {
        Assert.Equal(new DateOnly(2026, 5, 1), LedgerAsOfPayload.Read(Json(/*lang=json,strict*/ """{ "as_of": "2026-05-01" }""")));
        Assert.Null(LedgerAsOfPayload.Read(Json("{}")));
        Assert.Null(LedgerAsOfPayload.Read(Json(/*lang=json,strict*/ """{ "as_of": null }""")));
        Assert.Throws<RequestValidationException>(() => LedgerAsOfPayload.Read(Json(/*lang=json,strict*/ """{ "as_of": "May" }""")));
    }

    [Fact]
    public void BalanceLines_AreLenient()
    {
        var lines = BalanceLinesPayload.Read(Json(/*lang=json,strict*/ """{ "lines": [ { "debit_amount": "5", "credit_amount": "x", "exchange_rate": 0.9, "currency": "USD" }, 7, { "debit_amount": true } ] }"""));

        Assert.Equal(3, lines.Count);
        Assert.Equal((5m, 0m, 0.9m, "USD"), (lines[0].Debit, lines[0].Credit, lines[0].ExchangeRate, lines[0].Currency));
        Assert.Equal((0m, 0m), (lines[1].Debit, lines[1].Credit));
        Assert.Null(lines[1].ExchangeRate);
        Assert.Null(lines[1].Currency);
        Assert.Equal(0m, lines[2].Debit);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData(/*lang=json,strict*/ """{ "lines": 5 }""")]
    [InlineData("[]")]
    public void BalanceLines_WithoutAnArrayAreEmpty(string body) =>
        Assert.Empty(BalanceLinesPayload.Read(Json(body)));

    [Fact]
    public void JournalBook_ReadsTheQueryString()
    {
        var year = Guid.NewGuid();

        var query = JournalBookRequest.Read(year.ToString(), "2026-01-01", "2026-03-31");
        var minimal = JournalBookRequest.Read(null, null, " ");

        Assert.Equal((year, new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31)), (query.FiscalYearId, query.From, query.To));
        Assert.Null(minimal.FiscalYearId);
        Assert.Null(minimal.From);
        Assert.Null(minimal.To);
    }

    [Fact]
    public void JournalBook_ReportsEveryMalformedValue()
    {
        var error = Assert.Throws<RequestValidationException>(() => JournalBookRequest.Read("nope", "01/02/2026", "tomorrow"));

        Assert.Equal(["fiscal_year_id", "from", "to"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass<T> : AbstractValidator<T>;
}
