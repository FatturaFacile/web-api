// <copyright file="ReceivablesCoreProjectionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Core;

public sealed class ReceivablesCoreProjectionTests
{
    private static readonly DateOnly Day = SalesFixtures.Today;
    private readonly ReceivablesCoreScenario _scenario = new();

    [Fact]
    public void Limit_IsProjectedWithItsInsuredCover()
    {
        var limit = _scenario.AddLimit(1000m, CreditReactionPolicy.BlockOrder, insured: 400m, maxOverdueDays: 15);

        var dto = ReceivableProjection.ToDto(limit);

        Assert.Equal((limit.Id, _scenario.Customer, "EUR", 1000m, 400m, 400m), (dto.Id, dto.CustomerId, dto.Currency, dto.GrantedLimit, dto.InsuredLimit, dto.InsuredCover));
        Assert.Equal(("block_order", 15, true, limit.ValidFrom), (dto.ReactionPolicy, dto.MaxOverdueDays, dto.IsActive, dto.ValidFrom));
    }

    [Fact]
    public void Override_AndProfile_AreProjected()
    {
        var creditOverride = _scenario.AddOverride("order");
        var profile = new CustomerCreditProfile(_scenario.Customer);
        profile.SetHold(hold: true, "Manual");

        var overrideDto = ReceivableProjection.ToDto(creditOverride);
        var profileDto = ReceivableProjection.ToDto(profile);

        Assert.Equal((creditOverride.Id, "order", "Key account", _scenario.Harness.UserId), (overrideDto.Id, overrideDto.Scope, overrideDto.Reason, overrideDto.AuthorizedBy));
        Assert.Equal((_scenario.Customer, true, "Manual", CreditStatuses.Good), (profileDto.CustomerId, profileDto.IsCreditHold, profileDto.HoldReason, profileDto.CreditStatus));
    }

    [Fact]
    public void Decision_AndExposure_AreProjected()
    {
        var decision = new CreditDecision(CreditOutcome.Block, [CreditBreach.OverLimit], "Over", 150m, 100m, Overridden: false, CreditReactionPolicy.BlockOrder);
        var exposure = new CreditExposure(1m, 2m, 3m, 4m, 5m, 6m, 7, 8);

        var decisionDto = ReceivableProjection.ToDto(decision);
        var exposureDto = ReceivableProjection.ToDto(exposure);
        var open = ReceivableProjection.ToDto(decision with { ReactionPolicy = null });

        Assert.Equal(("block", "Over", 150m, 100m, "block_order"), (decisionDto.Outcome, decisionDto.Reason, decisionDto.Exposure, decisionDto.Limit, decisionDto.ReactionPolicy));
        Assert.Null(open.ReactionPolicy);
        Assert.Equal((1m, 2m, 3m, 4m, 5m, 6m, 7, 8), (exposureDto.OpenInvoices, exposureDto.UnbilledDeliveryNotes, exposureDto.ConfirmedOrders, exposureDto.UnreconciledPayments, exposureDto.TotalExposure, exposureDto.OverdueAmount, exposureDto.OverdueItems, exposureDto.MaxDaysPastDue));
    }

    [Fact]
    public void Item_IsProjectedWithOrWithoutItsAllocations()
    {
        var item = _scenario.AddItem(100m, Day.AddDays(-4));
        item.ApplyBalance(60m, ReceivableStatus.PartiallyPaid, Day);
        var settlement = _scenario.AddSettlement(item, "payment", ReceivableSettlement.OriginManual, 40m);

        var bare = ReceivableProjection.ToDto(item, Day, allocations: null);
        var full = ReceivableProjection.ToDto(item, Day, [settlement]);

        Assert.Equal((100m, 60m, 40m, 4, "overdue", "partially_paid"), (bare.OriginalAmount, bare.OpenAmount, bare.SettledAmount, bare.DaysPastDue, bare.Status, bare.StoredStatus));
        Assert.Null(bare.Allocations);
        var allocation = Assert.Single(full.Allocations!);
        Assert.Equal((settlement.Id, 40m, "payment", ReceivableSettlement.OriginManual), (allocation.Id, allocation.Amount, allocation.SourceType, allocation.Origin));
        Assert.Equal(settlement.Id, ReceivableProjection.ToDto(settlement).Id);
    }

    [Fact]
    public void ProvisionPosting_ParsesItsBreakdown()
    {
        var posting = new ReceivableProvisionPosting(Day, "EUR", 10m, 4m);
        var without = ReceivableProjection.ToDto(posting);
        posting.SetBreakdown(/*lang=json,strict*/ """[{"bucket":"1_30"}]""");
        var with = ReceivableProjection.ToDto(posting);

        Assert.Null(without.Breakdown);
        Assert.Equal(("EUR", 6m, 1), (with.Currency, with.AdjustmentAmount, with.Breakdown!.Value.GetArrayLength()));
    }

    [Fact]
    public void LedgerEntry_AndMovement_AreProjected()
    {
        var entry = _scenario.AddFreePayment(30m);
        var movement = new LedgerMovement(Day, ValueDate: null, "document", "invoice", "INV-1", ReceivableItemId: null, AllocationId: null, "EUR", 10m, 0m, DueDate: null, Status: null, 10m);

        var entryDto = ReceivableProjection.ToDto(entry);
        var movementDto = ReceivableProjection.ToDto(movement);

        Assert.Equal((entry.EntryNumber, "payment", 30m, 0m, "cleared"), (entryDto.EntryNumber, entryDto.EntryType, entryDto.CreditAmount, entryDto.OutstandingAmount, entryDto.Status));
        Assert.Equal((Day, Day, Guid.Empty, string.Empty, 10m), (movementDto.Date, movementDto.ValueDate, movementDto.ReceivableItemId, movementDto.Status, movementDto.Balance));
    }

    [Fact]
    public void Projections_RejectNullInput()
    {
        _ = Assert.Throws<ArgumentNullException>(() => ReceivableProjection.ToDto((CreditLimit)null!));
        _ = Assert.Throws<ArgumentNullException>(() => ReceivableProjection.ToDto((CustomerCreditOverride)null!));
        _ = Assert.Throws<ArgumentNullException>(() => ReceivableProjection.ToDto((CustomerCreditProfile)null!));
        _ = Assert.Throws<ArgumentNullException>(() => ReceivableProjection.ToDto((CreditDecision)null!));
        _ = Assert.Throws<ArgumentNullException>(() => ReceivableProjection.ToDto((CreditExposure)null!));
        _ = Assert.Throws<ArgumentNullException>(() => ReceivableProjection.ToDto((ReceivableSettlement)null!));
        _ = Assert.Throws<ArgumentNullException>(() => ReceivableProjection.ToDto(null!, Day, allocations: null));
        _ = Assert.Throws<ArgumentNullException>(() => ReceivableProjection.ToDto((ReceivableProvisionPosting)null!));
        _ = Assert.Throws<ArgumentNullException>(() => ReceivableProjection.ToDto((CustomerLedgerEntry)null!));
        _ = Assert.Throws<ArgumentNullException>(() => ReceivableProjection.ToDto((LedgerMovement)null!));
    }
}
