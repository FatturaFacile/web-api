// <copyright file="PurchaseOrderProcurementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class PurchaseOrderProcurementTests
{
    private const string EmptyJson = "{}";

    private static readonly DateOnly Day = new(2026, 12, 1);
    private static readonly DateTime Moment = new(2026, 12, 2, 9, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void New_StartsWithTheProcurementDefaults()
    {
        var order = NewOrder();

        Assert.Equal((PurchaseOrder.StandardOrderType, 1m, PurchaseOrder.EmptyShippingAddress), (order.OrderType, order.ExchangeRate, order.ShippingAddress));
        Assert.False(order.IsLocked);
        Assert.False(order.IsBudgetEncumbered);
        Assert.Equal(0m, order.BudgetCommittedAmount);
        Assert.Null(order.PoNumber);
        Assert.Null(order.ExpectedDeliveryDate);
        Assert.Null(order.SubmittedAt);
        Assert.Null(order.ApprovedAt);
        Assert.Null(order.ApprovedBy);
        Assert.Null(order.SentAt);
    }

    [Theory]
    [InlineData("standard")]
    [InlineData("blanket_release")]
    [InlineData("subcontract")]
    public void SetOrderType_AcceptsAKnownType(string type)
    {
        var order = NewOrder();

        order.SetOrderType(type);

        Assert.Equal(type, order.OrderType);
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("")]
    [InlineData("STANDARD")]
    public void SetOrderType_RejectsAnUnknownType(string type)
    {
        var order = NewOrder();

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => order.SetOrderType(type));

        Assert.Equal(PurchaseOrder.StandardOrderType, order.OrderType);
    }

    [Fact]
    public void SetExchange_RoundsTheRateToSixDecimalsAwayFromZero()
    {
        var order = NewOrder();

        order.SetExchange(1.2345675m, day: null, source: null);

        Assert.Equal(1.234568m, order.ExchangeRate);
    }

    [Fact]
    public void SetExchange_RoundsDownBelowTheMidpoint()
    {
        var order = NewOrder();

        order.SetExchange(1.2345674m, day: null, source: null);

        Assert.Equal(1.234567m, order.ExchangeRate);
    }

    [Fact]
    public void SetExchange_StoresTheDayAndTheTrimmedSource()
    {
        var order = NewOrder();

        order.SetExchange(0.95m, Day, " ecb ");

        Assert.Equal((0.95m, (DateOnly?)Day, "ecb"), (order.ExchangeRate, order.ExchangeRateDate, order.ExchangeRateSource));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SetExchange_StoresABlankSourceAsNull(string? source)
    {
        var order = NewOrder();
        order.SetExchange(1m, day: null, source: "manual");

        order.SetExchange(1m, day: null, source: source);

        Assert.Null(order.ExchangeRateSource);
        Assert.Null(order.ExchangeRateDate);
    }

    [Fact]
    public void SetExchange_RejectsASourceThatIsTooLong()
    {
        var order = NewOrder();

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => order.SetExchange(1m, day: null, source: new string('s', PurchaseOrder.SourceMaxLength + 1)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void SetExchange_RejectsARateThatIsNotPositive(int rate)
    {
        var order = NewOrder();

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => order.SetExchange(rate, day: null, source: null));

        Assert.Equal(1m, order.ExchangeRate);
    }

    [Fact]
    public void SetDimensions_StoresTheFourIdentifiers()
    {
        var order = NewOrder();
        var (branch, department, costCenter, project) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        order.SetDimensions(branch, department, costCenter, project);

        Assert.Equal((branch, department, costCenter, project), (order.BranchId, order.DepartmentId, order.CostCenterId, order.ProjectId));
    }

    [Fact]
    public void SetDimensions_ClearsTheIdentifiersWithNull()
    {
        var order = NewOrder();
        order.SetDimensions(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        order.SetDimensions(branchId: null, departmentId: null, costCenterId: null, projectId: null);

        Assert.Null(order.BranchId);
        Assert.Null(order.DepartmentId);
        Assert.Null(order.CostCenterId);
        Assert.Null(order.ProjectId);
    }

    [Fact]
    public void SetCommercialTerms_StoresTheTrimmedTermsAndTheAddress()
    {
        var order = NewOrder();

        order.SetCommercialTerms(" NET30 ", " EXW ", /*lang=json,strict*/ "[{\"city\":\"Lugano\"}]");

        Assert.Equal(("NET30", "EXW", /*lang=json,strict*/ "[{\"city\":\"Lugano\"}]"), (order.PaymentTermsCode, order.Incoterms, order.ShippingAddress));
    }

    [Fact]
    public void SetCommercialTerms_StoresBlankTermsAsNull()
    {
        var order = NewOrder();
        order.SetCommercialTerms("NET30", "EXW", EmptyJson);

        order.SetCommercialTerms(paymentTermsCode: " ", incoterms: null, shippingAddressJson: EmptyJson);

        Assert.Null(order.PaymentTermsCode);
        Assert.Null(order.Incoterms);
    }

    [Fact]
    public void SetCommercialTerms_AcceptsAPaymentCodeOfFiftyCharacters()
    {
        var order = NewOrder();
        var code = new string('p', PurchaseOrder.PaymentTermsCodeMaxLength);

        order.SetCommercialTerms(code, incoterms: null, shippingAddressJson: EmptyJson);

        Assert.Equal(code, order.PaymentTermsCode);
    }

    [Fact]
    public void SetCommercialTerms_RejectsAPaymentCodeThatIsTooLong()
    {
        var order = NewOrder();

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => order.SetCommercialTerms(new string('p', PurchaseOrder.PaymentTermsCodeMaxLength + 1), incoterms: null, shippingAddressJson: EmptyJson));
    }

    [Fact]
    public void SetCommercialTerms_RejectsAnIncotermThatIsTooLong()
    {
        var order = NewOrder();

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => order.SetCommercialTerms(paymentTermsCode: null, new string('i', PurchaseOrder.SourceMaxLength + 1), shippingAddressJson: EmptyJson));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void SetCommercialTerms_RejectsABlankAddress(string json)
    {
        var order = NewOrder();

        _ = Assert.Throws<ArgumentException>(() => order.SetCommercialTerms(paymentTermsCode: null, incoterms: null, shippingAddressJson: json));
    }

    [Fact]
    public void SetCommercialTerms_RejectsANullAddress()
    {
        var order = NewOrder();

        _ = Assert.Throws<ArgumentNullException>(() => order.SetCommercialTerms(paymentTermsCode: null, incoterms: null, shippingAddressJson: null!));
    }

    [Fact]
    public void LinkSources_StoresTheContractAndTheRequisition()
    {
        var order = NewOrder();
        var (contract, requisition) = (Guid.NewGuid(), Guid.NewGuid());

        order.LinkSources(contract, requisition);

        Assert.Equal((contract, requisition), (order.SupplierContractId, order.PurchaseRequisitionId));
    }

    [Fact]
    public void LinkSources_ClearsTheLinksWithNull()
    {
        var order = NewOrder();
        order.LinkSources(Guid.NewGuid(), Guid.NewGuid());

        order.LinkSources(supplierContractId: null, purchaseRequisitionId: null);

        Assert.Null(order.SupplierContractId);
        Assert.Null(order.PurchaseRequisitionId);
    }

    [Fact]
    public void MirrorPoNumber_CopiesTheOrderNumber()
    {
        var order = NewOrder();

        order.MirrorPoNumber();

        Assert.Equal("PO-1", order.PoNumber);
    }

    [Fact]
    public void MarkSubmitted_RecordsTheMoment()
    {
        var order = NewOrder();

        order.MarkSubmitted(Moment);

        Assert.Equal(Moment, order.SubmittedAt);
    }

    [Fact]
    public void SetDeliveryDueDate_AlsoSetsTheExpectedDeliveryDate()
    {
        var order = NewOrder();

        order.SetDeliveryDueDate(Day);

        Assert.Equal((DateOnly?)Day, order.DeliveryDueDate);
        Assert.Equal((DateOnly?)Day, order.ExpectedDeliveryDate);
    }

    [Fact]
    public void SetDeliveryDueDate_ClearsBothDatesWithNull()
    {
        var order = NewOrder();
        order.SetDeliveryDueDate(Day);

        order.SetDeliveryDueDate(null);

        Assert.Null(order.DeliveryDueDate);
        Assert.Null(order.ExpectedDeliveryDate);
    }

    [Fact]
    public void AssignCompany_StoresAndClearsTheCompany()
    {
        var order = NewOrder();
        var company = Guid.NewGuid();

        order.AssignCompany(company);
        var assigned = order.CompanyId;
        order.AssignCompany(null);

        Assert.Equal((Guid?)company, assigned);
        Assert.Null(order.CompanyId);
    }

    [Fact]
    public void AwaitApproval_MovesToThePendingStatusAndLocks()
    {
        var order = NewOrder();

        order.AwaitApproval();

        Assert.Equal(PurchaseOrderStatus.PendingApproval, order.Status);
        Assert.True(order.IsLocked);
    }

    [Fact]
    public void AwaitApproval_FromAnInvalidStatusThrowsAndDoesNotLock()
    {
        var order = NewOrder();
        ProcurementHarness.ForceStatus(order, PurchaseOrderStatus.Rejected);

        var error = Assert.Throws<BusinessRuleViolationException>(order.AwaitApproval);

        Assert.Equal(PurchaseOrder.InvalidStatusTransitionCode, error.Code);
        Assert.False(order.IsLocked);
        Assert.Equal(PurchaseOrderStatus.Rejected, order.Status);
    }

    [Fact]
    public void Approve_StoresTheApproverAndUnlocks()
    {
        var order = NewOrder();
        var approver = Guid.NewGuid();
        order.AwaitApproval();

        order.Approve(Moment, approver);

        Assert.Equal(PurchaseOrderStatus.Approved, order.Status);
        Assert.False(order.IsLocked);
        Assert.Equal((DateTime?)Moment, order.ApprovedAt);
        Assert.Equal((Guid?)approver, order.ApprovedBy);
    }

    [Fact]
    public void Approve_ByTheSystemLeavesTheApproverEmpty()
    {
        var order = NewOrder();
        order.AwaitApproval();

        order.Approve(Moment, approver: null);

        Assert.Null(order.ApprovedBy);
        Assert.Equal((DateTime?)Moment, order.ApprovedAt);
    }

    [Fact]
    public void Approve_FromAnInvalidStatusThrowsAndKeepsTheApprovalEmpty()
    {
        var order = NewOrder();
        ProcurementHarness.ForceStatus(order, PurchaseOrderStatus.Rejected);

        _ = Assert.Throws<BusinessRuleViolationException>(() => order.Approve(Moment, Guid.NewGuid()));

        Assert.Null(order.ApprovedAt);
        Assert.Null(order.ApprovedBy);
    }

    [Fact]
    public void Reject_MovesToRejectedAndUnlocks()
    {
        var order = NewOrder();
        order.AwaitApproval();

        order.Reject();

        Assert.Equal(PurchaseOrderStatus.Rejected, order.Status);
        Assert.False(order.IsLocked);
    }

    [Fact]
    public void Reject_FromADraftThrows()
    {
        var order = NewOrder();

        _ = Assert.Throws<BusinessRuleViolationException>(order.Reject);

        Assert.Equal(PurchaseOrderStatus.Draft, order.Status);
    }

    [Fact]
    public void MarkSent_MovesToSentAndRecordsTheMoment()
    {
        var order = NewOrder();
        order.AwaitApproval();
        order.Approve(Moment, Guid.NewGuid());

        order.MarkSent(Moment.AddHours(1));

        Assert.Equal(PurchaseOrderStatus.Sent, order.Status);
        Assert.Equal((DateTime?)Moment.AddHours(1), order.SentAt);
    }

    [Fact]
    public void MarkSent_FromAnInvalidStatusThrowsAndRecordsNothing()
    {
        var order = NewOrder();
        order.AwaitApproval();

        _ = Assert.Throws<BusinessRuleViolationException>(() => order.MarkSent(Moment));

        Assert.Null(order.SentAt);
    }

    [Fact]
    public void Cancel_MovesToCancelledUnlocksAndReleasesTheBudget()
    {
        var order = NewOrder();
        order.AwaitApproval();
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.IsBudgetEncumbered), true);
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.BudgetCommittedAmount), 250m);

        order.Cancel();

        Assert.Equal(PurchaseOrderStatus.Cancelled, order.Status);
        Assert.False(order.IsLocked);
        Assert.False(order.IsBudgetEncumbered);
        Assert.Equal(0m, order.BudgetCommittedAmount);
    }

    [Fact]
    public void Cancel_FromAnInvalidStatusThrowsAndKeepsTheBudget()
    {
        var order = NewOrder();
        ProcurementHarness.ForceStatus(order, PurchaseOrderStatus.Closed);
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.BudgetCommittedAmount), 250m);

        _ = Assert.Throws<BusinessRuleViolationException>(order.Cancel);

        Assert.Equal(250m, order.BudgetCommittedAmount);
    }

    [Fact]
    public void ReleaseBudget_ClearsTheCommitment()
    {
        var order = NewOrder();
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.IsBudgetEncumbered), true);
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.BudgetCommittedAmount), 99.5m);

        order.ReleaseBudget();

        Assert.False(order.IsBudgetEncumbered);
        Assert.Equal(0m, order.BudgetCommittedAmount);
    }

    [Fact]
    public void IsEditableDraft_IsTrueForAnUnlockedDraft() => Assert.True(NewOrder().IsEditableDraft());

    [Fact]
    public void IsEditableDraft_IsFalseForALockedDraft()
    {
        var order = NewOrder();
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.IsLocked), true);

        Assert.False(order.IsEditableDraft());
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.PendingApproval)]
    [InlineData(PurchaseOrderStatus.Approved)]
    [InlineData(PurchaseOrderStatus.Sent)]
    [InlineData(PurchaseOrderStatus.Cancelled)]
    public void IsEditableDraft_IsFalseForAnyOtherStatus(string status)
    {
        var order = NewOrder();
        ProcurementHarness.ForceStatus(order, status);

        Assert.False(order.IsEditableDraft());
    }

    private static PurchaseOrder NewOrder() => new(Guid.NewGuid(), "PO-1", Day, "EUR");
}
