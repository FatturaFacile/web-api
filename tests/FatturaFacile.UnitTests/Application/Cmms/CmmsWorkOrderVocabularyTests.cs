// <copyright file="CmmsWorkOrderVocabularyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Cmms;

namespace FatturaFacile.UnitTests.Application.Cmms;

/// <summary>The statuses and mappings of the CMMS work orders.</summary>
public sealed class CmmsWorkOrderVocabularyTests
{
    /// <summary>The shared statuses read as CMMS statuses.</summary>
    /// <param name="order">The shared status.</param>
    /// <param name="extended">The finer status.</param>
    /// <param name="expected">The CMMS status.</param>
    [Theory]
    [InlineData("scheduled", null, "scheduled")]
    [InlineData("scheduled", "draft", "draft")]
    [InlineData("scheduled", "open", "open")]
    [InlineData("pending_approval", "scheduled", "scheduled")]
    [InlineData("in_progress", null, "in_progress")]
    [InlineData("in_progress", "waiting_parts", "waiting_parts")]
    [InlineData("completed", "completed", "completed")]
    [InlineData("completed", "verified", "closed")]
    [InlineData("cancelled", "open", "cancelled")]
    public void Status_MapsSharedStatuses(string order, string? extended, string expected) =>
        Assert.Equal(expected, CmmsWorkOrderVocabulary.Status(order, extended));

    /// <summary>Types and priorities read back from the shared values.</summary>
    [Fact]
    public void TypeAndPriority_MapSharedValues()
    {
        Assert.Equal("predictive", CmmsWorkOrderVocabulary.Type("condition_based"));
        Assert.Equal("corrective", CmmsWorkOrderVocabulary.Type("emergency"));
        Assert.Equal("preventive", CmmsWorkOrderVocabulary.Type("calibration"));
        Assert.Equal("normal", CmmsWorkOrderVocabulary.Priority("medium"));
        Assert.Equal("emergency", CmmsWorkOrderVocabulary.Priority("critical"));
        Assert.Equal("low", CmmsWorkOrderVocabulary.Priority("low"));
    }

    /// <summary>Only closed and cancelled orders are final.</summary>
    [Fact]
    public void Lifecycle_EndsAtClosedAndCancelled()
    {
        var final = CmmsWorkOrderVocabulary.Statuses.Where(x => CmmsWorkOrderVocabulary.Next(x).Count == 0);

        Assert.Equal(["closed", "cancelled"], final);
        Assert.False(CmmsWorkOrderVocabulary.IsEditable("completed"));
        Assert.True(CmmsWorkOrderVocabulary.IsEditable("waiting_parts"));
    }
}
