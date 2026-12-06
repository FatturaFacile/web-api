// <copyright file="ReceivableItemCommandHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Items;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Items;

public sealed class ReceivableItemCommandHandlersTests
{
    private static readonly DateOnly Day = SalesFixtures.Today;
    private readonly ReceivablesCoreScenario _scenario = new();

    private ReceivablesHarness Harness => _scenario.Harness;

    [Fact]
    public Task Dispute_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => DisputeHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Dispute_MarksTheItemDisputedAndReturnsItsDetailWithTheAllocations()
    {
        GiveRole(TenantRoles.Owner);
        var item = _scenario.AddItem(100m);
        _ = _scenario.AddSettlement(item, "payment", ReceivableSettlement.OriginManual, 10m);
        item.ApplyBalance(90m, ReceivableStatus.PartiallyPaid, null);

        var dto = await DisputeHandler().Handle(Dispute(item.Id, true, "Wrong price"), CancellationToken.None);

        Assert.Equal((item.Id, "disputed", "Wrong price"), (dto.Id, dto.Status, dto.DisputeReason));
        Assert.Single(dto.Allocations!);
    }

    [Fact]
    public async Task Dispute_ClearsTheDisputeAgain()
    {
        GiveRole(CreditManagerGuard.SalesManagerRole);
        var item = _scenario.AddItem(100m);
        _ = await DisputeHandler().Handle(Dispute(item.Id, true, "Wrong price"), CancellationToken.None);

        var dto = await DisputeHandler().Handle(Dispute(item.Id, false, null), CancellationToken.None);

        Assert.Equal(("open", null), (dto.Status, dto.DisputeReason));
        Assert.Empty(dto.Allocations!);
    }

    [Fact]
    public async Task Dispute_WithoutTheFlagClearsTheDispute()
    {
        GiveRole(TenantRoles.Admin);
        var item = _scenario.AddItem(100m);
        _ = await DisputeHandler().Handle(Dispute(item.Id, true, "Wrong price"), CancellationToken.None);

        var dto = await DisputeHandler().Handle(new DisputeReceivableItemCommand(item.Id), CancellationToken.None);

        Assert.Equal("open", dto.Status);
    }

