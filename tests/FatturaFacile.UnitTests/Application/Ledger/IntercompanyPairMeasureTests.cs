// <copyright file="IntercompanyPairMeasureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class IntercompanyPairMeasureTests
{
    private readonly ConsolidationGroup _group = ConsolidationEngineFixtures.Group();
    private readonly Guid _a = Guid.NewGuid();
    private readonly Guid _b = Guid.NewGuid();
    private readonly Guid _receivable = Guid.NewGuid();
    private readonly Guid _payable = Guid.NewGuid();

    [Fact]
    public void Of_MeasuresTheTwoSidesAndTheirDifference()
    {
        var (workspace, relation) = Setup(100m, -99.5m);

        var measure = IntercompanyPairMeasure.Of(workspace, relation.Relation, relation.Mappings[0]);

        Assert.Same(relation.Relation, measure.Relation);
        Assert.Same(relation.Mappings[0], measure.Mapping);
        Assert.Equal(100m, measure.BalanceA);
        Assert.Equal(-99.5m, measure.BalanceB);
        Assert.Equal(0.5m, measure.Difference);
        Assert.False(measure.IsReconciled);
    }

    [Fact]
    public void IsReconciled_AcceptsADifferenceWithinTheTolerance()
    {
        var (workspace, relation) = Setup(100m, -99.995m);

        var measure = IntercompanyPairMeasure.Of(workspace, relation.Relation, relation.Mappings[0]);

        Assert.Equal(0.005m, measure.Difference);
        Assert.True(measure.IsReconciled);
    }

    [Fact]
    public void IsReconciled_AcceptsADifferenceEqualToTheTolerance()
    {
        var (workspace, relation) = Setup(100m, -99m, tolerance: 1m);

        Assert.True(IntercompanyPairMeasure.Of(workspace, relation.Relation, relation.Mappings[0]).IsReconciled);
    }

    [Fact]
    public void IsReconciled_RefusesANegativeDifferenceBeyondTheTolerance()
    {
        var (workspace, relation) = Setup(100m, -101m, tolerance: 0.5m);

        var measure = IntercompanyPairMeasure.Of(workspace, relation.Relation, relation.Mappings[0]);

        Assert.Equal(-1m, measure.Difference);
        Assert.False(measure.IsReconciled);
    }

    [Fact]
    public void Of_TreatsAMappingWithoutSecondAccountAsZero()
    {
        var (workspace, _) = Setup(100m, -100m);
        var open = ConsolidationEngineFixtures.Relation(_group, _a, _b, ConsolidationVocabulary.MappingReceivablePayable, _receivable, accountB: null);

        var measure = IntercompanyPairMeasure.Of(workspace, open.Relation, open.Mappings[0]);

        Assert.Equal(100m, measure.BalanceA);
        Assert.Equal(0m, measure.BalanceB);
        Assert.Equal(100m, measure.Difference);
    }

    [Fact]
    public void Of_RejectsNullArguments()
    {
        var (workspace, relation) = Setup(100m, -100m);

        _ = Assert.Throws<ArgumentNullException>(() => IntercompanyPairMeasure.Of(null!, relation.Relation, relation.Mappings[0]));
        _ = Assert.Throws<ArgumentNullException>(() => IntercompanyPairMeasure.Of(workspace, null!, relation.Mappings[0]));
        _ = Assert.Throws<ArgumentNullException>(() => IntercompanyPairMeasure.Of(workspace, relation.Relation, null!));
    }

    private (ConsolidationWorkspace Workspace, RelationInput Relation) Setup(decimal receivable, decimal payable, decimal tolerance = 0.01m)
    {
        var relation = ConsolidationEngineFixtures.Relation(_group, _a, _b, ConsolidationVocabulary.MappingReceivablePayable, _receivable, _payable, tolerance);
        var members = new[]
        {
            ConsolidationEngineFixtures.Input(ConsolidationEngineFixtures.Member(_group, _a), "Alpha", "EUR", [ConsolidationEngineFixtures.Account(_receivable, "1500", "asset", receivable)]),
            ConsolidationEngineFixtures.Input(ConsolidationEngineFixtures.Member(_group, _b), "Beta", "EUR", [ConsolidationEngineFixtures.Account(_payable, "2500", "liability", payable)]),
        };
        return (ConsolidationEngineFixtures.Built(ConsolidationEngineFixtures.Inputs(_group, members, relations: [relation])), relation);
    }
}
