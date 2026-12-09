// <copyright file="PostPayrollRunCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Payroll;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PostPayrollRunCommandHandlerTests
{
    private const string Payload = /*lang=json,strict*/ """{"year":2026,"month":3,"totals":{"payout_amount":"100"},"amounts_by_code":{"1000":"100"},"kinds":{"1000":"Earning"},"payslip_count":1}""";

    private readonly JournalHarness _harness = new();
    private readonly InMemoryRepository<PayrollLedgerSetting> _settings = new();
    private readonly InMemoryRepository<PayrollLedgerPosting> _postings = new();
    private readonly Mock<IUnitOfWorkTransaction> _transaction = new();

    public PostPayrollRunCommandHandlerTests()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _harness.Ledger.UnitOfWork.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>())).ReturnsAsync(_transaction.Object);
    }

    [Fact]
    public async Task Handle_PostsThePendingRunAndCommits()
    {
        Configure();
        var posting = AddPosting();

        var dto = await Handler().Handle(new PostPayrollRunCommand(posting.PayrollRunId), CancellationToken.None);

        Assert.Equal((PayrollPostingStatuses.Posted, posting.PayrollRunId), (dto.Status, dto.PayrollRunId));
        Assert.NotNull(dto.JournalEntryId);
        _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
        _transaction.Verify(t => t.RollbackAsync(It.IsAny<CancellationToken>()), Times.Never);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ARefusedRunIsRolledBackAndTheReasonIsKept()
    {
        var posting = AddPosting();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(new PostPayrollRunCommand(posting.PayrollRunId), CancellationToken.None));

        Assert.Equal(PayrollPostingErrors.ReasonOf(error), posting.LastError);
        _transaction.Verify(t => t.RollbackAsync(It.IsAny<CancellationToken>()), Times.Once);
        _transaction.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AnUnknownRunIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new PostPayrollRunCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_RefusesACallerWithoutAnAccountingRole()
    {
        var handler = new PostPayrollRunCommandHandler(new LedgerHarness().Access, _postings, Service(), _harness.Ledger.UnitOfWork.Object);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new PostPayrollRunCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private PayrollLedgerPosting AddPosting()
    {
        var posting = new PayrollLedgerPosting(Guid.NewGuid(), new DateOnly(2026, 3, 31), "EUR", Payload);
        _postings.Items.Add(posting);
        return posting;
    }

    private void Configure()
    {
        var settings = new PayrollLedgerSetting();
        settings.SetAccount(PayrollAccountFields.SalaryExpense, _harness.Debit.Id);
        settings.SetAccount(PayrollAccountFields.EmployeePayable, _harness.Credit.Id);
        _settings.Items.Add(settings);
    }

    private PayrollLedgerService Service()
    {
        var calendar = new Mock<ITenantCalendar>();
        _ = calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new DateOnly(2027, 1, 15));
        return new PayrollLedgerService(_settings, _harness.Ledger.Accounts, _harness.Posting, _harness.Periods, _harness.Currency, _harness.Ledger.ActorService, calendar.Object);
    }

    private PostPayrollRunCommandHandler Handler() => new(_harness.Ledger.Access, _postings, Service(), _harness.Ledger.UnitOfWork.Object);
}
