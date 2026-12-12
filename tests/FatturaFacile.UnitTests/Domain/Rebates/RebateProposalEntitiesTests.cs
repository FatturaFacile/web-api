// <copyright file="RebateProposalEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Rebates;

namespace FatturaFacile.UnitTests.Domain.Rebates;

public sealed class RebateProposalEntitiesTests
{
    private static readonly Guid Agreement = Guid.CreateVersion7();

    private static readonly DateOnly Day = new(2027, 4, 1);

    [Fact]
    public void TheCatalogues_ListEveryAcceptedValue()
    {
        Assert.Equal(["credit_note_request", "charge_invoice", "ap_set_off"], RebateExecutionModes.All);
        Assert.Equal(["invoice", "credit_note", "contribution", "bonus"], RebateSettlementLineTypes.All);
        Assert.Equal(["percentage", "fixed_amount"], RebateDiscountTypes.All);
        Assert.Equal(["active", "scheduled", "expired", "inactive"], RebatePromotionStates.All);
    }

    [Fact]
    public void AProposal_IsADraftWithTheVat_AndOnlyASetOffKeepsTheInvoice()
    {
        var invoice = Guid.CreateVersion7();

        var charge = RebateSettlement.Propose(Agreement, Terms(RebateExecutionModes.ChargeInvoice, invoice), " note ");
        var setOff = RebateSettlement.Propose(Agreement, Terms(RebateExecutionModes.ApSetOff, invoice), notes: null);

        Assert.Equal((RebateSettlementStatuses.Draft, RebateSettlementTypes.SupplierClaim, 50m, 61m, 11m, 22m, 1, true), (charge.Status, charge.SettlementType, charge.Amount, charge.GrossAmount, charge.TaxAmount, charge.TaxRate, charge.Version, charge.IsProposal));
        Assert.Equal(("note", Day), (charge.Notes, charge.SettledOn));
        Assert.Null(charge.PassiveInvoiceId);
        Assert.Equal(invoice, setOff.PassiveInvoiceId);
        Assert.Equal(RebateExecutionModes.ApSetOff, setOff.ExecutionMode);
    }