    [Fact]
    public async Task Dispute_UnknownItem_IsNotFound()
    {
        GiveRole(TenantRoles.Owner);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => DisputeHandler().Handle(Dispute(Guid.NewGuid(), true, "x"), CancellationToken.None));
    }

    [Fact]
    public async Task Dispute_ASettledItem_IsRefused()
    {
        GiveRole(TenantRoles.Owner);
        var item = _scenario.AddItem(100m);
        item.ApplyBalance(0m, ReceivableStatus.Paid, null);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => DisputeHandler().Handle(Dispute(item.Id, true, "x"), CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("receivable_item_id"));
    }

    [Fact]
    public async Task Dispute_ByANonManager_IsForbidden()
    {
        GiveRole("sales");
        var item = _scenario.AddItem(100m);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => DisputeHandler().Handle(Dispute(item.Id, true, "x"), CancellationToken.None));

        Assert.Equal("open", item.Status);
    }

    [Fact]
    public Task Allocate_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => AllocateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Allocate_AppliesEveryLineAndReturnsTheAllocationsAndTheTouchedItems()
    {
        GiveRole(TenantRoles.Accountant);
        var first = _scenario.AddItem(100m, sequence: 1);
        var second = _scenario.AddItem(50m, sequence: 2);

        var result = await AllocateHandler().Handle(
            Allocate(
                new AllocationLineInput(first.Id, " payment ", 40m, Day, null, "REF", "note"),
                new AllocationLineInput(first.Id, "discount", 10m, Day, null, null, null),
                new AllocationLineInput(second.Id, "write_off", 50m, Day, null, null, null)),
            CancellationToken.None);

        Assert.Equal(["payment", "discount", "write_off"], result.Allocations.Select(a => a.SourceType));
        Assert.Equal((50m, 0m), (first.OpenAmount, second.OpenAmount));
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(["partially_paid", "written_off"], result.Items.OrderBy(i => i.Sequence).Select(i => i.Status));
        Assert.All(result.Allocations, a => Assert.Equal(Harness.UserId, a.AllocatedBy));
    }

    [Fact]
    public async Task Allocate_AnAmountAboveTheOpenAmount_IsRefused()
    {
        GiveRole(TenantRoles.Owner);
        var item = _scenario.AddItem(100m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => AllocateHandler().Handle(Allocate(Line(item.Id, 100.01m)), CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("amount"));
        Assert.Equal(100m, item.OpenAmount);
    }

    [Fact]
    public async Task Allocate_ASettledItem_IsRefused()
    {
        GiveRole(TenantRoles.Owner);
        var item = _scenario.AddItem(100m);
        _ = await AllocateHandler().Handle(Allocate(Line(item.Id, 100m)), CancellationToken.None);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => AllocateHandler().Handle(Allocate(Line(item.Id, 1m)), CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("receivable_item_id"));
    }

    [Fact]
    public async Task Allocate_UnknownItem_IsNotFound()
    {
        GiveRole(TenantRoles.Owner);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => AllocateHandler().Handle(Allocate(Line(Guid.NewGuid(), 1m)), CancellationToken.None));
    }

    [Fact]
    public async Task Allocate_ByANonManager_IsForbidden()
    {
        GiveRole("viewer");
        var item = _scenario.AddItem(100m);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => AllocateHandler().Handle(Allocate(Line(item.Id, 10m)), CancellationToken.None));

        Assert.Empty(Harness.Settlements.Added);
    }

    [Fact]
    public Task Reverse_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => ReverseHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Reverse_RestoresTheOpenAmountAndStampsTheReversal()
    {
        GiveRole(TenantRoles.Owner);
        var item = _scenario.AddItem(100m);
        var result = await AllocateHandler().Handle(Allocate(Line(item.Id, 40m)), CancellationToken.None);

        var dto = await ReverseHandler().Handle(new ReverseReceivableAllocationCommand(result.Allocations[0].Id), CancellationToken.None);

        Assert.Equal((result.Allocations[0].Id, true), (dto.Id, dto.ReversedAt is not null));
        Assert.Equal((100m, "open"), (item.OpenAmount, item.Status));
    }

    [Fact]
    public async Task Reverse_Twice_IsRefused()
    {
        GiveRole(TenantRoles.Owner);
        var item = _scenario.AddItem(100m);
        var result = await AllocateHandler().Handle(Allocate(Line(item.Id, 40m)), CancellationToken.None);
        var command = new ReverseReceivableAllocationCommand(result.Allocations[0].Id);
        _ = await ReverseHandler().Handle(command, CancellationToken.None);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ReverseHandler().Handle(command, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("allocation"));
    }

    [Fact]
    public async Task Reverse_UnknownAllocation_IsNotFound()
    {
        GiveRole(TenantRoles.Owner);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => ReverseHandler().Handle(new ReverseReceivableAllocationCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Reverse_ASyncMirror_IsRefused()
    {
        GiveRole(TenantRoles.Owner);
        var item = _scenario.AddItem(100m);
        var mirror = _scenario.AddSettlement(item, "payment", ReceivableSettlement.OriginSync, 10m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ReverseHandler().Handle(new ReverseReceivableAllocationCommand(mirror.Id), CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("allocation"));
    }

    [Fact]
    public async Task Reverse_ByANonManager_IsForbidden()
    {
        GiveRole("sales");

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => ReverseHandler().Handle(new ReverseReceivableAllocationCommand(Guid.NewGuid()), CancellationToken.None));
    }

    private static AllocationLineInput Line(Guid item, decimal amount) => new(item, "payment", amount, Day, null, null, null);

    private static AllocateReceivablesCommand Allocate(params AllocationLineInput[] lines) =>
        new() { Allocations = new Optional<IReadOnlyList<AllocationLineInput>?>(lines) };

    private static DisputeReceivableItemCommand Dispute(Guid item, bool disputed, string? reason) =>
        new(item) { Disputed = new Optional<bool?>(disputed), Reason = new Optional<string?>(reason) };

    private void GiveRole(string role) =>
        Harness.Memberships.Items.Add(new TenantMembership(Harness.Tenant.Id, Harness.UserId, role));

    private DisputeReceivableItemCommandHandler DisputeHandler() =>
        new(Harness.Guard, Harness.Reconciler, Harness.Settlements, _scenario.Sales.Calendar.Object);

    private AllocateReceivablesCommandHandler AllocateHandler() =>
        new(Harness.Guard, Harness.Reconciler, Harness.CurrentUser.Object, Harness.Items, _scenario.Sales.Calendar.Object);

    private ReverseReceivableAllocationCommandHandler ReverseHandler() =>
        new(Harness.Guard, Harness.Reconciler, Harness.CurrentUser.Object);
}
