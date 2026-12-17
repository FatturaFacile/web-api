// <copyright file="QmcChecklistTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.MaintenancePlans;
using FatturaFacile.Domain.QualityMaintenance;

namespace FatturaFacile.UnitTests.Application.QualityMaintenance;

/// <summary>The checklist of the maintenance plans and the recurrence units.</summary>
public sealed class QmcChecklistTests
{
    /// <summary>Plain titles of the asset module and objects are both read in order.</summary>
    [Fact]
    public void Read_AcceptsTitlesAndObjects()
    {
        Assert.Empty(QmcChecklist.Read(null));
        Assert.Empty(QmcChecklist.Read("{}"));
        Assert.Equal(["a", "b"], QmcChecklist.Read("[\"a\",\"b\"]").Select(x => x.Title));
        var written = QmcChecklist.Write([new QmcChecklistInput { Title = "late", Sort = 5 }, new QmcChecklistInput { Title = "early", Sort = 1, Required = false }]);
        var steps = QmcChecklist.Read(written);
        Assert.Equal(["early", "late"], steps.Select(x => x.Title));
        Assert.False(steps[0].Required);
        Assert.True(steps[1].Required);
    }

    /// <summary>Each recurrence unit has its number of days.</summary>
    /// <param name="unit">The unit.</param>
    /// <param name="days">The expected days.</param>
    [Theory]
    [InlineData("daily", 1)]
    [InlineData("weekly", 7)]
    [InlineData("monthly", 30)]
    [InlineData("quarterly", 90)]
    [InlineData("yearly", 365)]
    [InlineData("custom", 1)]
    public void UnitDays_ConvertsTheUnit(string unit, int days) => Assert.Equal(days, QmcPlantVocabulary.UnitDays(unit));
}
