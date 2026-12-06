// <copyright file="SupplierPerformanceDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Performance;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierPerformanceDtoTests
{
    [Fact]
    public void From_WritesTheFiguresAsTwoDecimalTexts()
    {
        var dto = SupplierPerformanceDto.From(new SupplierMetrics(50m, 100m, 80.5m, 75m, "B", 4, 2));

        Assert.Equal(("50.00", "100.00", "80.50", "75.00", "B"), (dto.OnTimeDeliveryRate, dto.QualityAcceptanceRate, dto.PriceCompetitivenessScore, dto.OverallScore, dto.OverallRating));
        Assert.Equal((4, 2), (dto.ReceiptLines, dto.OrderLines));
    }

    [Fact]
    public void From_KeepsAFigureWithoutDataNull()
    {
        var dto = SupplierPerformanceDto.From(new SupplierMetrics(null, null, null, null, null, 0, 0));

        Assert.Null(dto.OnTimeDeliveryRate);
        Assert.Null(dto.QualityAcceptanceRate);
        Assert.Null(dto.PriceCompetitivenessScore);
        Assert.Null(dto.OverallScore);
        Assert.Null(dto.OverallRating);
    }

    [Fact]
    public void From_RejectsMissingMetrics() =>
        Assert.Throws<ArgumentNullException>(() => SupplierPerformanceDto.From(null!));
}
