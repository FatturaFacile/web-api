// <copyright file="RebateAccrualEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Rebates;

namespace FatturaFacile.UnitTests.Domain.Rebates;

public sealed class RebateAccrualEntitiesTests
{
    private static readonly Guid Agreement = Guid.CreateVersion7();

    [Fact]
    public void TheCatalogues_ListEveryAcceptedValue()
    {
        Assert.Equal(["accrued", "proposed", "settled", "reversed"], RebateAccrualStatuses.All);
        Assert.Equal(["posted", "reversed"], RebateAccrualRunStatuses.All);
        Assert.Equal(["draft", "pending_approval", "approved", "settled", "cancelled"], RebateSettlementStatuses.All);
        Assert.Equal(["credit_note_draft", "supplier_claim"], RebateSettlementTypes.All);
    }

    [Fact]
    public void AnAccrual_StartsAccrued_AndIsSettledOrReversedOnce()
    {
        var accrual = new RebateAccrual(Agreement, new DateOnly(2027, 3, 31), 1000m, 30m, 20m, 2m, accrualRunId: null);
        var tenant = Guid.CreateVersion7();
        accrual.AssignTenant(tenant);
        accrual.AssignCompany(tenant);
        accrual.LinkJournalEntry(tenant);

        Assert.Equal((RebateAccrualStatuses.Accrued, true, tenant, tenant, tenant), (accrual.Status, accrual.IsOpen, accrual.TenantId, accrual.CompanyId, accrual.JournalEntryId));
        Assert.Equal((1000m, 30m, 20m, 2m), (accrual.BaseAmount, accrual.CumulativeRebate, accrual.RebateAmount, accrual.AppliedRatePercent));

        var settlement = Guid.CreateVersion7();
        accrual.Settle(settlement);
        Assert.Equal((RebateAccrualStatuses.Settled, false, settlement), (accrual.Status, accrual.IsOpen, accrual.SettlementId));

        var other = new RebateAccrual(Agreement, new DateOnly(2027, 3, 31), 0m, 0m, 1m, appliedRatePercent: null, Guid.CreateVersion7());
        other.Reverse();
        Assert.Equal((RebateAccrualStatuses.Reversed, false), (other.Status, other.IsOpen));
        Assert.NotNull(other.AccrualRunId);
    }

    [Fact]
    public void ARun_RecordsItsResult_AndIsReversedWithAReason()
    {
        var run = new RebateAccrualRun(Agreement, new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31));
        var tenant = Guid.CreateVersion7();
        run.AssignTenant(tenant);
        run.AssignCompany(tenant);
        run.Record(1000m, 30m, 20m, tenant);

        Assert.Equal((RebateAccrualRunStatuses.Posted, true, 1000m, 30m, 20m, tenant), (run.Status, run.IsPosted, run.BaseAmount, run.CumulativeRebate, run.DeltaAmount, run.JournalEntryId));
        Assert.Equal((tenant, tenant), (run.TenantId, run.CompanyId));

        var at = new DateTime(2027, 4, 1, 8, 0, 0, DateTimeKind.Utc);
        run.Reverse(at, " Wrong period ", tenant);

        Assert.Equal((RebateAccrualRunStatuses.Reversed, false, at, "Wrong period", tenant), (run.Status, run.IsPosted, run.ReversedAt, run.ReversalReason, run.ReversalJournalEntryId));
        Assert.Throws<ArgumentException>(() => run.Reverse(at, " ", reversalJournalEntryId: null));
    }

    [Fact]
    public void ALine_KeepsTheSignedAmountOfTheInvoice()
    {
        var line = new RebateAccrualLine(Guid.CreateVersion7(), Guid.CreateVersion7(), "FA-1", "TD04", new DateOnly(2027, 3, 5), -10m);
        var tenant = Guid.CreateVersion7();
        line.AssignTenant(tenant);
        line.AssignCompany(tenant);

        Assert.Equal(("FA-1", "TD04", -10m, tenant, tenant), (line.InvoiceNumber, line.DocumentType, line.NetAmount, line.TenantId, line.CompanyId));
        Assert.Equal(new DateOnly(2027, 3, 5), line.InvoiceDate);
    }

    [Fact]
    public void ASettlement_IsSettledAndRounded_AndRefusesUnknownValues()
    {
        var settlement = new RebateSettlement(Agreement, 10.005m, "EUR", RebateSettlementTypes.CreditNoteDraft, Guid.CreateVersion7(), new DateOnly(2027, 4, 1), " note ");
        var tenant = Guid.CreateVersion7();
        settlement.AssignTenant(tenant);
        settlement.AssignCompany(tenant);

        Assert.Equal((10.01m, "EUR", RebateSettlementStatuses.Settled, "note", tenant, tenant), (settlement.Amount, settlement.Currency, settlement.Status, settlement.Notes, settlement.TenantId, settlement.CompanyId));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RebateSettlement(Agreement, 1m, "EUR", "other", creditNoteId: null, new DateOnly(2027, 4, 1), notes: null));
        Assert.Throws<ArgumentException>(() => new RebateSettlement(Agreement, 1m, " ", RebateSettlementTypes.SupplierClaim, creditNoteId: null, new DateOnly(2027, 4, 1), notes: null));
    }

    [Fact]
    public void AContribution_MovesFromPlannedToAccruedToSettled_AndBackWhenReleased()
    {
        var contribution = new RebateContribution(Agreement, RebateContributionKinds.Marketing, "Flyer", 100m, new DateOnly(2027, 2, 1));
        var accrual = Guid.CreateVersion7();

        contribution.Accrue(accrual);
        Assert.Equal((RebateContributionStatuses.Accrued, accrual, false), (contribution.Status, contribution.AccrualId, contribution.IsPlanned));

        contribution.Settle();
        Assert.Equal(RebateContributionStatuses.Settled, contribution.Status);

        contribution.Release();
        Assert.Equal((RebateContributionStatuses.Planned, null, true), (contribution.Status, contribution.AccrualId, contribution.IsPlanned));
    }
}
