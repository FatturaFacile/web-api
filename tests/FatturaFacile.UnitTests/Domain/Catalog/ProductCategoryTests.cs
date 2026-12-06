// <copyright file="ProductCategoryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Domain.Catalog;

public sealed class ProductCategoryTests
{
    [Fact]
    public void Constructor_TrimsTheName()
    {
        var category = new ProductCategory(" Tools ");

        Assert.Equal("Tools", category.Name);
        Assert.Null(category.ParentId);
        Assert.Null(category.TenantId);
    }

    [Fact]
    public void Constructor_InvalidName_Throws()
    {
        Assert.Throws<ArgumentException>(() => new ProductCategory(" "));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ProductCategory(new string('n', ProductCategory.NameMaxLength + 1)));
    }

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var category = new ProductCategory("Tools");
        var tenant = Guid.NewGuid();

        category.AssignTenant(tenant);

        Assert.Equal(tenant, category.TenantId);
    }

    [Fact]
    public void Rename_NormalizesTheName()
    {
        var category = new ProductCategory("Tools");

        category.Rename(" Hardware ");

        Assert.Equal("Hardware", category.Name);
        Assert.Throws<ArgumentException>(() => category.Rename(" "));
    }

    [Fact]
    public void MoveUnder_SetsAndClearsTheParent()
    {
        var category = new ProductCategory("Tools");
        var parent = Guid.NewGuid();

        category.MoveUnder(parent);
        Assert.Equal(parent, category.ParentId);

        category.MoveUnder(null);
        Assert.Null(category.ParentId);
    }

    [Fact]
    public void MoveUnder_Itself_Throws()
    {
        var category = new ProductCategory("Tools");

        var exception = Assert.Throws<BusinessRuleViolationException>(() => category.MoveUnder(category.Id));

        Assert.Equal(ProductCategory.SelfParentCode, exception.Code);
    }
}
