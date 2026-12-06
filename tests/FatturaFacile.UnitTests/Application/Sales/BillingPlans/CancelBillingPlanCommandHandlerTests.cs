// <copyright file="CancelBillingPlanCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.BillingPlans;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.BillingPlans;

public sealed class CancelBillingPlanCommandHandlerTests
{
    private readonly BillingPlanHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.CancelHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public Task Handle_AnUnknownPlan_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.CancelHandler().Handle(new CancelBillingPlanCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_CancelsThePlanAndItsPendingItemsAndKeepsTheInvoicedOnes()
    {
        var (plan, items) = _harness.AddPlan(_harness.AddBillableOrder(), (300m, 0), (300m, 10), (400m, 20));
        var invoice = Guid.NewGuid();
        items[0].MarkInvoiced(invoice, SalesFixtures.Now);

        var dto = await _harness.CancelHandler().Handle(new CancelBillingPlanCommand(plan.Id), CancellationToken.None);

        Assert.Equal((BillingPlanStatuses.Cancelled, null), (plan.Status, plan.NextBillingDate));
        Assert.Equal([BillingPlanStatuses.ItemInvoiced, BillingPlanStatuses.ItemCancelled, BillingPlanStatuses.ItemCancelled], items.Select(i => i.Status));
        Assert.Equal((BillingPlanStatuses.Cancelled, 3), (dto.Status, dto.Items.Count));
        Assert.Equal([BillingPlanStatuses.ItemInvoiced, BillingPlanStatuses.ItemCancelled, BillingPlanStatuses.ItemCancelled], dto.Items.Select(i => i.Status));
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_TheItemsOfAnotherPlanAreUntouched()
    {
        var (plan, _) = _harness.AddPlan(_harness.AddBillableOrder(), (1000m, 0));
        var (other, otherItems) = _harness.AddPlan(_harness.AddBillableOrder(), (500m, 0));

        _ = await _harness.CancelHandler().Handle(new CancelBillingPlanCommand(plan.Id), CancellationToken.None);

        Assert.Equal((BillingPlanStatuses.Active, BillingPlanStatuses.ItemPending), (other.Status, otherItems[0].Status));
    }

    [Theory]
    [InlineData(BillingPlanStatuses.Cancelled)]
    [InlineData(BillingPlanStatuses.Completed)]
    public async Task Handle_APlanThatIsNotActive_IsRefused(string status)
    {
        var (plan, items) = _harness.AddPlan(_harness.AddBillableOrder(), (1000m, 0));
        if (string.Equals(status, BillingPlanStatuses.Cancelled, StringComparison.Ordinal))
        {
            plan.Cancel();
        }
        else
        {
            items[0].MarkInvoiced(Guid.NewGuid(), SalesFixtures.Now);
            plan.RecordBilling(1000m, nextTargetDate: null);
        }

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.CancelHandler().Handle(new CancelBillingPlanCommand(plan.Id), CancellationToken.None));

        Assert.Contains("The billing plan is not active.", error.Errors["status"]);
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
