// <copyright file="RequisitionLineConsolidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RequisitionLineConsolidatorTests
{
    private static readonly Guid Item = Guid.NewGuid();

    [Fact]
    public void Consolidate_WithoutMerging_KeepsEveryLineAndMapsThemOneToOne()
    {
        IReadOnlyList<PreparedConversionLine> lines = [Line(Item, "Chairs", 2m, 10m), Line(Item, "Chairs", 3m, 10m)];

        var result = RequisitionLineConsolidator.Consolidate(lines, matching: false);

        Assert.Same(lines, result.DocumentLines);
        Assert.Equal([0, 1], result.DocumentIndexOf);
    }

    [Fact]
    public void Consolidate_MergesTheSameItemWithSummedQuantityWeightedPriceAndEarliestDate()
    {
        IReadOnlyList<PreparedConversionLine> lines =
        [
            Line(Item, "Chairs", 2m, 10m, new DateOnly(2027, 2, 10)),
            Line(null, "Desks", 1m, 100m),
            Line(Item, " CHAIRS ", 6m, 20m, new DateOnly(2027, 1, 5)),
            Line(Item, "chairs", 2m, 5m),
        ];

        var result = RequisitionLineConsolidator.Consolidate(lines, matching: true);

        Assert.Equal(2, result.DocumentLines.Count);
        var merged = result.DocumentLines[0];
        Assert.Equal((10m, 15m, new DateOnly(2027, 1, 5)), (merged.Quantity, merged.EstimatedUnitPrice, merged.RequestedDeliveryDate));
        Assert.Equal(lines.Where(l => l.CatalogItemId == Item).Select(l => l.RequisitionLineId), merged.SourceLineIds);
        Assert.Equal(lines[0].RequisitionLineId, merged.RequisitionLineId);
        Assert.Equal([0, 1, 0, 0], result.DocumentIndexOf);
        Assert.Equal(lines[1].SourceLineIds, result.DocumentLines[1].SourceLineIds);
    }

    [Fact]
    public void Consolidate_LinesOfAnotherCostCenterProjectOrUnitStaySeparate()
    {
        var (center, project) = (Guid.NewGuid(), Guid.NewGuid());
        IReadOnlyList<PreparedConversionLine> lines =
        [
            Line(Item, "Chairs", 1m, 1m),
            Line(Item, "Chairs", 1m, 1m) with { CostCenterId = center },
            Line(Item, "Chairs", 1m, 1m) with { ProjectId = project },
            Line(Item, "Chairs", 1m, 1m) with { UnitOfMeasure = "BOX" },
        ];

        var result = RequisitionLineConsolidator.Consolidate(lines, matching: true);

        Assert.Equal(4, result.DocumentLines.Count);
        Assert.Equal([0, 1, 2, 3], result.DocumentIndexOf);
    }

    [Fact]
    public void Consolidate_AGroupWithoutDatesHasNone()
    {
        IReadOnlyList<PreparedConversionLine> lines = [Line(Item, "Chairs", 1m, 1m), Line(Item, "Chairs", 1m, 1m)];

        var result = RequisitionLineConsolidator.Consolidate(lines, matching: true);

        Assert.Null(Assert.Single(result.DocumentLines).RequestedDeliveryDate);
    }

    [Fact]
    public void Consolidate_NullLines_Throws() =>
        Assert.Throws<ArgumentNullException>(() => RequisitionLineConsolidator.Consolidate(null!, matching: true));

    private static PreparedConversionLine Line(Guid? item, string description, decimal quantity, decimal price, DateOnly? date = null)
    {
        var id = Guid.NewGuid();
        return new PreparedConversionLine(Guid.NewGuid(), "PR-1", id, item, null, description, quantity, "PCS", price, null, null, date, [id]);
    }
}
