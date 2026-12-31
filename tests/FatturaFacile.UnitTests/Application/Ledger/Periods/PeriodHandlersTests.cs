// <copyright file="PeriodHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

namespace FatturaFacile.UnitTests.Application.Ledger.Periods;

/// <summary>
/// The handlers, validators and mapping of the accounting period calendar.
/// </summary>
public sealed class PeriodHandlersTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task OpenFiscalYear_CreatesThePeriodsOfTheCalendarOnce()
    {
        var calendar = AddCalendar();
        var command = new OpenFiscalYearCommand { CalendarId = calendar.Id, FiscalYear = 2027 };

        var year = await OpenHandler().Handle(command, CancellationToken.None);
        var again = await Assert.ThrowsAsync<ConflictException>(() => OpenHandler().Handle(command, CancellationToken.None));

        Assert.Equal("FY2027", year.YearCode);
        Assert.Equal(12, _harness.FiscalPeriods.Items.Count);
        Assert.Equal(PeriodErrors.YearOverlap, again.Code);
    }

    [Fact]
    public async Task OpenFiscalYear_RefusesUnknownCalendarsAndCallersWithoutPermission()
    {
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            OpenHandler().Handle(new OpenFiscalYearCommand { CalendarId = Guid.NewGuid(), FiscalYear = 2027 }, CancellationToken.None));
        _ = _harness.Permissions.Revoked.Add(PermissionCatalog.YearClose);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            OpenHandler().Handle(new OpenFiscalYearCommand { CalendarId = Guid.NewGuid(), FiscalYear = 2027 }, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => OpenHandler().Handle(null!, CancellationToken.None));
        Assert.Equal(PeriodErrors.CalendarNotFound, missing.Code);
    }

    [Fact]
    public async Task Calendars_AreCreatedWithDefaultsAndListedByCode()
    {
        var handler = new CreateFiscalCalendarCommandHandler(_harness.FiscalCalendars, _harness.Permissions, _harness.UnitOfWork.Object);

        _ = await handler.Handle(new CreateFiscalCalendarCommand { Code = " z ", Name = "Weeks", CalendarType = FiscalCalendarTypes.FourFourFive, WeekEndDay = 0 }, CancellationToken.None);
        var created = await handler.Handle(new CreateFiscalCalendarCommand { Code = "a", Name = "Months", CalendarType = FiscalCalendarTypes.CalendarYear }, CancellationToken.None);
        var listed = await new GetFiscalCalendarsQueryHandler(_harness.FiscalCalendars).Handle(new GetFiscalCalendarsQuery(), CancellationToken.None);

        Assert.Equal((JournalTypes.StatutoryLedger, 1, 6, true), (created.LedgerType, created.StartMonth, created.WeekEndDay, created.EndsOnLastWeekdayOfMonth));
        Assert.Equal(["a", "z"], listed.Select(c => c.Code));
        Assert.Equal(0, listed[1].WeekEndDay);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task SoftCloseAndLock_ReturnThePeriodInItsNewStatus()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);
        var mapper = TestMapper.Create();

        var soft = await new SoftClosePeriodCommandHandler(_harness.Closing, mapper).Handle(new SoftClosePeriodCommand(period.Id), CancellationToken.None);
        var locked = await new LockPeriodCommandHandler(_harness.Closing, mapper).Handle(new LockPeriodCommand(period.Id), CancellationToken.None);

        Assert.Equal((FiscalPeriodStatuses.SoftClosed, FiscalPeriodStatuses.Closed), (soft.Status, locked.Status));
        Assert.Equal((period.Id, 1, period.StartDate, period.EndDate), (locked.Id, locked.PeriodNumber, locked.StartDate, locked.EndDate));
    }

    [Fact]
    public async Task YearEndHandlers_CloseAndReverseTheYear()
    {
        var year = _harness.AddCalendarYear(closed: true);

        var run = await new RunYearEndCloseCommandHandler(_harness.Closing).Handle(new RunYearEndCloseCommand(year.Id), CancellationToken.None);
        var reopened = await new ReverseYearEndCloseCommandHandler(_harness.Closing, _harness.FiscalPeriods)
            .Handle(new ReverseYearEndCloseCommand(year.Id) { Reason = "Audit adjustment" }, CancellationToken.None);

        Assert.NotNull(run);
        Assert.Equal(FiscalYearStatuses.Open, reopened.Status);
    }

    [Fact]
    public async Task GetPeriods_FiltersAndOrdersByDate()
    {
        var year = _harness.AddYearWithoutPeriods();
        _ = _harness.AddPeriod(year, 2);
        _ = _harness.AddPeriod(year, 1, closed: true);
        var handler = new GetPeriodsQueryHandler(_harness.FiscalPeriods, TestMapper.Create());

        var all = await handler.Handle(new GetPeriodsQuery { FiscalYearId = year.Id, LedgerType = JournalTypes.StatutoryLedger }, CancellationToken.None);
        var open = await handler.Handle(new GetPeriodsQuery { Status = FiscalPeriodStatuses.Open }, CancellationToken.None);

        Assert.Equal([1, 2], all.Select(p => p.PeriodNumber));
        Assert.Equal(2, Assert.Single(open).PeriodNumber);
    }

    [Fact]
    public async Task Checklist_ShowsSubledgersTasksAndRevaluation()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 12);
        _harness.CloseTasks.Items.Add(new PeriodCloseTask(period.Id, "Sign off", description: null, isBlocking: true));
        _harness.YearEndPreconditions
            .Setup(p => p.OpenSubledgersAsync(It.IsAny<IReadOnlyList<FiscalPeriod>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(["AP"]);
        _harness.YearEndPreconditions.Setup(p => p.IsRevaluationPendingAsync(period.EndDate, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var handler = new GetCloseChecklistQueryHandler(_harness.FiscalPeriods, _harness.Checklist, _harness.YearEndPreconditions.Object);

        var checklist = await handler.Handle(new GetCloseChecklistQuery(period.Id), CancellationToken.None);
        var failed = checklist.Items.Where(i => !i.Passed).Select(i => i.Code).ToList();

        Assert.False(checklist.CanClose);
        Assert.Equal(["close_tasks", "subledger_ap", "fx_revaluation"], failed);
        Assert.All(checklist.Items, i => Assert.Equal("period.close.checklist." + i.Code, i.MessageKey));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetCloseChecklistQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task TrialBalance_CoversTheDaysAndLedgerOfThePeriod()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 3);
        var sender = new Mock<ISender>();
        var handler = new GetTrialBalanceQueryHandler(_harness.FiscalPeriods, sender.Object);

        _ = await handler.Handle(new GetTrialBalanceQuery(period.Id), CancellationToken.None);

        sender.Verify(
            s => s.Send(
                It.Is<IRequest<TrialBalanceReportDto>>(r => ((GetTrialBalanceReportQuery)r).From == period.StartDate && ((GetTrialBalanceReportQuery)r).To == period.EndDate),
                It.IsAny<CancellationToken>()),
            Times.Once);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetTrialBalanceQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Validators_RefuseMissingAndImpossibleValues()
    {
        var open = new OpenFiscalYearCommandValidator();
        var calendar = new CreateFiscalCalendarCommandValidator();
        var subledger = new LockPeriodCommandValidator();
        var reverse = new ReverseYearEndCloseCommandValidator();

        Assert.Equal(2, (await open.ValidateAsync(new OpenFiscalYearCommand())).Errors.Count);
        Assert.False((await open.ValidateAsync(new OpenFiscalYearCommand { CalendarId = Guid.NewGuid(), FiscalYear = 10000 })).IsValid);
        Assert.True((await open.ValidateAsync(new OpenFiscalYearCommand { CalendarId = Guid.NewGuid(), FiscalYear = 2027 })).IsValid);
        Assert.Equal(3, (await calendar.ValidateAsync(new CreateFiscalCalendarCommand())).Errors.Count);
        Assert.Equal(
            3,
            (await calendar.ValidateAsync(new CreateFiscalCalendarCommand { Code = "c", Name = "n", CalendarType = FiscalCalendarTypes.CalendarYear, LedgerType = "x", StartMonth = 13, WeekEndDay = 7 })).Errors.Count);
        Assert.True((await subledger.ValidateAsync(new LockPeriodCommand(Guid.NewGuid()) { Subledger = "ar" })).IsValid);
        Assert.False((await subledger.ValidateAsync(new LockPeriodCommand(Guid.NewGuid()) { Subledger = "zz" })).IsValid);
        Assert.False((await reverse.ValidateAsync(new ReverseYearEndCloseCommand(Guid.NewGuid()))).IsValid);
        Assert.False((await reverse.ValidateAsync(new ReverseYearEndCloseCommand(Guid.NewGuid()) { Reason = "no" })).IsValid);
        Assert.True((await reverse.ValidateAsync(new ReverseYearEndCloseCommand(Guid.NewGuid()) { Reason = "Audit adjustment" })).IsValid);
    }

    [Fact]
    public async Task RolePermissions_DenyACallerWithoutUserOrTenant()
    {
        var permissions = new RoleAccessPeriodPermissions(null!, Mock.Of<FatturaFacile.Application.Abstractions.ICurrentUserService>(), _harness.TenantProvider.Object);

        Assert.False(await permissions.HasAsync(PermissionCatalog.PeriodLock, CancellationToken.None));
        Assert.False(await new DeniedPeriodPermissions().HasAsync(PermissionCatalog.PeriodLock, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => new DeniedPeriodPermissions().RequireAsync(PermissionCatalog.PeriodLock, CancellationToken.None));
    }

    private OpenFiscalYearCommandHandler OpenHandler() =>
        new(_harness.FiscalCalendars, _harness.FiscalPeriods, _harness.Opener, _harness.Permissions, new PeriodAuditTrail(_harness.AuditLedger.Object), _harness.UnitOfWork.Object);

    private FiscalCalendar AddCalendar()
    {
        var calendar = new FiscalCalendar { Code = "months", Name = "Months" };
        _harness.FiscalCalendars.Items.Add(calendar);
        return calendar;
    }
}
