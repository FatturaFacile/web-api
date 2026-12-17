// <copyright file="CmmsVocabularyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Assets;
using FatturaFacile.Domain.Cmms;

namespace FatturaFacile.UnitTests.Application.Cmms;

/// <summary>The mappings between the CMMS values and the plant profile, and the computed hierarchy.</summary>
public sealed class CmmsVocabularyTests
{
    /// <summary>Levels and node types round-trip and are ranked from the top.</summary>
    [Fact]
    public void Levels_RoundTrip_AndAreRanked()
    {
        Assert.Equal(CmmsVocabulary.Levels, CmmsVocabulary.Levels.Select(x => CmmsVocabulary.ToLevel(CmmsVocabulary.ToNodeType(x))));
        Assert.Equal([1, 2, 3, 4, 5], CmmsVocabulary.Levels.Select(CmmsVocabulary.Rank));
        Assert.Equal("machine", CmmsVocabulary.ToLevel(nodeType: null));
    }

    /// <summary>Statuses map to the plant statuses and back.</summary>
    [Fact]
    public void Statuses_RoundTrip()
    {
        Assert.All(CmmsVocabulary.OperationalStatuses, status =>
            Assert.All(CmmsVocabulary.ToPlantStatuses(status), plant => Assert.Equal(status, CmmsVocabulary.ToStatus(plant))));
        Assert.Equal("active", CmmsVocabulary.ToStatus(plantStatus: null));
    }

    /// <summary>The operating hours use the meter code of the profile, other meters their own type.</summary>
    [Fact]
    public void Meters_HaveCodesAndUnits()
    {
        Assert.Equal("hours", CmmsVocabulary.MeterCode("operating_hours", "hours"));
        Assert.Equal("cycles", CmmsVocabulary.MeterCode("cycles", "hours"));
        Assert.Equal(["h", "cycles", "km", null], CmmsVocabulary.MeterTypes.Select(CmmsVocabulary.DefaultUnit));
    }

    /// <summary>A chain starts at the root and survives a corrupt cycle.</summary>
    [Fact]
    public void Hierarchy_BuildsChains()
    {
        var root = Guid.NewGuid();
        var child = Guid.NewGuid();
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var hierarchy = new CmmsHierarchy(new Dictionary<Guid, Guid?> { [root] = null, [child] = root, [first] = second, [second] = first });

        Assert.Equal([root, child], hierarchy.Chain(child));
        Assert.Equal(1, hierarchy.Children(root));
        Assert.Equal([second, first], hierarchy.Chain(first));
    }
}
