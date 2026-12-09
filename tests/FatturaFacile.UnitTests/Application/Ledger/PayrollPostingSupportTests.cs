// <copyright file="PayrollPostingSupportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Payroll;
using FatturaFacile.Application.Ledger.Reconciliations;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PayrollPostingSupportTests
{
    [Theory]
    [InlineData("9050", true, false)]
    [InlineData("IT6000", true, false)]
    [InlineData("9500", false, true)]
    [InlineData("IT5000", false, true)]
    [InlineData("1000", false, false)]
    public void WageCodes_ClassifyTaxAndSocialCodes(string code, bool tax, bool social)
    {
        Assert.Equal(tax, PayrollWageCodes.IsTax(code));
        Assert.Equal(social, PayrollWageCodes.IsSocial(code));
    }

    [Fact]
    public void WageCodes_ListTheFourTaxAndFourteenSocialCodes()
    {
        Assert.Equal(4, PayrollWageCodes.Tax.Count);
        Assert.Equal(14, PayrollWageCodes.Social.Count);
    }

    [Fact]
    public void Payload_ReadsTheRunTheClosingLeft()
    {
        var payload = PayrollPostingPayload.Parse(/*lang=json,strict*/ """{"year":2026,"month":3,"totals":{"payout_amount":"1234.50"},"amounts_by_code":{"1000":"1500.00","9050":300},"kinds":{"1000":"Earning","9050":"Deduction"},"payslip_count":4}""");

        Assert.Equal((2026, 3, 1234.50m, 4), (payload.Year, payload.Month, payload.PayoutAmount, payload.PayslipCount));
        Assert.Equal([new KeyValuePair<string, decimal>("1000", 1500m), new KeyValuePair<string, decimal>("9050", 300m)], payload.AmountsByCode);
        Assert.Equal("Deduction", payload.Kinds["9050"]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("[]")]
    [InlineData("42")]
    public void Payload_ThatIsNotAnObjectReadsAsEmpty(string? json)
    {
        var payload = PayrollPostingPayload.Parse(json);

        Assert.Equal((null, null, 0m, 0), (payload.Year, payload.Month, payload.PayoutAmount, payload.PayslipCount));
        Assert.Empty(payload.AmountsByCode);
        Assert.Empty(payload.Kinds);
    }

    [Fact]
    public void Payload_IgnoresValuesOfTheWrongType()
    {
        var payload = PayrollPostingPayload.Parse(/*lang=json,strict*/ """{"year":"x","totals":{"payout_amount":true},"amounts_by_code":{"1000":"abc","2000":[1]},"kinds":{"1000":5,"2000":"Earning"}}""");

        Assert.Null(payload.Year);
        Assert.Equal(0m, payload.PayoutAmount);
        Assert.All(payload.AmountsByCode, pair => Assert.Equal(0m, pair.Value));
        Assert.Equal(["2000"], payload.Kinds.Keys);
    }

    [Fact]
    public void Errors_CarryTheMessagesOfLaravel()
    {
        Assert.Equal("Payroll posting refused: the run is in USD, the accounting currency is EUR.", PayrollPostingErrors.ReasonOf(PayrollPostingErrors.ForeignCurrency("USD", "EUR")));
        Assert.Equal("A payroll run in status [withdrawn] cannot be posted.", PayrollPostingErrors.ReasonOf(PayrollPostingErrors.WrongStatus("withdrawn")));
        Assert.Equal("Payroll posting refused: configure the tax payable account in the payroll ledger settings.", PayrollPostingErrors.ReasonOf(PayrollPostingErrors.MissingAccount("tax payable")));
        Assert.Contains(PayrollPostingErrors.Field, PayrollPostingErrors.Unbalanced("1.00").Errors.Keys);
    }

    [Fact]
    public void Errors_ReasonOf_FallsBackToTheMessageOfAnExceptionWithoutErrors()
    {
        var error = new RequestValidationException("plain reason");

        Assert.Equal("plain reason", PayrollPostingErrors.ReasonOf(error));
        Assert.Throws<ArgumentNullException>(() => PayrollPostingErrors.ReasonOf(null!));
    }

    [Fact]
    public void Errors_Missing_IsA404WithItsCode()
    {
        var error = PayrollPostingErrors.Missing();

        Assert.IsType<EntityNotFoundException>(error);
        Assert.Equal(PayrollPostingErrors.PostingNotFound, error.Code);
    }

    [Fact]
    public void ReconciliationErrors_AreA404ForARunAndAnAccountAndA422ForAPeriod()
    {
        Assert.Equal(ReconciliationErrors.ReconciliationNotFound, ReconciliationErrors.Missing().Code);
        Assert.Equal(ReconciliationErrors.ReconciliationNotFound, ReconciliationErrors.AccountMissing("inventory").Code);
        Assert.Contains(ReconciliationErrors.PeriodField, ReconciliationErrors.PeriodMissing().Errors.Keys);
    }

    [Fact]
    public void PostingDto_ShowsThePayloadAsJson()
    {
        var posting = new PayrollLedgerPosting(Guid.NewGuid(), new DateOnly(2026, 3, 31), "EUR", /*lang=json,strict*/ """{"year":2026}""");

        var dto = PayrollLedgerPostingDto.From(posting);

        Assert.Equal(("pending", "2026-03-31", "EUR"), (dto.Status, dto.RunDate, dto.Currency));
        Assert.Equal(2026, dto.Payload.GetProperty("year").GetInt32());
        Assert.Throws<ArgumentNullException>(() => PayrollLedgerPostingDto.From(null!));
    }

    [Fact]
    public void PostingDto_AnEmptyPayloadIsNull()
    {
        var dto = PayrollLedgerPostingDto.From(new PayrollLedgerPosting(Guid.NewGuid(), new DateOnly(2026, 3, 31), "EUR", " "));

        Assert.Equal(JsonValueKind.Null, dto.Payload.ValueKind);
    }

    [Fact]
    public void ReconciliationRunDto_ShowsTheRun()
    {
        var run = new ReconciliationRun(ReconciliationTypes.GrIr, Guid.NewGuid(), Guid.NewGuid(), ReconciliationTypes.Balanced, 0m, 0m, 0m, new DateTime(2026, 3, 31, 8, 0, 0, DateTimeKind.Utc), "n");

        var dto = ReconciliationRunDto.From(run);

        Assert.Equal((run.Id, "gr_ir", "balanced", "n"), (dto.Id, dto.ReconciliationType, dto.Status, dto.Notes));
        Assert.NotNull(dto.ReconciledAt);
        Assert.Throws<ArgumentNullException>(() => ReconciliationRunDto.From(null!));
    }

    [Fact]
    public void RunReconciliationValidator_RequiresAKnownTypeAndAUuid()
    {
        var validator = new RunReconciliationCommandValidator();

        var valid = validator.Validate(new RunReconciliationCommand(ReconciliationTypes.Inventory, Guid.NewGuid().ToString()));
        var empty = validator.Validate(new RunReconciliationCommand(null, null));
        var wrong = validator.Validate(new RunReconciliationCommand("other", "nope"));

        Assert.True(valid.IsValid);
        Assert.Equal(["reconciliation_type", "fiscal_period_id"], empty.Errors.Select(e => e.PropertyName));
        Assert.Equal(["reconciliation_type", "fiscal_period_id"], wrong.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task GetReconciliationHandler_RejectsAMissingRequest()
    {
        var handler = new GetReconciliationQueryHandler(new TestDoubles.InMemoryRepository<ReconciliationRun>());

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task GetReconciliationHandler_AnUnknownRunIsA404()
    {
        var handler = new GetReconciliationQueryHandler(new TestDoubles.InMemoryRepository<ReconciliationRun>());

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetReconciliationQuery(Guid.NewGuid()), CancellationToken.None));
    }
}
