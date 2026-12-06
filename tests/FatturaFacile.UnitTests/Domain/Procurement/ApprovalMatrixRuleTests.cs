// <copyright file="ApprovalMatrixRuleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class ApprovalMatrixRuleTests
{
    [Fact]
    public void New_TrimsTheTextsAndLeavesTheValuesEmpty()
    {
        var matrix = Guid.NewGuid();

        var rule = new ApprovalMatrixRule(matrix, " amount ", " > ");

        Assert.Equal((matrix, "amount", ">"), (rule.ApprovalMatrixId, rule.FieldName, rule.Operator));
        Assert.Null(rule.ValueString);
        Assert.Null(rule.ValueNumeric);
        Assert.Null(rule.ValueJson);
        Assert.Null(rule.CostCenterId);
    }

    [Fact]
    public void New_RejectsAnEmptyMatrixAndEmptyTexts()
    {
        Assert.Throws<ArgumentException>(() => new ApprovalMatrixRule(Guid.Empty, "f", "="));
        Assert.Throws<ArgumentException>(() => new ApprovalMatrixRule(Guid.NewGuid(), " ", "="));
        Assert.Throws<ArgumentException>(() => new ApprovalMatrixRule(Guid.NewGuid(), "f", string.Empty));
    }

    [Fact]
    public void ForCostCenter_BuildsAnEqualityRuleOnTheCostCenter()
    {
        var matrix = Guid.NewGuid();
        var costCenter = Guid.NewGuid();

        var rule = ApprovalMatrixRule.ForCostCenter(matrix, costCenter);

        Assert.Equal((matrix, "cost_center_id", "=", costCenter.ToString("D"), costCenter), (rule.ApprovalMatrixId, rule.FieldName, rule.Operator, rule.ValueString, rule.CostCenterId));
    }

    [Fact]
    public void AssignTenant_StampsTheTenant()
    {
        var rule = new ApprovalMatrixRule(Guid.NewGuid(), "f", "=");
        var tenant = Guid.NewGuid();

        rule.AssignTenant(tenant);

        Assert.Equal(tenant, rule.TenantId);
    }
}
