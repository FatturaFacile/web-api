// <copyright file="QmcWorkOrderKindsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.WorkOrders;

namespace FatturaFacile.UnitTests.Application.QualityMaintenance;

/// <summary>Tests of <see cref="QmcWorkOrderKinds"/>.</summary>
public sealed class QmcWorkOrderKindsTests
{
    /// <summary>A kind maps to the maintenance type of the asset module.</summary>
    /// <param name="kind">The kind.</param>
    /// <param name="type">The type expected.</param>
    [Theory]
    [InlineData("breakdown", "emergency")]
    [InlineData("safety_compliance", "preventive")]
    [InlineData("corrective", "corrective")]
    public void TypeOf_MapsTheKind(string kind, string type) => Assert.Equal(type, QmcWorkOrderKinds.TypeOf(kind));

    /// <summary>A maintenance type maps back to a kind.</summary>
    /// <param name="type">The type.</param>
    /// <param name="kind">The kind expected.</param>
    [Theory]
    [InlineData("condition_based", "predictive")]
    [InlineData("corrective", "corrective")]
    [InlineData("emergency", "breakdown")]
    [InlineData("calibration", "calibration")]
    [InlineData("upgrade", "preventive")]
    public void OfType_MapsTheType(string type, string kind)
    {
        Assert.Equal(kind, QmcWorkOrderKinds.OfType(type));
        Assert.Contains(type, QmcWorkOrderKinds.TypesOf(kind));
    }
}
