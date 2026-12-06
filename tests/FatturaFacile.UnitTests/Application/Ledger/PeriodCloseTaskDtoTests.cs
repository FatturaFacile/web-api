// <copyright file="PeriodCloseTaskDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PeriodCloseTaskDtoTests
{
    [Fact]
    public void From_RejectsANullTask() =>
        Assert.Throws<ArgumentNullException>(() => PeriodCloseTaskDto.From(null!));

    [Fact]
    public void From_ShowsAnOpenTask()
    {
        var periodId = Guid.NewGuid();
        var task = new PeriodCloseTask(periodId, "Bank reconciliation", "Signed off", isBlocking: true);

        var dto = PeriodCloseTaskDto.From(task);

        Assert.Equal((task.Id, periodId, "Bank reconciliation", "Signed off", true, "open"), (dto.Id, dto.FiscalPeriodId, dto.Title, dto.Description, dto.IsBlocking, dto.Status));
        Assert.Null(dto.CompletedBy);
        Assert.Null(dto.CompletedAt);
        Assert.Null(dto.CompletionNote);
    }

    [Fact]
    public void From_ShowsAWaivedTaskWithItsNote()
    {
        var task = new PeriodCloseTask(Guid.NewGuid(), "T", description: null, isBlocking: false);
        var user = Guid.NewGuid();
        task.SetStatus(PeriodCloseTaskStatuses.Waived, "Not needed", user, new DateTime(2027, 2, 1, 9, 30, 0, DateTimeKind.Utc));

        var dto = PeriodCloseTaskDto.From(task);

        Assert.Equal(("waived", false, user, "2027-02-01T09:30:00+00:00", "Not needed"), (dto.Status, dto.IsBlocking, dto.CompletedBy, dto.CompletedAt, dto.CompletionNote));
    }
}
