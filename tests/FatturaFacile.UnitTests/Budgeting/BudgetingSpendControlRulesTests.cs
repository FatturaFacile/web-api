// <copyright file="BudgetingSpendControlRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Domain.Budgeting;

namespace FatturaFacile.UnitTests.Budgeting;

/// <summary>The figures of the commitments, overrides and availability, and the form rules of the spend control.</summary>
public sealed class BudgetingSpendControlRulesTests
{
    [Fact]
    public void OpenAmount_IsWhatIsNeitherConsumedNorReleased()
    {
        var commitment = new BudgetCommitment { Amount = 100m, ConsumedAmount = 30m, ReleasedAmount = 20m };

        Assert.Equal(50m, commitment.OpenAmount);
        commitment.ConsumedAmount = 200m;
        Assert.Equal(0m, commitment.OpenAmount);
        commitment.ConsumedAmount = 0m;
        commitment.Status = BudgetCommitmentStatuses.Released;
        Assert.Equal(0m, commitment.OpenAmount);
    }

    [Fact]
    public void RemainingAmount_OfAnOverride_NeverGoesNegative()
    {
        var value = new BudgetOverride();

        Assert.Equal(0m, value.RemainingAmount);
        value.ApprovedAmount = 100m;
        value.ConsumedAmount = 40m;
        Assert.Equal(60m, value.RemainingAmount);
    }

    [Fact]
    public void Availability_SubtractsActualsAndCommitments()
    {
        var figures = new SpendAvailability(null, 2026, HasBudget: true, "EUR", 1000m, 250m, 250m);

        Assert.Equal(500m, figures.Available);
        Assert.Equal(50m, figures.UtilizationPercent);
        Assert.Null((figures with { Budget = 0m }).UtilizationPercent);
    }

    [Fact]
    public void Validators_RefuseEmptyAndShortPayloads()
    {
        var rule = new CreateBudgetSpendRuleCommandValidator().Validate(new CreateBudgetSpendRuleCommand());
        var request = new RequestBudgetOverrideCommandValidator().Validate(new RequestBudgetOverrideCommand
        {
            Scope = new("allowance"),
            RequestedAmount = new(1m),
            Reason = new("no"),
        });
        var update = new UpdateBudgetSpendRuleCommandValidator().Validate(new UpdateBudgetSpendRuleCommand { Id = Guid.Empty });

        Assert.Equal(5, rule.Errors.Count);
        Assert.Equal("reason", Assert.Single(request.Errors).PropertyName);
        Assert.True(update.IsValid);
    }
}
