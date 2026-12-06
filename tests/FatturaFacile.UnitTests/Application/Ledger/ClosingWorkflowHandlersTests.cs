// <copyright file="ClosingWorkflowHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ClosingWorkflowHandlersTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Status_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => new GetClosingWorkflowQueryHandler(_harness.Workflow).Handle(null!, CancellationToken.None));

    [Fact]
    public Task Run_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => new RunClosingStageCommandHandler(_harness.Workflow).Handle(null!, CancellationToken.None));

    [Theory]
    [InlineData(null, "01", "statutory")]
    [InlineData("", "01", "statutory")]
    [InlineData("tax", "02", "tax")]
    [InlineData("03", "03", "ifrs")]
    public async Task Status_ReadsTheBookOfTheRequest(string? ledger, string code, string type)
    {
        var year = _harness.AddCalendarYear();

        var status = await new GetClosingWorkflowQueryHandler(_harness.Workflow).Handle(new GetClosingWorkflowQuery(year.Id, ledger), CancellationToken.None);

        Assert.Equal((code, type), (status.Ledger, status.LedgerType));
    }

    [Fact]
    public async Task Status_RejectsAnUnknownYear()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetClosingWorkflowQueryHandler(_harness.Workflow).Handle(new GetClosingWorkflowQuery(Guid.NewGuid(), Ledger: null), CancellationToken.None));

        Assert.Equal("ledger_fiscal_year_not_found", error.Code);
    }

    [Fact]
    public async Task Run_RunsTheStageInTheBookOfTheRequest()
    {
        var year = _harness.AddCalendarYear();

        var run = await new RunClosingStageCommandHandler(_harness.Workflow).Handle(new RunClosingStageCommand(year.Id, 1, "tax"), CancellationToken.None);

        Assert.False(run.AlreadyCompleted);
        Assert.Equal(("period_lock", "completed"), (run.Stage.Key, run.Stage.Status));
        Assert.Equal("tax", Assert.Single(_harness.YearStages.Added).LedgerType);
    }

    [Fact]
    public async Task Run_RejectsAStageThatDoesNotExist()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => new RunClosingStageCommandHandler(_harness.Workflow).Handle(new RunClosingStageCommand(Guid.NewGuid(), 9, Ledger: null), CancellationToken.None));

        Assert.Equal("ledger_closing_stage_not_found", error.Code);
    }

    [Fact]
    public async Task Validators_AcceptTheBooksAndAnEmptyOneAndRejectAnythingElse()
    {
        var status = new GetClosingWorkflowQueryValidator();
        var run = new RunClosingStageCommandValidator();

        var okStatus = await status.ValidateAsync(new GetClosingWorkflowQuery(Guid.NewGuid(), "02"));
        var emptyStatus = await status.ValidateAsync(new GetClosingWorkflowQuery(Guid.NewGuid(), Ledger: null));
        var badStatus = await status.ValidateAsync(new GetClosingWorkflowQuery(Guid.NewGuid(), "05"));
        var okRun = await run.ValidateAsync(new RunClosingStageCommand(Guid.NewGuid(), 1, "ifrs"));
        var emptyRun = await run.ValidateAsync(new RunClosingStageCommand(Guid.NewGuid(), 1, Ledger: null));
        var badRun = await run.ValidateAsync(new RunClosingStageCommand(Guid.NewGuid(), 1, "x"));

        Assert.True(okStatus.IsValid);
        Assert.True(emptyStatus.IsValid);
        Assert.True(okRun.IsValid);
        Assert.True(emptyRun.IsValid);
        Assert.Equal(("ledger", "The selected ledger is invalid."), (badStatus.Errors[0].PropertyName, badStatus.Errors[0].ErrorMessage));
        Assert.Equal(("ledger", "The selected ledger is invalid."), (badRun.Errors[0].PropertyName, badRun.Errors[0].ErrorMessage));
    }
}
