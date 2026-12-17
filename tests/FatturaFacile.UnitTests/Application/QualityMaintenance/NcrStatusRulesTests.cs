// <copyright file="NcrStatusRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.Ncrs;

namespace FatturaFacile.UnitTests.Application.QualityMaintenance;

/// <summary>The effective status of a non-conformity.</summary>
public sealed class NcrStatusRulesTests
{
    /// <summary>The status of the quality module wins over the early extended statuses.</summary>
    /// <param name="status">The status of the quality module.</param>
    /// <param name="extended">The extended status.</param>
    /// <param name="expected">The effective status.</param>
    [Theory]
    [InlineData("closed", "open", "closed")]
    [InlineData("cancelled", null, "cancelled")]
    [InlineData("open", null, "open")]
    [InlineData("open", "draft", "draft")]
    [InlineData("investigating", null, "under_investigation")]
    [InlineData("investigating", "open", "under_investigation")]
    [InlineData("rca_in_progress", "containment_applied", "containment_applied")]
    [InlineData("containment", null, "containment_applied")]
    [InlineData("containment", "under_investigation", "containment_applied")]
    [InlineData("containment", "verification", "verification")]
    [InlineData("capa_in_progress", "containment_applied", "capa_in_progress")]
    [InlineData("capa_in_progress", "under_investigation", "capa_in_progress")]
    [InlineData("capa_in_progress", "verification", "verification")]
    [InlineData("verification", "open", "verification")]
    public void Effective_RefinesOnlyOpenPhases(string status, string? extended, string expected) =>
        Assert.Equal(expected, NcrStatusRules.Effective(status, extended));
}
