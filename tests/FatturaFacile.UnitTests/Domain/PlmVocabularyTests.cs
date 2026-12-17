// <copyright file="PlmVocabularyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Plm;

namespace FatturaFacile.UnitTests.Domain;

/// <summary>The lifecycle rules of the item revisions.</summary>
public sealed class PlmVocabularyTests
{
    [Theory]
    [InlineData("InDesign_Prototype", "draft")]
    [InlineData("UnderReview", "draft")]
    [InlineData("ReleasedForProduction", "released")]
    [InlineData("PhaseOut_UseUpStock", "released")]
    [InlineData("ObsoleteBlocked", "obsolete")]
    public void StatusOf_FollowsTheLifecycle(string state, string expected) => Assert.Equal(expected, PlmVocabulary.StatusOf(state));

    [Theory]
    [InlineData("InDesign_Prototype", "InDesign_Prototype", true)]
    [InlineData("InDesign_Prototype", "UnderReview", true)]
    [InlineData("UnderReview", "InDesign_Prototype", true)]
    [InlineData("InDesign_Prototype", "ReleasedForProduction", false)]
    [InlineData("UnderReview", "ReleasedForProduction", false)]
    [InlineData("ReleasedForProduction", "PhaseOut_UseUpStock", true)]
    [InlineData("ReleasedForProduction", "ObsoleteBlocked", true)]
    [InlineData("PhaseOut_UseUpStock", "ObsoleteBlocked", true)]
    [InlineData("ObsoleteBlocked", "InDesign_Prototype", false)]
    public void CanTransition_AllowsOnlyTheManualMoves(string from, string to, bool allowed) =>
        Assert.Equal(allowed, PlmVocabulary.CanTransition(from, to));

    [Fact]
    public void IsObsoleteForMes_CoversWatermarkStatusAndState()
    {
        Assert.False(new ItemRevision().IsObsoleteForMes);
        Assert.True(new ItemRevision { MesDrawingObsoleteWatermark = true }.IsObsoleteForMes);
        Assert.True(new ItemRevision { Status = PlmVocabulary.Obsolete }.IsObsoleteForMes);
        Assert.True(new ItemRevision { LifecycleState = PlmVocabulary.ObsoleteBlocked }.IsObsoleteForMes);
    }
}
