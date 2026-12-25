// <copyright file="IntercompanyRunWorkflowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Intercompany;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

namespace FatturaFacile.UnitTests.Intercompany;

/// <summary>Tests of the workflow of a consolidation run and of the manual adjustments.</summary>
public sealed class IntercompanyRunWorkflowTests
{
    private readonly IntercompanyRunFixtures _f = new();
    private readonly Mock<ISender> _sender = new();
    private readonly Mock<IDateTimeProvider> _clock = new();

    public IntercompanyRunWorkflowTests()
    {
        _ = _clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc));
        SetVerification(valid: true);
    }

    [Fact]
    public async Task ReadingARun_IsADraftAtVersionOne_AndWritesNothing()
    {
        var result = await new GetIntercompanyRunWorkflowQueryHandler(_f.Access, _f.Workflows).Handle(new(_f.Run.Id), default);

        Assert.Equal(("draft", 1), (result.Status, result.Version));
        Assert.Equal(["calculating"], result.AllowedTransitions);
        Assert.Empty(result.History);
        Assert.Empty(_f.Rows.Items);
    }

    [Fact]
    public async Task Advance_LocksAndPosts_AndReopenUnlocks()
    {
        _ = await AdvanceAsync("calculating", 1);
        _ = await AdvanceAsync("review", 2);
        var locked = await AdvanceAsync("locked", 3);
        Assert.True(_f.Run.IsLocked);
        var posted = await AdvanceAsync("posted", 4);
        var reopened = await ReopenAsync(5);

        Assert.Equal(("locked", "posted", "review", 6), (locked.Status, posted.Status, reopened.Status, reopened.Version));
        Assert.False(_f.Run.IsLocked);
        Assert.Equal(["advance", "advance", "lock", "post", "reopen"], reopened.History.Select(h => h.Action));
        Assert.Equal("The auditor asked for it", reopened.History[^1].Reason);
    }

    [Fact]
    public async Task Advance_RefusesAStaleVersion_AnIllegalStep_AndAClosedRun()
    {
        var stale = await Assert.ThrowsAsync<ConflictException>(() => AdvanceAsync("calculating", 2));
        var illegal = await Assert.ThrowsAsync<ConflictException>(() => AdvanceAsync("locked", 1));
        var notLocked = await Assert.ThrowsAsync<ConflictException>(() => ReopenAsync(1));
        _f.Run.Lock(DateTime.UtcNow, by: null);
        var closed = await Assert.ThrowsAsync<ConflictException>(() => AdvanceAsync("calculating", 1));

        Assert.Equal(("stale_version", "illegal_transition", "run_not_locked", "run_locked"), (stale.Code, illegal.Code, notLocked.Code, closed.Code));
    }

    [Fact]
    public async Task Advance_ToReview_RefusesChangedInputs()
    {
        _ = await AdvanceAsync("calculating", 1);
        SetVerification(valid: false);

        var error = await Assert.ThrowsAsync<ConflictException>(() => AdvanceAsync("review", 2));

        Assert.Equal("inputs_changed", error.Code);
    }

    [Fact]
    public async Task ManualAdjustments_AreBalanced_Listed_Voided_AndRefusedWhenLocked()
    {
        var created = await CreateAsync(Line("1000", 10m, 0m, _f.Harness.Subsidiary.Id), Line("3000", 0m, 10m));
        var unbalanced = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => CreateAsync(Line("1000", 10m, 0m), Line("3000", 0m, 9m)));
        var both = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => CreateAsync(Line("1000", 10m, 10m), Line("3000", 0m, 10m)));
        var outside = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => CreateAsync(Line("1000", 10m, 0m, Guid.NewGuid()), Line("3000", 0m, 10m)));
        var voided = await VoidAsync(created.Id);
        var twice = await Assert.ThrowsAsync<ConflictException>(() => VoidAsync(created.Id));
        var listed = await new ListIntercompanyManualAdjustmentsQueryHandler(_f.Access, _f.Manual, _f.Mapper).Handle(new(_f.Run.Id), default);
        _f.Run.Lock(DateTime.UtcNow, by: null);
        var locked = await Assert.ThrowsAsync<ConflictException>(() => CreateAsync(Line("1000", 10m, 0m), Line("3000", 0m, 10m)));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => VoidAsync(Guid.NewGuid()));

        Assert.Equal(("active", "10.0000", "1000"), (created.Status, created.Amount, created.Lines[0].AccountName));
        Assert.Equal(("adjustment_unbalanced", "adjustment_line_invalid", "entity_not_in_group"), (unbalanced.Code, both.Code, outside.Code));
        Assert.Equal(("void", "adjustment_void", "run_locked", "not_found"), (voided.Status, twice.Code, locked.Code, missing.Code));
        Assert.Single(listed);
    }

    [Fact]
    public async Task UnknownRun_IsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _f.Access.GetAsync(Guid.NewGuid(), default));

        Assert.Equal("not_found", error.Code);
    }

    private static IntercompanyManualLineInput Line(string code, decimal debit, decimal credit, Guid? entity = null) =>
        new() { AccountCode = code, AccountType = "asset", Debit = debit, Credit = credit, EntityTenantId = entity };

    private void SetVerification(bool valid) =>
        _ = _sender
            .Setup(s => s.Send(It.IsAny<VerifyConsolidationRunQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConsolidationVerificationDto(_f.Run.Id, valid, IsLocked: false, valid, IsBalanced: true, "a", "b", []));

    private Task<IntercompanyRunWorkflowDto> AdvanceAsync(string to, int version) =>
        new AdvanceIntercompanyRunCommandHandler(_f.Access, _f.Workflows, _sender.Object, _f.Harness.Runs, _clock.Object, _f.Harness.CurrentUser.Object, _f.Harness.UnitOfWork.Object)
            .Handle(new(_f.Run.Id) { To = to, ExpectedVersion = version }, default);

    private Task<IntercompanyRunWorkflowDto> ReopenAsync(int version) =>
        new ReopenIntercompanyRunCommandHandler(_f.Access, _f.Workflows, _f.Harness.Runs, _f.Harness.CurrentUser.Object, _f.Harness.UnitOfWork.Object)
            .Handle(new(_f.Run.Id) { Reason = "The auditor asked for it", ExpectedVersion = version }, default);

    private Task<IntercompanyManualAdjustmentDto> CreateAsync(params IntercompanyManualLineInput[] lines) =>
        new CreateIntercompanyManualAdjustmentCommandHandler(_f.Access, _f.Workflows, _f.Scope, _f.Manual, _f.Harness.UnitOfWork.Object, _f.Mapper)
            .Handle(new(_f.Run.Id) { Reference = "ADJ-1", Reason = "Year end correction", Lines = lines }, default);

    private Task<IntercompanyManualAdjustmentDto> VoidAsync(Guid id) =>
        new VoidIntercompanyManualAdjustmentCommandHandler(_f.Access, _f.Workflows, _f.Manual, _f.Harness.UnitOfWork.Object, _f.Mapper)
            .Handle(new(id), default);
}
