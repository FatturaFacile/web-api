// <copyright file="SupplierScorecardDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierScorecardDtoTests
{
    [Fact]
    public void From_CopiesTheScorecardAndParsesItsData()
    {
        var card = new SupplierScorecard(Guid.NewGuid(), 2026, 2);
        card.Record(72.5m, isAvlActive: false, /*lang=json,strict*/ "{\"total_orders\":4}");

        var dto = SupplierScorecardDto.From(card);

        Assert.Equal((card.Id, card.SupplierId, 2026, 2), (dto.Id, dto.SupplierId, dto.Year, dto.Quarter));
        Assert.Equal((72.5m, 0, 0m, 100m), (dto.OtifPercentage, dto.DefectPpm, dto.CostSavingsAmount, dto.ComplianceScore));
        Assert.Equal((SupplierScorecard.HighRisk, false), (dto.RiskLevel, dto.IsAvlActive));
        Assert.Equal(JsonValueKind.Object, dto.ScorecardData.ValueKind);
        Assert.Equal(4, dto.ScorecardData.GetProperty("total_orders").GetInt32());
    }

    [Fact]
    public void From_ParsesTheEmptyDefaultData()
    {
        var dto = SupplierScorecardDto.From(new SupplierScorecard(Guid.NewGuid(), 2026, 1));

        Assert.Equal(JsonValueKind.Object, dto.ScorecardData.ValueKind);
        Assert.Empty(dto.ScorecardData.EnumerateObject());
    }

    [Fact]
    public void From_RejectsAMissingScorecard() =>
        Assert.Throws<ArgumentNullException>(() => SupplierScorecardDto.From(null!));
}
