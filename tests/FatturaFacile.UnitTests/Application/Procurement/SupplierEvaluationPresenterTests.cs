// <copyright file="SupplierEvaluationPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierEvaluationPresenterTests
{
    private readonly Guid _evaluator = Guid.NewGuid();

    [Fact]
    public void Map_WritesTheFiguresAsTwoDecimalTexts()
    {
        var evaluation = Evaluation();

        var dto = SupplierEvaluationPresenter.Map(evaluation);

        Assert.Equal((evaluation.Id, evaluation.SupplierId), (dto.Id, dto.SupplierId));
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31)), (dto.EvaluationPeriodStart, dto.EvaluationPeriodEnd));
        Assert.Equal(("91.50", "80.00", "70.25"), (dto.OnTimeDeliveryRate, dto.QualityAcceptanceRate, dto.PriceCompetitivenessScore));
        Assert.Equal(("B", false, _evaluator, "Fine"), (dto.OverallRating, dto.IsApprovedVendor, dto.EvaluatorUserId, dto.Comments));
    }

    [Fact]
    public void MapComputed_UsesThePeriodOfTheRequest()
    {
        var evaluation = Evaluation();
        var period = new ProcurementPeriod(new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28));

        var dto = SupplierEvaluationPresenter.MapComputed(evaluation, period);

        Assert.Equal((evaluation.Id, evaluation.SupplierId), (dto.Id, dto.SupplierId));
        Assert.Equal(("2026-02-01", "2026-02-28"), (dto.EvaluationPeriodStart, dto.EvaluationPeriodEnd));
        Assert.Equal(("91.50", "80.00", "70.25", "B"), (dto.OnTimeDeliveryRate, dto.QualityAcceptanceRate, dto.PriceCompetitivenessScore, dto.OverallRating));
    }

    [Fact]
    public void Map_RejectsMissingArguments()
    {
        var period = new ProcurementPeriod(new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28));

        Assert.Throws<ArgumentNullException>(() => SupplierEvaluationPresenter.Map(null!));
        Assert.Throws<ArgumentNullException>(() => SupplierEvaluationPresenter.MapComputed(null!, period));
        Assert.Throws<ArgumentNullException>(() => SupplierEvaluationPresenter.MapComputed(Evaluation(), null!));
    }

    private SupplierEvaluation Evaluation()
    {
        var evaluation = new SupplierEvaluation(Guid.NewGuid(), _evaluator, new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31));
        evaluation.Conclude(91.5m, 80m, 70.25m, SupplierRatings.B, isApprovedVendor: false, "Fine");
        return evaluation;
    }
}