    [Fact]
    public void AProposal_RefusesAnUnknownModeAndMissingTerms()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RebateSettlement.Propose(Agreement, Terms("other", passiveInvoiceId: null), notes: null));
        Assert.Throws<ArgumentNullException>(() => RebateSettlement.Propose(Agreement, null!, notes: null));
    }

    [Fact]
    public void ADirectSettlement_IsNotAProposal()
    {
        var settlement = new RebateSettlement(Agreement, 10m, "EUR", RebateSettlementTypes.SupplierClaim, creditNoteId: null, Day, notes: null);

        Assert.Equal((false, 1), (settlement.IsProposal, settlement.Version));
        Assert.Null(settlement.ExecutionMode);
        Assert.Null(settlement.GrossAmount);
    }

    [Fact]
    public void TheWorkflow_RaisesTheVersionAtEveryStep_AndRecordsWhoAndWhen()
    {
        var proposal = RebateSettlement.Propose(Agreement, Terms(RebateExecutionModes.ChargeInvoice, passiveInvoiceId: null), notes: null);
        var user = Guid.CreateVersion7();
        var at = new DateTime(2027, 4, 2, 10, 0, 0, DateTimeKind.Utc);
        var document = Guid.CreateVersion7();
        var journal = Guid.CreateVersion7();

        proposal.Submit(at);
        Assert.Equal((RebateSettlementStatuses.PendingApproval, at, 2), (proposal.Status, proposal.SubmittedAt, proposal.Version));
        proposal.Approve(user, at.AddHours(1));
        Assert.Equal((RebateSettlementStatuses.Approved, user, at.AddHours(1), 3), (proposal.Status, proposal.ApprovedBy, proposal.ApprovedAt, proposal.Version));
        proposal.Execute(Day.AddDays(3), document, 61m, journal);
        Assert.Equal((RebateSettlementStatuses.Settled, Day.AddDays(3), document, 61m, journal, 4), (proposal.Status, proposal.SettledOn, proposal.CreditNoteId, proposal.SetOffAmount, proposal.JournalEntryId, proposal.Version));
    }

    [Fact]
    public void ACancelledProposal_RecordsWhen()
    {
        var proposal = RebateSettlement.Propose(Agreement, Terms(RebateExecutionModes.CreditNoteRequest, passiveInvoiceId: null), notes: null);
        var at = new DateTime(2027, 4, 2, 10, 0, 0, DateTimeKind.Utc);

        proposal.Cancel(at);

        Assert.Equal((RebateSettlementStatuses.Cancelled, at, 2), (proposal.Status, proposal.CancelledAt, proposal.Version));
    }

    [Fact]
    public void ASettlementAndALine_TakeTheirTenantAndCompany()
    {
        var tenant = Guid.CreateVersion7();
        var proposal = RebateSettlement.Propose(Agreement, Terms(RebateExecutionModes.CreditNoteRequest, passiveInvoiceId: null), notes: null);
        var line = new RebateSettlementLine(proposal.Id, RebateSettlementLineTypes.Invoice, Guid.CreateVersion7(), " FA-1 ", Day, 10.004m, 1.005m);
        proposal.AssignTenant(tenant);
        proposal.AssignCompany(tenant);
        line.AssignTenant(tenant);
        line.AssignCompany(tenant);

        Assert.Equal((tenant, tenant, tenant, tenant), (proposal.TenantId, proposal.CompanyId, line.TenantId, line.CompanyId));
        Assert.Equal(("FA-1", Day, 10.00m, 1.01m, RebateSettlementLineTypes.Invoice), (line.Reference, line.ReferenceDate, line.NetAmount, line.RebateAmount, line.LineType));
    }

    [Fact]
    public void ALine_RefusesAnUnknownType() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new RebateSettlementLine(Guid.CreateVersion7(), "other", passiveInvoiceId: null, reference: null, referenceDate: null, 1m, 1m));

    [Fact]
    public void AnAccrual_IsProposedThenReopenedOrSettled()
    {
        var accrual = new RebateAccrual(Agreement, Day, 100m, 5m, 5m, 5m, accrualRunId: null);
        var settlement = Guid.CreateVersion7();

        accrual.Propose(settlement);
        Assert.Equal((RebateAccrualStatuses.Proposed, settlement, false), (accrual.Status, accrual.SettlementId, accrual.IsOpen));
        accrual.Reopen();
        Assert.Equal((RebateAccrualStatuses.Accrued, true), (accrual.Status, accrual.IsOpen));
        Assert.Null(accrual.SettlementId);
        accrual.Propose(settlement);
        accrual.Settle(settlement);
        Assert.Equal(RebateAccrualStatuses.Settled, accrual.Status);
    }

    [Fact]
    public void AnAgreement_RaisesItsLockVersionApartFromItsVersion()
    {
        var agreement = new RebateAgreement("C", "N", new RebateAgreementTerms { ContactId = Agreement, StartsOn = Day, EndsOn = Day.AddDays(30) });

        agreement.TakeLock();
        agreement.TakeLock();

        Assert.Equal((2, 1), (agreement.LockVersion, agreement.Version));
    }

    [Fact]
    public void APromotion_IsSwitchedOn_AndItsStateFollowsTheDay()
    {
        var promotion = new RebatePromotion(" PROMO-1 ", " Spring ", PromotionTerms());
        var tenant = Guid.CreateVersion7();
        promotion.AssignTenant(tenant);
        promotion.AssignCompany(tenant);

        Assert.Equal(("PROMO-1", "Spring", true, 15m, tenant, tenant), (promotion.Code, promotion.Name, promotion.IsActive, promotion.DiscountValue, promotion.TenantId, promotion.CompanyId));
        Assert.Equal(RebatePromotionStates.Scheduled, promotion.StateOn(Day.AddDays(-1)));
        Assert.Equal(RebatePromotionStates.Active, promotion.StateOn(Day));
        Assert.Equal(RebatePromotionStates.Active, promotion.StateOn(Day.AddDays(9)));
        Assert.Equal(RebatePromotionStates.Expired, promotion.StateOn(Day.AddDays(10)));
        promotion.SetActive(active: false);
        Assert.Equal(RebatePromotionStates.Inactive, promotion.StateOn(Day));
    }

    [Fact]
    public void APromotion_CanBeRenamedRecodedAndRedefined()
    {
        var promotion = new RebatePromotion("A", "B", PromotionTerms());
        var product = Guid.CreateVersion7();
        var customer = Guid.CreateVersion7();

        promotion.Recode("C");
        promotion.Rename("D");
        promotion.Redefine(new RebatePromotionTerms(RebateDiscountTypes.FixedAmount, 4m, product, customer, 3m, Day, Day.AddDays(1), " n "));

        Assert.Equal(("C", "D", RebateDiscountTypes.FixedAmount, 4m, product, customer, 3m, "n"), (promotion.Code, promotion.Name, promotion.DiscountType, promotion.DiscountValue, promotion.ProductId, promotion.ContactId, promotion.MinQuantity, promotion.Notes));
    }

    [Fact]
    public void APromotion_RefusesBadValues()
    {
        Assert.Throws<ArgumentException>(() => new RebatePromotion(" ", "B", PromotionTerms()));
        Assert.Throws<ArgumentException>(() => new RebatePromotion("A", " ", PromotionTerms()));
        Assert.Throws<ArgumentNullException>(() => new RebatePromotion("A", "B", null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RebatePromotion("A", "B", PromotionTerms() with { DiscountType = "other" }));
        Assert.Throws<ArgumentNullException>(() => new RebatePromotion("A", "B", PromotionTerms()).Redefine(null!));
    }

    private static RebateProposalTerms Terms(string mode, Guid? passiveInvoiceId) => new(50m, 22m, 11.004m, "EUR", mode, passiveInvoiceId, Day);

    private static RebatePromotionTerms PromotionTerms() => new(RebateDiscountTypes.Percentage, 15m, ProductId: null, ContactId: null, MinQuantity: null, Day, Day.AddDays(9), Notes: null);
}
