// <copyright file="NoBudgetConfiguredGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Buying.Requisitions;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class NoBudgetConfiguredGatewayTests
{
    private static readonly DateTime Moment = new(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task Check_ReportsTheRequestedAmountAndNeverAnOverrun()
    {
        var clock = new Mock<IDateTimeProvider>();
        clock.SetupGet(c => c.UtcNow).Returns(Moment);
        var amounts = new Dictionary<string, decimal>(StringComparer.Ordinal) { ["a"] = 30m, ["b"] = 12.5m };

        var check = await new NoBudgetConfiguredGateway(clock.Object).CheckAsync(amounts, "CHF", 2027, excludeRequisitionId: null, CancellationToken.None);

        Assert.Equal(("CHF", 2027, RequisitionBudgetCheck.Warning, 42.5m, -42.5m), (check.Currency, check.FiscalYear, check.EnforcementPolicy, check.RequestedAmount, check.ProjectedResidual));
        Assert.Equal((false, false, false, 0m, Moment), (check.IsOverBudget, check.Blocks, check.HasConfiguredBudget, check.OverageAmount, check.CheckedAt));
        Assert.Equal((0m, 0m, 0m, 0m), (check.AllocatedBudget, check.ActualSpent, check.CommittedAmount, check.ResidualAvailable));
    }

    [Fact]
    public async Task Check_NullAmounts_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new NoBudgetConfiguredGateway(Mock.Of<IDateTimeProvider>()).CheckAsync(null!, "EUR", 2026, null, CancellationToken.None));
}
