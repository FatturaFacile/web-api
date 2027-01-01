// <copyright file="RequisitionBudgetCheckTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Buying.Requisitions;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RequisitionBudgetCheckTests
{
    private static readonly DateTime Moment = new(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(true, RequisitionBudgetCheck.HardBlock, true)]
    [InlineData(true, RequisitionBudgetCheck.Warning, false)]
    [InlineData(false, RequisitionBudgetCheck.HardBlock, false)]
    public void Blocks_NeedsAnOverrunUnderAHardBlock(bool overBudget, string policy, bool expected) =>
        Assert.Equal(expected, Check(overBudget, policy).Blocks);

    [Fact]
    public void ToSnapshot_SerializesEveryFigure()
    {
        using var document = JsonDocument.Parse(Check(overBudget: true, RequisitionBudgetCheck.Warning).ToSnapshot());

        var root = document.RootElement;
        Assert.Equal("EUR", root.GetProperty("currency").GetString());
        Assert.Equal(2026, root.GetProperty("fiscal_year").GetInt32());
        Assert.True(root.GetProperty("is_over_budget").GetBoolean());
        Assert.Equal(25m, root.GetProperty("overage_amount").GetDecimal());
    }

    private static RequisitionBudgetCheck Check(bool overBudget, string policy) =>
        new("EUR", 2026, policy, 100m, 50m, 25m, 25m, 50m, -25m, overBudget, 25m, HasConfiguredBudget: true, Moment);
}
