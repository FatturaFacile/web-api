// <copyright file="LedgerFiscalPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FiscalPeriods;
using FatturaFacile.Application.Ledger.FiscalYears;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class LedgerFiscalPayloadTests
{
    [Fact]
    public async Task FiscalYear_ReadsEveryFieldAsADay()
    {
        var command = await FiscalYearPayload.Parse(Json(/*lang=json,strict*/ """{ "year_code": "FY2026", "start_date": "2026-01-01", "end_date": "2026-12-31" }""")).EnsureTypesAsync(new Pass<CreateFiscalYearCommand>(), CancellationToken.None);

        Assert.Equal(("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)), (command.YearCode.Value, command.StartDate.Value, command.EndDate.Value));
    }

    [Fact]
    public async Task FiscalYear_AnEmptyObjectLeavesEveryFieldUnsetAndAnExplicitNullIsKept()
    {
        var empty = await FiscalYearPayload.Parse(Json("{}")).EnsureTypesAsync(new Pass<CreateFiscalYearCommand>(), CancellationToken.None);
        var nulls = await FiscalYearPayload.Parse(Json(/*lang=json,strict*/ """{ "start_date": null }""")).EnsureTypesAsync(new Pass<CreateFiscalYearCommand>(), CancellationToken.None);

        Assert.False(empty.StartDate.HasValue);
        Assert.False(empty.YearCode.HasValue);
        Assert.True(nulls.StartDate.HasValue);
        Assert.Null(nulls.StartDate.Value);
    }

    [Fact]
    public async Task FiscalYear_ReportsEveryTypeErrorAtOnce()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            FiscalYearPayload.Parse(Json(/*lang=json,strict*/ """{ "year_code": 5, "start_date": "yesterday", "end_date": [] }""")).EnsureTypesAsync(new Pass<CreateFiscalYearCommand>(), CancellationToken.None));

        Assert.Equal(["end_date", "start_date", "year_code"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task FiscalPeriod_ReadsEveryField()
    {
        var year = Guid.NewGuid();
        var body = $$"""{ "fiscal_year_id": "{{year}}", "period_number": 3, "period_name": "March", "start_date": "2026-03-01", "end_date": "2026-03-31" }""";

        var command = await FiscalPeriodPayload.Parse(Json(body)).EnsureTypesAsync(new Pass<CreateFiscalPeriodCommand>(), CancellationToken.None);

        Assert.Equal((year, 3, "March", new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31)), (command.FiscalYearId.Value, command.PeriodNumber.Value, command.PeriodName.Value, command.StartDate.Value, command.EndDate.Value));
    }

    [Fact]
    public async Task FiscalPeriod_ReportsEveryTypeErrorAtOnce()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            FiscalPeriodPayload.Parse(Json(/*lang=json,strict*/ """{ "fiscal_year_id": "nope", "period_number": "one", "period_name": 5, "start_date": "x", "end_date": "y" }""")).EnsureTypesAsync(new Pass<CreateFiscalPeriodCommand>(), CancellationToken.None));

        Assert.Equal(["end_date", "fiscal_year_id", "period_name", "period_number", "start_date"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task FiscalYearAction_ReadsTheReasonAndTheResolutionReference()
    {
        var id = Guid.NewGuid();

        var reopen = await FiscalYearActionPayload.Parse(Json(/*lang=json,strict*/ """{ "reason": "Audit" }""")).ToReopenAsync(id, new Pass<ReopenFiscalYearCommand>(), CancellationToken.None);
        var approve = await FiscalYearActionPayload.Parse(Json(/*lang=json,strict*/ """{ "resolution_reference": "AGM-1" }""")).ToApproveAsync(id, new Pass<ApproveFiscalYearAgmCommand>(), CancellationToken.None);
        var empty = await FiscalYearActionPayload.Parse(Json("{}")).ToApproveAsync(id, new Pass<ApproveFiscalYearAgmCommand>(), CancellationToken.None);

        Assert.Equal((id, "Audit"), (reopen.Id, reopen.Reason.Value));
        Assert.Equal((id, "AGM-1"), (approve.Id, approve.ResolutionReference.Value));
        Assert.False(empty.ResolutionReference.HasValue);
    }

    [Fact]
    public async Task FiscalYearAction_ReportsWrongTypes()
    {
        var reopen = await Assert.ThrowsAsync<RequestValidationException>(() =>
            FiscalYearActionPayload.Parse(Json(/*lang=json,strict*/ """{ "reason": 5 }""")).ToReopenAsync(Guid.NewGuid(), new Pass<ReopenFiscalYearCommand>(), CancellationToken.None));
        var approve = await Assert.ThrowsAsync<RequestValidationException>(() =>
            FiscalYearActionPayload.Parse(Json(/*lang=json,strict*/ """{ "resolution_reference": [] }""")).ToApproveAsync(Guid.NewGuid(), new Pass<ApproveFiscalYearAgmCommand>(), CancellationToken.None));

        Assert.Equal(["reason"], reopen.Errors.Keys);
        Assert.Equal(["resolution_reference"], approve.Errors.Keys);
    }

    [Fact]
    public async Task PeriodCloseTask_ReadsTheAddFieldsAndTheStatusFields()
    {
        var period = Guid.NewGuid();
        var task = Guid.NewGuid();

        var add = await PeriodCloseTaskPayload.Parse(Json(/*lang=json,strict*/ """{ "title": "Sign off", "description": "Look", "is_blocking": false }""")).ToAddAsync(period, new Pass<AddPeriodCloseTaskCommand>(), CancellationToken.None);
        var status = await PeriodCloseTaskPayload.Parse(Json(/*lang=json,strict*/ """{ "status": "waived", "note": "Not needed" }""")).ToStatusAsync(period, task, new Pass<UpdatePeriodCloseTaskStatusCommand>(), CancellationToken.None);

        Assert.Equal((period, "Sign off", "Look", false), (add.Id, add.Title.Value, add.Description.Value, add.IsBlocking.Value));
        Assert.Equal((period, task, "waived", "Not needed"), (status.Id, status.TaskId, status.Status.Value, status.Note.Value));
    }

    [Fact]
    public async Task PeriodCloseTask_ReportsWrongTypes()
    {
        var add = await Assert.ThrowsAsync<RequestValidationException>(() =>
            PeriodCloseTaskPayload.Parse(Json(/*lang=json,strict*/ """{ "title": 5, "description": [], "is_blocking": "yes" }""")).ToAddAsync(Guid.NewGuid(), new Pass<AddPeriodCloseTaskCommand>(), CancellationToken.None));
        var status = await Assert.ThrowsAsync<RequestValidationException>(() =>
            PeriodCloseTaskPayload.Parse(Json(/*lang=json,strict*/ """{ "status": 1, "note": [] }""")).ToStatusAsync(Guid.NewGuid(), Guid.NewGuid(), new Pass<UpdatePeriodCloseTaskStatusCommand>(), CancellationToken.None));

        Assert.Equal(["description", "is_blocking", "title"], add.Errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["note", "status"], status.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{ "ledger": "tax" }""", null, "tax")]
    [InlineData(/*lang=json,strict*/ """{ "ledger": "tax" }""", "ifrs", "tax")]
    [InlineData("{}", "  ifrs ", "ifrs")]
    [InlineData("{}", " ", null)]
    [InlineData("{}", null, null)]
    [InlineData(/*lang=json,strict*/ """{ "ledger": null }""", "ifrs", null)]
    public async Task ClosingWorkflow_TakesTheLedgerFromTheBodyBeforeTheQuery(string body, string? query, string? expected)
    {
        var id = Guid.NewGuid();

        var status = await ClosingWorkflowPayload.Parse(Json(body), query).ToStatusAsync(id, new Pass<GetClosingWorkflowQuery>(), CancellationToken.None);
        var run = await ClosingWorkflowPayload.Parse(Json(body), query).ToRunAsync(id, 2, new Pass<RunClosingStageCommand>(), CancellationToken.None);

        Assert.Equal((id, expected), (status.Id, status.Ledger));
        Assert.Equal((id, 2, expected), (run.Id, run.Stage, run.Ledger));
    }

    [Fact]
    public async Task ClosingWorkflow_ReportsAWrongLedgerType()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            ClosingWorkflowPayload.Parse(Json(/*lang=json,strict*/ """{ "ledger": 5 }"""), queryLedger: null).ToRunAsync(Guid.NewGuid(), 1, new Pass<RunClosingStageCommand>(), CancellationToken.None));

        Assert.Equal(["ledger"], error.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass<T> : AbstractValidator<T>;
}
