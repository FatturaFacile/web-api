// <copyright file="ProductBrandTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.UnitTests.Domain.Catalog;

public sealed class ProductBrandTests
{
    [Fact]
    public void Constructor_TrimsTheName()
    {
        var brand = new ProductBrand(" Acme ");

        Assert.Equal("Acme", brand.Name);
        Assert.Null(brand.TenantId);
    }

    [Fact]
    public void Constructor_InvalidName_Throws()
    {
        Assert.Throws<ArgumentException>(() => new ProductBrand(" "));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ProductBrand(new string('n', ProductBrand.NameMaxLength + 1)));
    }

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var brand = new ProductBrand("Acme");
        var tenant = Guid.NewGuid();

        brand.AssignTenant(tenant);

        Assert.Equal(tenant, brand.TenantId);
    }

    [Fact]
    public void Rename_NormalizesTheName()
    {
        var brand = new ProductBrand("Acme");

        brand.Rename(" Other ");

        Assert.Equal("Other", brand.Name);
        Assert.Throws<ArgumentException>(() => brand.Rename(string.Empty));
    }
}
