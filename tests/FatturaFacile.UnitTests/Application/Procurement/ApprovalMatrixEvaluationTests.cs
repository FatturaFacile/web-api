// <copyright file="ApprovalMatrixEvaluationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ApprovalMatrixEvaluationTests
{
    [Fact]
    public void Matches_AGenericMatrixGovernsEveryCostCenter()
    {
        var view = View(costCenter: null);

        Assert.True(ApprovalMatrixEvaluation.Matches(view, Guid.NewGuid()));
        Assert.True(ApprovalMatrixEvaluation.Matches(view, costCenterId: null));
    }

    [Fact]
    public void Matches_AMatrixOfACostCenterGovernsOnlyThatCostCenter()
    {
        var center = Guid.NewGuid();
        var view = View(center);

        Assert.True(ApprovalMatrixEvaluation.Matches(view, center));
        Assert.False(ApprovalMatrixEvaluation.Matches(view, Guid.NewGuid()));
        Assert.False(ApprovalMatrixEvaluation.Matches(view, costCenterId: null));
    }

    [Fact]
    public void Matches_NullMatrix_Throws() =>
        Assert.Throws<ArgumentNullException>(() => ApprovalMatrixEvaluation.Matches(null!, Guid.NewGuid()));

    [Theory]
    [InlineData(99.99, false)]
    [InlineData(100, true)]
    [InlineData(500, true)]
    [InlineData(500.01, false)]
    public void Covers_TheLowerBoundIsInclusiveAndTheUpperBoundToo(double amount, bool expected) =>
        Assert.Equal(expected, ApprovalMatrixEvaluation.Covers(Tier(100m, 500m), Math.Round((decimal)amount, 8, MidpointRounding.ToEven)));

    [Theory]
    [InlineData(100, false)]
    [InlineData(100.01, true)]
    public void Covers_ATierAboveTheMinimumExcludesTheMinimum(double amount, bool expected)
    {
        var tier = Tier(100m, null);
        ProcurementHarness.SetProperty(tier, nameof(ApprovalMatrixTier.ThresholdMinInclusive), false);

        Assert.Equal(expected, ApprovalMatrixEvaluation.Covers(tier, Math.Round((decimal)amount, 8, MidpointRounding.ToEven)));
    }

    [Fact]
    public void Covers_ATierWithoutBoundsCoversEveryAmount()
    {
        var tier = Tier(null, null);

        Assert.True(ApprovalMatrixEvaluation.Covers(tier, 0m));
        Assert.True(ApprovalMatrixEvaluation.Covers(tier, 1_000_000m));
    }

    [Fact]
    public void Covers_NullTier_Throws() =>
        Assert.Throws<ArgumentNullException>(() => ApprovalMatrixEvaluation.Covers(null!, 1m));

    [Theory]
    [InlineData(49.99, true)]
    [InlineData(50, false)]
    [InlineData(80, false)]
    public void IsBelowAutoApproval_IsStrictlyBelowTheLimit(double amount, bool expected)
    {
        var view = View(null);
        ProcurementHarness.SetProperty(view.Matrix, nameof(ApprovalMatrix.AutoApproveBelow), 50m);

        Assert.Equal(expected, ApprovalMatrixEvaluation.IsBelowAutoApproval(view, Math.Round((decimal)amount, 8, MidpointRounding.ToEven)));
    }

    [Fact]
    public void IsBelowAutoApproval_WithoutALimit_IsFalse() =>
        Assert.False(ApprovalMatrixEvaluation.IsBelowAutoApproval(View(null), 0m));

    [Fact]
    public void IsBelowAutoApproval_NullMatrix_Throws() =>
        Assert.Throws<ArgumentNullException>(() => ApprovalMatrixEvaluation.IsBelowAutoApproval(null!, 0m));

    [Theory]
    [InlineData("role", "cfo", true)]
    [InlineData("role", " ", false)]
    [InlineData("role", null, false)]
    [InlineData(" ", "cfo", false)]
    [InlineData(null, "cfo", false)]
    public void HasFallback_NeedsBothTheTypeAndTheValue(string? type, string? value, bool expected)
    {
        var view = View(null);
        ProcurementHarness.SetProperty(view.Matrix, nameof(ApprovalMatrix.FallbackApproverType), type);
        ProcurementHarness.SetProperty(view.Matrix, nameof(ApprovalMatrix.FallbackApproverValue), value);

        Assert.Equal(expected, ApprovalMatrixEvaluation.HasFallback(view));
    }

    [Fact]
    public void HasFallback_NullMatrix_Throws() =>
        Assert.Throws<ArgumentNullException>(() => ApprovalMatrixEvaluation.HasFallback(null!));

    private static ApprovalMatrixView View(Guid? costCenter) =>
        new(new ApprovalMatrix("M-1", "Matrix", ApprovalMatrixTargets.StoredType(ApprovalMatrixTargets.PurchaseRequisition)), costCenter, []);

    private static ApprovalMatrixTier Tier(decimal? min, decimal? max)
    {
        var tier = new ApprovalMatrixTier(Guid.NewGuid(), 1, ApproverTypes.Role, "admin");
        tier.SetThresholds(min, max, "EUR");
        return tier;
    }
}
