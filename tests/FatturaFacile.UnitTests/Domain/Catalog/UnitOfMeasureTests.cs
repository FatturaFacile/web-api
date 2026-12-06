// <copyright file="UnitOfMeasureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.UnitTests.Domain.Catalog;

public sealed class UnitOfMeasureTests
{
    [Fact]
    public void Constructor_TrimsTheValues()
    {
        var unit = new UnitOfMeasure(" kg ", " Kilogram ");

        Assert.Equal("kg", unit.Code);
        Assert.Equal("Kilogram", unit.Name);
        Assert.Null(unit.TenantId);
    }

    [Fact]
    public void Constructor_InvalidValues_Throw()
    {
        Assert.Throws<ArgumentException>(() => new UnitOfMeasure(" ", "N"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new UnitOfMeasure(new string('c', UnitOfMeasure.CodeMaxLength + 1), "N"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new UnitOfMeasure("C", new string('n', UnitOfMeasure.NameMaxLength + 1)));
    }

    [Fact]
    public void AssignTenant_SetsAndClearsTheTenant()
    {
        var unit = new UnitOfMeasure("kg", "Kilogram");
        var tenant = Guid.NewGuid();

        unit.AssignTenant(tenant);
        Assert.Equal(tenant, unit.TenantId);

        unit.AssignTenant(null);
        Assert.Null(unit.TenantId);
    }

    [Fact]
    public void Recode_And_Rename_NormalizeTheValues()
    {
        var unit = new UnitOfMeasure("kg", "Kilogram");

        unit.Recode(" g ");
        unit.Rename(" Gram ");

        Assert.Equal("g", unit.Code);
        Assert.Equal("Gram", unit.Name);
        Assert.Throws<ArgumentException>(() => unit.Recode(" "));
        Assert.Throws<ArgumentException>(() => unit.Rename(" "));
    }
}
