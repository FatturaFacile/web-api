// <copyright file="PeriodCloseTaskTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class PeriodCloseTaskTests
{
    private static readonly DateTime Instant = new(2027, 2, 1, 9, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void NewTask_IsOpenAndTrimsTheText()
    {
        var periodId = Guid.NewGuid();

        var task = new PeriodCloseTask(periodId, "  Bank reconciliation ", " signed off ", isBlocking: true);

        Assert.Equal((periodId, "Bank reconciliation", "signed off", true), (task.FiscalPeriodId, task.Title, task.Description, task.IsBlocking));
        Assert.Equal((PeriodCloseTaskStatuses.Open, true), (task.Status, task.IsOpenBlocking));
        Assert.Null(task.CompletedAt);
        Assert.Null(task.CompletedBy);
        Assert.Null(task.CompletionNote);
    }

    [Fact]
    public void NewTask_RejectsABlankOrTooLongTitleAndATooLongDescription()
    {
        Assert.Throws<ArgumentException>(() => new PeriodCloseTask(Guid.NewGuid(), " ", description: null, isBlocking: true));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PeriodCloseTask(Guid.NewGuid(), new string('t', FiscalCalendarRules.TaskTitleMaxLength + 1), description: null, isBlocking: true));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PeriodCloseTask(Guid.NewGuid(), "T", new string('d', FiscalCalendarRules.TaskDescriptionMaxLength + 1), isBlocking: true));
    }

    [Fact]
    public void IsOpenBlocking_IsFalseForANonBlockingTaskAndForAFinishedOne()
    {
        var advisory = new PeriodCloseTask(Guid.NewGuid(), "T", description: null, isBlocking: false);
        var done = new PeriodCloseTask(Guid.NewGuid(), "T", description: null, isBlocking: true);
        done.SetStatus(PeriodCloseTaskStatuses.Done, note: null, Guid.NewGuid(), Instant);

        Assert.False(advisory.IsOpenBlocking);
        Assert.False(done.IsOpenBlocking);
    }

    [Theory]
    [InlineData(PeriodCloseTaskStatuses.Done)]
    [InlineData(PeriodCloseTaskStatuses.Waived)]
    public void SetStatus_RecordsWhoAndWhenForADoneOrWaivedTask(string status)
    {
        var task = new PeriodCloseTask(Guid.NewGuid(), "T", description: null, isBlocking: true);
        var user = Guid.NewGuid();

        task.SetStatus(status, " Not needed ", user, Instant);

        Assert.Equal((status, user, Instant, "Not needed"), (task.Status, task.CompletedBy, task.CompletedAt, task.CompletionNote));
    }

    [Fact]
    public void SetStatus_ToOpenClearsWhoAndWhen()
    {
        var task = new PeriodCloseTask(Guid.NewGuid(), "T", description: null, isBlocking: true);
        task.SetStatus(PeriodCloseTaskStatuses.Done, "Done", Guid.NewGuid(), Instant);

        task.SetStatus(PeriodCloseTaskStatuses.Open, note: null, Guid.NewGuid(), Instant.AddDays(1));

        Assert.Equal(PeriodCloseTaskStatuses.Open, task.Status);
        Assert.Null(task.CompletedBy);
        Assert.Null(task.CompletedAt);
        Assert.Null(task.CompletionNote);
        Assert.True(task.IsOpenBlocking);
    }

    [Fact]
    public void SetStatus_RejectsAnUnknownStatusAndATooLongNote()
    {
        var task = new PeriodCloseTask(Guid.NewGuid(), "T", description: null, isBlocking: true);

        Assert.Throws<ArgumentException>(() => task.SetStatus("finished", note: null, Guid.NewGuid(), Instant));
        Assert.Throws<ArgumentOutOfRangeException>(() => task.SetStatus(PeriodCloseTaskStatuses.Waived, new string('n', FiscalCalendarRules.TaskNoteMaxLength + 1), Guid.NewGuid(), Instant));
    }

    [Fact]
    public void AssignTenant_StoresIt()
    {
        var task = new PeriodCloseTask(Guid.NewGuid(), "T", description: null, isBlocking: true);
        var tenant = Guid.NewGuid();

        task.AssignTenant(tenant);

        Assert.Equal(tenant, task.TenantId);
    }
}
