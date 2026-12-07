// <copyright file="LockConsolidationRunCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LockConsolidationRunCommandHandlerTests
{
    private static readonly DateTime Now = new(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc);

    private readonly ConsolidationHarness _harness = new();
    private readonly Mock<IDateTimeProvider> _clock = new();

    public LockConsolidationRunCommandHandlerTests()
    {
        _ = _clock.SetupGet(c => c.UtcNow).Returns(Now);
    }

    [Fact]
    public async Task Handle_LocksTheRunWithTheClockAndTheSignedInUser()
    {
        var run = _harness.AddRun(_harness.AddGroup());

        var dto = await Handler().Handle(new LockConsolidationRunCommand(run.Id), CancellationToken.None);

        Assert.True(run.IsLocked);
        Assert.Equal(Now, run.LockedAt);
        Assert.Equal(_harness.UserId, run.LockedBy);
        Assert.Equal("locked", dto.Status);
        Assert.Equal(_harness.UserId, dto.LockedBy);
        Assert.Null(dto.Adjustments);
    }

    [Fact]
    public async Task Handle_RefusesARunThatIsAlreadyLocked()
    {
        var run = _harness.AddRun(_harness.AddGroup(), locked: true);

        var error = await Assert.ThrowsAsync<ConflictException>(() => Handler().Handle(new LockConsolidationRunCommand(run.Id), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.RunAlreadyLocked, error.Code);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownRun() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new LockConsolidationRunCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private LockConsolidationRunCommandHandler Handler() => new(_harness.RunStore, _harness.Runs, _clock.Object, _harness.CurrentUser.Object);
}
