// <copyright file="GetBillingPlanQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.BillingPlans;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.BillingPlanHarness;

namespace FatturaFacile.UnitTests.Application.Sales.BillingPlans;

public sealed class GetBillingPlanQueryHandlerTests
{
    private readonly BillingPlanHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.GetHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public Task Handle_AnUnknownPlan_IsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.GetHandler().Handle(new GetBillingPlanQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_ReturnsThePlanWithItsItemsInOrder()
    {
        var (plan, _) = _harness.AddPlan(_harness.AddBillableOrder(), (400m, 20), (600m, 5));
        _ = _harness.AddPlan(_harness.AddBillableOrder(), (50m, 1));

        var dto = await _harness.GetHandler().Handle(new GetBillingPlanQuery(plan.Id), CancellationToken.None);

        Assert.Equal((plan.Id, 1000m), (dto.Id, dto.TotalAmount));
        Assert.Equal([Day(5), Day(20)], dto.Items.Select(i => i.TargetDate));
    }
}
