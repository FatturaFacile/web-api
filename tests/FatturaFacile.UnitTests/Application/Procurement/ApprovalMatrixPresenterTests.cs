// <copyright file="ApprovalMatrixPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ApprovalMatrixPresenterTests
{
    [Fact]
    public void Procurement_ExposesTheAliasAndTheFourDecimalThresholds()
    {
        var center = Guid.NewGuid();
        var view = View(ApprovalMatrixTargets.PurchaseRequisition, center);

        var dto = ApprovalMatrixPresenter.Procurement(view);

        Assert.Equal((view.Matrix.Id, "Spend", "purchase_requisition", true, center), (dto.Id, dto.Name, dto.Target, dto.IsActive, dto.CostCenterId));
        var tier = Assert.Single(dto.Tiers);
        Assert.Equal((1, "role", "admin", "10.5000", null, "CHF"), (tier.TierLevel, tier.ApproverType, tier.ApproverValue, tier.ThresholdMin, tier.ThresholdMax, tier.Currency));
    }

    [Fact]
    public void Invoice_OmitsTheTargetAndTheCurrency()
    {
        var view = View(ApprovalMatrixTargets.PassiveInvoice, null);

        var dto = ApprovalMatrixPresenter.Invoice(view);

        Assert.Equal(("Spend", true, null), (dto.Name, dto.IsActive, dto.CostCenterId));
        Assert.Equal(("10.5000", null), (dto.Tiers[0].ThresholdMin, dto.Tiers[0].ThresholdMax));
    }

    [Fact]
    public void Presenters_RejectAMissingView()
    {
        Assert.Throws<ArgumentNullException>(() => ApprovalMatrixPresenter.Procurement(null!));
        Assert.Throws<ArgumentNullException>(() => ApprovalMatrixPresenter.Invoice(null!));
    }

    private static ApprovalMatrixView View(string alias, Guid? center)
    {
        var matrix = new ApprovalMatrix("M-1", "Spend", ApprovalMatrixTargets.StoredType(alias));
        var tier = new ApprovalMatrixTier(matrix.Id, 1, ApproverTypes.Role, "admin");
        tier.SetThresholds(10.5m, null, "chf");
        return new ApprovalMatrixView(matrix, center, [tier]);
    }
}
