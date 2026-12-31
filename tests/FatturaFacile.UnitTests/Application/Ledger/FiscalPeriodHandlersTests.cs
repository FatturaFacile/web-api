// <copyright file="FiscalPeriodHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Ledger.FiscalPeriods;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class FiscalPeriodHandlersTests
{
    private readonly LedgerHarness _harness = new();
    private readonly Mock<IAcademyErpEventPublisher> _academy = new();

    [Fact]
    public async Task EveryHandlerRejectsANullRequest()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListFiscalPeriodsQueryHandler(_harness.FiscalPeriods).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetFiscalPeriodQueryHandler(_harness.FiscalPeriods).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new CloseFiscalPeriodCommandHandler(_harness.Closing, _academy.Object).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => ReopenHandler().Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetPeriodCloseChecklistQueryHandler(_harness.FiscalPeriods, _harness.Checklist).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => AddTaskHandler().Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => StatusHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_OrdersByNumberAndFiltersByYear()
    {
        var first = _harness.AddCalendarYear(2025);
        var second = _harness.AddCalendarYear(2026);
        var handler = new ListFiscalPeriodsQueryHandler(_harness.FiscalPeriods);

        var all = await handler.Handle(new ListFiscalPeriodsQuery(FiscalYearId: null), CancellationToken.None);
        var blank = await handler.Handle(new ListFiscalPeriodsQuery(" "), CancellationToken.None);
        var ofSecond = await handler.Handle(new ListFiscalPeriodsQuery(second.Id.ToString()), CancellationToken.None);
        var unknown = await handler.Handle(new ListFiscalPeriodsQuery(Guid.NewGuid().ToString()), CancellationToken.None);
        var malformed = await handler.Handle(new ListFiscalPeriodsQuery("not-a-guid"), CancellationToken.None);

        Assert.Equal(24, all.Count);
        Assert.Equal(24, blank.Count);
        Assert.Equal([1, 1, 2, 2], all.Take(4).Select(p => p.PeriodNumber));
        Assert.Equal(Enumerable.Range(1, 12), ofSecond.Select(p => p.PeriodNumber));
        Assert.All(ofSecond, p => Assert.Equal(second.Id, p.FiscalYearId));
        Assert.DoesNotContain(ofSecond, p => p.FiscalYearId == first.Id);
        Assert.Empty(unknown);
        Assert.Empty(malformed);
    }

    [Fact]
    public async Task Get_ShowsThePeriodOrRejectsAnUnknownOne()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 3);
        var handler = new GetFiscalPeriodQueryHandler(_harness.FiscalPeriods);

        var dto = await handler.Handle(new GetFiscalPeriodQuery(period.Id), CancellationToken.None);
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetFiscalPeriodQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal((period.Id, 3, "open", "2026-03-01", "2026-03-31"), (dto.Id, dto.PeriodNumber, dto.Status, dto.StartDate, dto.EndDate));
        Assert.Equal(FiscalCalendarErrors.PeriodNotFound, error.Code);
    }

    [Fact]
    public async Task Create_StoresAnOpenPeriod()
    {
        var year = _harness.AddCalendarYear();
        var command = new CreateFiscalPeriodCommand
        {
            FiscalYearId = new Optional<Guid?>(year.Id),
            PeriodNumber = new Optional<int?>(13),
            PeriodName = new Optional<string?>("Adjustments"),
            StartDate = new Optional<DateOnly?>(new DateOnly(2026, 12, 30)),
            EndDate = new Optional<DateOnly?>(new DateOnly(2026, 12, 31)),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_harness.FiscalPeriods.Added);
        Assert.Equal((stored.Id, year.Id, 13, "Adjustments", "open"), (dto.Id, dto.FiscalYearId, dto.PeriodNumber, dto.PeriodName, dto.Status));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_ValidatorChecksEveryField()
    {
        var year = _harness.AddCalendarYear();
        var validator = new CreateFiscalPeriodCommandValidator(_harness.FiscalYears);

        var empty = await validator.ValidateAsync(new CreateFiscalPeriodCommand());
        var valid = await validator.ValidateAsync(ValidCommand(year.Id));
        var unknownYear = await validator.ValidateAsync(ValidCommand(Guid.NewGuid()));
        var low = await validator.ValidateAsync(ValidCommand(year.Id) with { PeriodNumber = new Optional<int?>(0) });
        var high = await validator.ValidateAsync(ValidCommand(year.Id) with { PeriodNumber = new Optional<int?>(14) });
        var longName = await validator.ValidateAsync(ValidCommand(year.Id) with { PeriodName = new Optional<string?>(new string('n', 101)) });
        var backwards = await validator.ValidateAsync(ValidCommand(year.Id) with { EndDate = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)) });
        var noStart = await validator.ValidateAsync(ValidCommand(year.Id) with { StartDate = default });

        Assert.True(valid.IsValid);
        Assert.Equal(["end_date", "fiscal_year_id", "period_name", "period_number", "start_date"], empty.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(empty.Errors, e => string.Equals(e.ErrorMessage, "The fiscal year id field is required.", StringComparison.Ordinal));
        Assert.Equal("The selected fiscal year id is invalid.", Assert.Single(unknownYear.Errors).ErrorMessage);
        Assert.Equal("The period number field must be between 1 and 13.", Assert.Single(low.Errors).ErrorMessage);
        Assert.Equal("The period number field must be between 1 and 13.", Assert.Single(high.Errors).ErrorMessage);
        Assert.Equal("The period name field must not be greater than 100 characters.", Assert.Single(longName.Errors).ErrorMessage);
        Assert.Equal("The end date field must be a date after start date.", Assert.Single(backwards.Errors).ErrorMessage);
        Assert.Contains(noStart.Errors, e => string.Equals(e.PropertyName, "start_date", StringComparison.Ordinal));
        Assert.Contains(noStart.Errors, e => string.Equals(e.PropertyName, "end_date", StringComparison.Ordinal));
        Assert.Throws<ArgumentNullException>(() => new CreateFiscalPeriodCommandValidator(null!));
    }

    [Fact]
    public async Task Close_ClosesThePeriodAndReopenOpensItAgain()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);

        var closed = await new CloseFiscalPeriodCommandHandler(_harness.Closing, _academy.Object).Handle(new CloseFiscalPeriodCommand(period.Id), CancellationToken.None);
        var reopened = await ReopenHandler().Handle(new ReopenPeriodCommand(period.Id) { Reason = "Late supplier invoice" }, CancellationToken.None);

        _academy.Verify(a => a.PublishAsync(AcademyErpEvents.PeriodClosed, It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        Assert.Equal("closed", closed.Status);
        Assert.Equal("open", reopened.Status);
    }

    [Fact]
    public async Task CloseAndReopen_RejectAnUnknownPeriod()
    {
        var close = await Assert.ThrowsAsync<EntityNotFoundException>(() => new CloseFiscalPeriodCommandHandler(_harness.Closing, _academy.Object).Handle(new CloseFiscalPeriodCommand(Guid.NewGuid()), CancellationToken.None));
        var reopen = await Assert.ThrowsAsync<EntityNotFoundException>(() => ReopenHandler().Handle(new ReopenPeriodCommand(Guid.NewGuid()) { Reason = "Late supplier invoice" }, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.PeriodNotFound, close.Code);
        Assert.Equal(FiscalCalendarErrors.PeriodNotFound, reopen.Code);
    }

    [Fact]
    public async Task Checklist_ShowsTheTasksAndWhetherThePeriodCanClose()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);
        _harness.CloseTasks.Items.Add(new PeriodCloseTask(period.Id, "Sign off", description: null, isBlocking: true));
        var handler = new GetPeriodCloseChecklistQueryHandler(_harness.FiscalPeriods, _harness.Checklist);

        var dto = await handler.Handle(new GetPeriodCloseChecklistQuery(period.Id), CancellationToken.None);
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetPeriodCloseChecklistQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.False(dto.CanClose);
        Assert.Equal("Sign off", Assert.Single(dto.Tasks).Title);
        Assert.Equal(FiscalCalendarErrors.PeriodNotFound, error.Code);
    }

    [Fact]
    public async Task AddTask_StoresABlockingTaskByDefault()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);

        var dto = await AddTaskHandler().Handle(new AddPeriodCloseTaskCommand(period.Id) { Title = new Optional<string?>("Reconcile bank") }, CancellationToken.None);

        Assert.Equal((period.Id, "Reconcile bank", true, "open"), (dto.FiscalPeriodId, dto.Title, dto.IsBlocking, dto.Status));
        Assert.Single(_harness.CloseTasks.Added);
    }

    [Fact]
    public async Task AddTask_KeepsTheDescriptionAndTheNonBlockingFlag()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);
        var command = new AddPeriodCloseTaskCommand(period.Id)
        {
            Title = new Optional<string?>("Review"),
            Description = new Optional<string?>("Look at it"),
            IsBlocking = new Optional<bool?>(false),
        };

        var dto = await AddTaskHandler().Handle(command, CancellationToken.None);

        Assert.Equal(("Look at it", false), (dto.Description, dto.IsBlocking));
    }

    [Fact]
    public async Task AddTask_IsRefusedForAnUnknownOrAClosedPeriod()
    {
        var closed = _harness.AddPeriod(_harness.AddCalendarYear(), 1, closed: true);
        var command = new AddPeriodCloseTaskCommand(closed.Id) { Title = new Optional<string?>("Late") };

        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(() => AddTaskHandler().Handle(command with { Id = Guid.NewGuid() }, CancellationToken.None));
        var locked = await Assert.ThrowsAsync<ConflictException>(() => AddTaskHandler().Handle(command, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.PeriodNotFound, unknown.Code);
        Assert.Equal(FiscalCalendarErrors.PeriodChecklistLocked, locked.Code);
        Assert.Empty(_harness.CloseTasks.Added);
    }

    [Fact]
    public async Task AddTask_ValidatorRequiresATitleAndLimitsTheLengths()
    {
        var validator = new AddPeriodCloseTaskCommandValidator();

        var empty = await validator.ValidateAsync(new AddPeriodCloseTaskCommand(Guid.NewGuid()));
        var valid = await validator.ValidateAsync(new AddPeriodCloseTaskCommand(Guid.NewGuid()) { Title = new Optional<string?>(new string('t', 190)), Description = new Optional<string?>(new string('d', 1000)) });
        var longTitle = await validator.ValidateAsync(new AddPeriodCloseTaskCommand(Guid.NewGuid()) { Title = new Optional<string?>(new string('t', 191)) });
        var longDescription = await validator.ValidateAsync(new AddPeriodCloseTaskCommand(Guid.NewGuid()) { Title = new Optional<string?>("T"), Description = new Optional<string?>(new string('d', 1001)) });

        Assert.Equal(("title", "The title field is required."), (empty.Errors[0].PropertyName, empty.Errors[0].ErrorMessage));
        Assert.True(valid.IsValid);
        Assert.Equal("The title field must not be greater than 190 characters.", Assert.Single(longTitle.Errors).ErrorMessage);
        Assert.Equal(("description", "The description field must not be greater than 1000 characters."), (longDescription.Errors[0].PropertyName, longDescription.Errors[0].ErrorMessage));
    }

    [Fact]
    public async Task Status_RecordsTheCompletionOfATask()
    {
        var period = _harness.AddPeriod(_harness.AddCalendarYear(), 1);
        var task = new PeriodCloseTask(period.Id, "Sign off", description: null, isBlocking: true);
        _harness.CloseTasks.Items.Add(task);
        _harness.CurrentUser.SetupGet(u => u.UserId).Returns(_harness.UserId);

        var dto = await StatusHandler().Handle(new UpdatePeriodCloseTaskStatusCommand(period.Id, task.Id) { Status = new Optional<string?>("done"), Note = new Optional<string?>("ok") }, CancellationToken.None);

        Assert.Equal(("done", "ok", "2027-01-15T10:00:00+00:00"), (dto.Status, dto.CompletionNote, dto.CompletedAt));
        Assert.NotNull(dto.CompletedBy);
    }

    [Fact]
    public async Task Status_IsRefusedForUnknownPeriodsTasksAndClosedPeriods()
    {
        var year = _harness.AddCalendarYear();
        var open = _harness.AddPeriod(year, 13);
        var closed = _harness.AddPeriod(year, 13, closed: true);
        var task = new PeriodCloseTask(open.Id, "Sign off", description: null, isBlocking: true);
        var foreign = new PeriodCloseTask(closed.Id, "Other", description: null, isBlocking: true);
        _harness.CloseTasks.Items.Add(task);
        _harness.CloseTasks.Items.Add(foreign);
        var status = new Optional<string?>("done");

        var noPeriod = await Assert.ThrowsAsync<EntityNotFoundException>(() => StatusHandler().Handle(new UpdatePeriodCloseTaskStatusCommand(Guid.NewGuid(), task.Id) { Status = status }, CancellationToken.None));
        var noTask = await Assert.ThrowsAsync<EntityNotFoundException>(() => StatusHandler().Handle(new UpdatePeriodCloseTaskStatusCommand(open.Id, Guid.NewGuid()) { Status = status }, CancellationToken.None));
        var otherPeriodTask = await Assert.ThrowsAsync<EntityNotFoundException>(() => StatusHandler().Handle(new UpdatePeriodCloseTaskStatusCommand(open.Id, foreign.Id) { Status = status }, CancellationToken.None));
        var locked = await Assert.ThrowsAsync<ConflictException>(() => StatusHandler().Handle(new UpdatePeriodCloseTaskStatusCommand(closed.Id, foreign.Id) { Status = status }, CancellationToken.None));

        Assert.Equal(FiscalCalendarErrors.PeriodNotFound, noPeriod.Code);
        Assert.Equal(FiscalCalendarErrors.TaskNotFound, noTask.Code);
        Assert.Equal(FiscalCalendarErrors.TaskNotFound, otherPeriodTask.Code);
        Assert.Equal(FiscalCalendarErrors.PeriodChecklistLocked, locked.Code);
    }

    [Fact]
    public async Task Status_ValidatorChecksTheStatusAndTheNote()
    {
        var validator = new UpdatePeriodCloseTaskStatusCommandValidator();
        static UpdatePeriodCloseTaskStatusCommand Command(string? status, string? note = null) =>
            new(Guid.NewGuid(), Guid.NewGuid()) { Status = new Optional<string?>(status), Note = new Optional<string?>(note) };

        var missing = await validator.ValidateAsync(new UpdatePeriodCloseTaskStatusCommand(Guid.NewGuid(), Guid.NewGuid()));
        var invalid = await validator.ValidateAsync(Command("finished"));
        var waivedWithoutNote = await validator.ValidateAsync(Command("waived"));
        var waivedWithNote = await validator.ValidateAsync(Command("waived", "not needed"));
        var done = await validator.ValidateAsync(Command("done"));
        var longNote = await validator.ValidateAsync(Command("done", new string('n', 1001)));
        var longestNote = await validator.ValidateAsync(Command("done", new string('n', 1000)));

        Assert.Equal(("status", "The status field is required."), (missing.Errors[0].PropertyName, missing.Errors[0].ErrorMessage));
        Assert.Equal("The selected status is invalid.", Assert.Single(invalid.Errors).ErrorMessage);
        Assert.Equal(("note", "The note field is required when status is waived."), (waivedWithoutNote.Errors[0].PropertyName, waivedWithoutNote.Errors[0].ErrorMessage));
        Assert.True(waivedWithNote.IsValid);
        Assert.True(done.IsValid);
        Assert.Equal("The note field must not be greater than 1000 characters.", Assert.Single(longNote.Errors).ErrorMessage);
        Assert.True(longestNote.IsValid);
    }

    private static CreateFiscalPeriodCommand ValidCommand(Guid yearId) => new()
    {
        FiscalYearId = new Optional<Guid?>(yearId),
        PeriodNumber = new Optional<int?>(1),
        PeriodName = new Optional<string?>("January"),
        StartDate = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
        EndDate = new Optional<DateOnly?>(new DateOnly(2026, 1, 31)),
    };

    private ReopenPeriodCommandHandler ReopenHandler() => new(_harness.Closing, TestMapper.Create());

    private CreateFiscalPeriodCommandHandler CreateHandler() => new(_harness.FiscalPeriods, _harness.UnitOfWork.Object);

    private AddPeriodCloseTaskCommandHandler AddTaskHandler() => new(_harness.FiscalPeriods, _harness.CloseTasks, _harness.UnitOfWork.Object);

    private UpdatePeriodCloseTaskStatusCommandHandler StatusHandler() =>
        new(_harness.FiscalPeriods, _harness.CloseTasks, _harness.ActorService, _harness.Clock.Object, _harness.UnitOfWork.Object);
}
