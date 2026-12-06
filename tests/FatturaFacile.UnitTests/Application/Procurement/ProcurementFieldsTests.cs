// <copyright file="ProcurementFieldsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ProcurementFieldsTests
{
    [Fact]
    public void IsExplicitNull_IsTrueOnlyForAPresentFieldWithoutAValue()
    {
        Assert.True(ProcurementFields.IsExplicitNull(new Optional<string?>(value: null)));
        Assert.False(ProcurementFields.IsExplicitNull(new Optional<string?>("x")));
        Assert.False(ProcurementFields.IsExplicitNull(default(Optional<string?>)));
        Assert.True(ProcurementFields.IsExplicitNull(new Optional<int?>(value: null)));
        Assert.False(ProcurementFields.IsExplicitNull(new Optional<int?>(3)));
    }
}
