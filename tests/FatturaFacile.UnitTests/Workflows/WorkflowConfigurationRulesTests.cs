// <copyright file="WorkflowConfigurationRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Workflows.Delegations;
using FatturaFacile.Application.Workflows.Matrices;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.UnitTests.Workflows;

/// <summary>The matrix picker and the delegation chains.</summary>
public sealed class WorkflowConfigurationRulesTests
{
    private static readonly Dictionary<string, decimal> _noRates = [];

    [Theory]
    [InlineData("eq", "\"it\"", true)]
    [InlineData("neq", "\"it\"", false)]
    [InlineData("in", "[\"it\",\"office\"]", true)]
    [InlineData("not_in", "[\"office\"]", true)]
    [InlineData("eq", "\"office\"", false)]
    [InlineData("gt", "1", false)]
    public void Conditions_CompareTheAttribute(string comparison, string value, bool expected)
    {
        var matrix = Matrix(conditions: [new WorkflowMatrixCondition(Guid.NewGuid(), "category", comparison, Json(value))]);

        var result = WorkflowMatrixPicker.Pick([matrix], Json(/*lang=json,strict*/ "{\"category\":\"it\"}"), 500m, _noRates);

        Assert.Equal(expected, result.Matrix is not null);
    }

    [Theory]
    [InlineData("between", "[10,500]", true)]
    [InlineData("gte", "500", true)]
    [InlineData("lt", "500", false)]
    [InlineData("lte", "500", true)]
    public void Conditions_CompareNumbers(string comparison, string value, bool expected)
    {
        var matrix = Matrix(conditions: [new WorkflowMatrixCondition(Guid.NewGuid(), "amount_functional", comparison, Json(value))]);

        var result = WorkflowMatrixPicker.Pick([matrix], Json("{}"), 500m, _noRates);

        Assert.Equal(expected, result.Matrix is not null);
    }

    [Fact]
    public void Tiers_FollowTheirBounds_InTheirCurrency()
    {
        var matrix = Matrix(tiers:
        [
            new() { TierLevel = 1, ThresholdMax = 100 },
            new() { TierLevel = 2, ThresholdMin = 100, ThresholdMinInclusive = false },
            new() { TierLevel = 3, ThresholdMin = 1000, Currency = "EUR" },
        ]);

        var atBound = WorkflowMatrixPicker.Pick([matrix], Json("{}"), 100m, _noRates);
        var converted = WorkflowMatrixPicker.Pick([matrix], Json("{}"), 900m, new Dictionary<string, decimal> { ["EUR"] = 1000m });

        Assert.Equal([1], atBound.Tiers.Select(t => t.TierLevel));
        Assert.Equal([2, 3], converted.Tiers.Select(t => t.TierLevel));
    }

    [Fact]
    public void OrdinaryMatrices_ComeBeforeTheDefault_AndTheFallbackComesLast()
    {
        var ordinary = Matrix(tiers: [new() { TierLevel = 1, ThresholdMin = 1000 }]);
        ordinary.FallbackApproverType = "role";
        ordinary.FallbackApproverValue = "owner";
        var standard = Matrix(tiers: [new() { TierLevel = 1, ThresholdMin = 100 }]);
        standard.IsDefault = true;

        var byDefault = WorkflowMatrixPicker.Pick([standard, ordinary], Json("{}"), 500m, _noRates);
        var byFallback = WorkflowMatrixPicker.Pick([standard, ordinary], Json("{}"), 50m, _noRates);
        var nothing = WorkflowMatrixPicker.Pick([standard], Json("{}"), 50m, _noRates);

        Assert.True(byDefault.UsedDefault);
        Assert.True(byFallback.UsedFallback);
        Assert.True(nothing.Blocked);
    }

    [Theory]
    [InlineData("all", "expense_report", true)]
    [InlineData("procurement", "purchase_order", true)]
    [InlineData("invoicing", "sales_quote", true)]
    [InlineData("hr", "leave_request", true)]
    [InlineData("hr", "purchase_order", false)]
    [InlineData("expenses", "expense_report", false)]
    public void Delegation_CoversItsScope(string scope, string subjectType, bool expected) =>
        Assert.Equal(expected, WorkflowDelegationGraph.Covers(new WorkflowDelegation { Scope = scope }, subjectType, 10m));

    [Fact]
    public void Delegation_RespectsTypesAndAmountCap()
    {
        var delegation = new WorkflowDelegation { Scope = "custom", DocumentTypesJson = "[\"project\"]", AmountCap = 100 };

        Assert.True(WorkflowDelegationGraph.Covers(delegation, "project", 100m));
        Assert.False(WorkflowDelegationGraph.Covers(delegation, "project", 101m));
        Assert.False(WorkflowDelegationGraph.Covers(delegation, "purchase_order", 1m));
    }

    [Fact]
    public void DelegationChains_ReachThreeHops_AndLoopsAreSeen()
    {
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var c = Guid.NewGuid();
        var d = Guid.NewGuid();
        var e = Guid.NewGuid();
        static WorkflowDelegation Link(Guid from, Guid to) => new() { DelegatorUserId = from, DelegateUserId = to };
        List<WorkflowDelegation> chain = [Link(a, b), Link(b, c), Link(c, d), Link(d, e)];

        Assert.True(WorkflowDelegationGraph.StandsIn(chain, a, d, "project", null));
        Assert.True(WorkflowDelegationGraph.StandsIn(chain, a, b, "project", null));
        Assert.False(WorkflowDelegationGraph.StandsIn(chain, a, e, "project", null));
        Assert.False(WorkflowDelegationGraph.StandsIn(chain, a, a, "project", null));
        Assert.Equal(3, WorkflowDelegationGraph.DelegatorsOf(chain, e).Count);
        Assert.True(WorkflowDelegationGraph.ClosesLoop(chain, d, a));
        Assert.False(WorkflowDelegationGraph.ClosesLoop(chain, a, e));
    }

    private static JsonElement Json(string text) => JsonSerializer.Deserialize<JsonElement>(text);

    private static WorkflowApprovalMatrix Matrix(
        IReadOnlyList<WorkflowMatrixCondition>? conditions = null,
        IReadOnlyList<WorkflowMatrixTier>? tiers = null) => new()
        {
            ConditionsJson = JsonSerializer.Serialize(conditions ?? []),
            TiersJson = JsonSerializer.Serialize(tiers ?? [new WorkflowMatrixTier { TierLevel = 1 }]),
        };
}
