// <copyright file="CompanyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Domain.Platform;

public sealed class CompanyTests
{
    [Fact]
    public void Constructor_NormalizesValuesWithDefaults()
    {
        var company = new Company(" acme ", "  Acme SA ");

        Assert.Equal("ACME", company.Code);
        Assert.Equal("Acme SA", company.LegalName);
        Assert.Equal("IT", company.Country);
        Assert.Equal("EUR", company.Currency);
        Assert.True(company.IsActive);
        Assert.Null(company.TenantId);
        Assert.Null(company.ParentCompanyId);
    }

    [Fact]
    public void Constructor_ExplicitCountryAndCurrency_AreUpperCased()
    {
        var company = new Company("C", "Name", " ch ", " chf ");

        Assert.Equal("CH", company.Country);
        Assert.Equal("CHF", company.Currency);
    }

    [Theory]
    [InlineData(" ", "Name", "IT", "EUR")]
    [InlineData("C", "", "IT", "EUR")]
    [InlineData("C", "Name", " ", "EUR")]
    [InlineData("C", "Name", "IT", "")]
    public void Constructor_BlankArguments_Throw(string code, string legalName, string country, string currency) =>
        Assert.Throws<ArgumentException>(() => new Company(code, legalName, country, currency));

    [Fact]
    public void AssignTenant_SetsTenant()
    {
        var company = new Company("C", "Name");
        var tenant = Guid.NewGuid();

        company.AssignTenant(tenant);

        Assert.Equal(tenant, company.TenantId);
    }

    [Fact]
    public void UpdateRegistry_NormalizesOptionalValues()
    {
        var company = new Company("C", "Name");

        company.UpdateRegistry(" New legal ", " Trade ", " CHE-1 ", "  ");

        Assert.Equal("New legal", company.LegalName);
        Assert.Equal("Trade", company.TradeName);
        Assert.Equal("CHE-1", company.VatNumber);
        Assert.Null(company.TaxCode);
    }

    [Fact]
    public void UpdateRegistry_BlankLegalName_Throws() =>
        Assert.Throws<ArgumentException>(() => new Company("C", "Name").UpdateRegistry(" ", null, null, null));

    [Fact]
    public void SetParent_OtherCompanyOrNull_IsAccepted()
    {
        var company = new Company("C", "Name");
        var parent = Guid.NewGuid();

        company.SetParent(parent);
        Assert.Equal(parent, company.ParentCompanyId);

        company.SetParent(parentCompanyId: null);
        Assert.Null(company.ParentCompanyId);
    }

    [Fact]
    public void SetParent_Itself_Throws()
    {
        var company = new Company("C", "Name");

        var exception = Assert.Throws<ArgumentException>(() => company.SetParent(company.Id));

        Assert.Equal("parentCompanyId", exception.ParamName);
    }

    [Fact]
    public void Activate_And_Deactivate_ToggleState()
    {
        var company = new Company("C", "Name");

        company.Deactivate();
        Assert.False(company.IsActive);

        company.Activate();
        Assert.True(company.IsActive);
    }
}
