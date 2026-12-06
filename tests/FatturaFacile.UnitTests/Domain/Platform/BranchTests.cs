// <copyright file="BranchTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Domain.Platform;

public sealed class BranchTests
{
    [Fact]
    public void Constructor_NormalizesAndAppliesDefaults()
    {
        var branch = new Branch(" lug-01 ", "  Lugano  ", BranchType.RetailStore);

        Assert.Equal("LUG-01", branch.BranchCode);
        Assert.Equal("Lugano", branch.Name);
        Assert.Equal(BranchType.RetailStore, branch.BranchType);
        Assert.Equal("it", branch.DefaultLanguage);
        Assert.Equal("IT", branch.AddressCountry);
        Assert.True(branch.IsActive);
        Assert.False(branch.IsHeadquarters);
        Assert.Null(branch.TenantId);
        Assert.Null(branch.CompanyId);
        Assert.Null(branch.CantonCode);
    }

    [Fact]
    public void Constructor_HeadquartersType_IsHeadquarters() =>
        Assert.True(new Branch("HQ", "Head office", BranchType.Headquarters).IsHeadquarters);

    [Theory]
    [InlineData("", "Name")]
    [InlineData("CODE", " ")]
    public void Constructor_BlankArguments_Throw(string code, string name) =>
        Assert.Throws<ArgumentException>(() => new Branch(code, name, BranchType.RetailStore));

    [Fact]
    public void AssignTenant_And_AssignCompany_SetScope()
    {
        var branch = new Branch("B1", "Branch", BranchType.WarehouseHub);
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        branch.AssignTenant(tenant);
        branch.AssignCompany(company);

        Assert.Equal(tenant, branch.TenantId);
        Assert.Equal(company, branch.CompanyId);
    }

    [Fact]
    public void Rename_TrimsName()
    {
        var branch = new Branch("B1", "Branch", BranchType.WarehouseHub);

        branch.Rename("  New name ");

        Assert.Equal("New name", branch.Name);
        Assert.Throws<ArgumentException>(() => branch.Rename(" "));
    }

    [Fact]
    public void SetAddress_NormalizesValues()
    {
        var branch = new Branch("B1", "Branch", BranchType.WarehouseHub);

        branch.SetAddress(" Via Roma 1 ", " Lugano ", " 6900 ", " ch ", " ti ");

        Assert.Equal("Via Roma 1", branch.AddressStreet);
        Assert.Equal("Lugano", branch.AddressCity);
        Assert.Equal("6900", branch.AddressPostalCode);
        Assert.Equal("CH", branch.AddressCountry);
        Assert.Equal("TI", branch.CantonCode);
    }

    [Fact]
    public void SetAddress_BlankOptionalValues_BecomeNull()
    {
        var branch = new Branch("B1", "Branch", BranchType.WarehouseHub);

        branch.SetAddress(" ", null, string.Empty, "it", "  ");

        Assert.Null(branch.AddressStreet);
        Assert.Null(branch.AddressCity);
        Assert.Null(branch.AddressPostalCode);
        Assert.Null(branch.CantonCode);
        Assert.Equal("IT", branch.AddressCountry);
    }

    [Fact]
    public void SetAddress_BlankCountry_Throws()
    {
        var branch = new Branch("B1", "Branch", BranchType.WarehouseHub);

        Assert.Throws<ArgumentException>(() => branch.SetAddress(null, null, null, " ", null));
    }

    [Fact]
    public void SetDefaultLanguage_LowerCasesValue()
    {
        var branch = new Branch("B1", "Branch", BranchType.WarehouseHub);

        branch.SetDefaultLanguage(" DE ");

        Assert.Equal("de", branch.DefaultLanguage);
        Assert.Throws<ArgumentException>(() => branch.SetDefaultLanguage(string.Empty));
    }

    [Fact]
    public void Flags_CanBeToggled()
    {
        var branch = new Branch("B1", "Branch", BranchType.WarehouseHub);

        branch.SetHeadquarters(isHeadquarters: true);
        branch.Deactivate();

        Assert.True(branch.IsHeadquarters);
        Assert.False(branch.IsActive);

        branch.Activate();

        Assert.True(branch.IsActive);
    }
}
