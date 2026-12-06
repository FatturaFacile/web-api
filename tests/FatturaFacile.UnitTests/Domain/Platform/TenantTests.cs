// <copyright file="TenantTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Domain.Platform;

public sealed class TenantTests
{
    [Fact]
    public void Constructor_NormalizesValuesWithDefaults()
    {
        var tenant = new Tenant("  Acme ", " Acme SA ");

        Assert.Equal("Acme", tenant.Name);
        Assert.Equal("Acme SA", tenant.LegalName);
        Assert.Equal("IT", tenant.Country);
        Assert.Equal("EUR", tenant.DefaultCurrency);
        Assert.Equal(TenantStatus.Active, tenant.Status);
        Assert.Equal("enterprise", tenant.PlanCode);
        Assert.True(tenant.IsAccessible);
        Assert.False(tenant.IsMaintenance);
    }

    [Fact]
    public void Constructor_ExplicitCountryAndCurrency_AreUpperCased()
    {
        var tenant = new Tenant("A", "B", " ch ", " chf ");

        Assert.Equal("CH", tenant.Country);
        Assert.Equal("CHF", tenant.DefaultCurrency);
    }

    [Theory]
    [InlineData(" ", "L", "IT", "EUR")]
    [InlineData("N", "", "IT", "EUR")]
    [InlineData("N", "L", " ", "EUR")]
    [InlineData("N", "L", "IT", " ")]
    public void Constructor_BlankArguments_Throw(string name, string legalName, string country, string currency) =>
        Assert.Throws<ArgumentException>(() => new Tenant(name, legalName, country, currency));

    [Fact]
    public void Rename_TrimsValues()
    {
        var tenant = new Tenant("A", "B");

        tenant.Rename(" New ", " New SA ");

        Assert.Equal("New", tenant.Name);
        Assert.Equal("New SA", tenant.LegalName);
        Assert.Throws<ArgumentException>(() => tenant.Rename(" ", "x"));
        Assert.Throws<ArgumentException>(() => tenant.Rename("x", " "));
    }

    [Fact]
    public void SetFiscalIdentifiers_NormalizesValues()
    {
        var tenant = new Tenant("A", "B");

        tenant.SetFiscalIdentifiers(" FC ", "  ", " CHE-123 ");

        Assert.Equal("FC", tenant.FiscalCode);
        Assert.Null(tenant.VatNumber);
        Assert.Equal("CHE-123", tenant.UidNumber);
    }

    [Fact]
    public void ChangePlan_TrimsCode()
    {
        var tenant = new Tenant("A", "B");

        tenant.ChangePlan(" starter ");

        Assert.Equal("starter", tenant.PlanCode);
        Assert.Throws<ArgumentException>(() => tenant.ChangePlan(" "));
    }

    [Fact]
    public void StatusTransitions_UpdateAccessibility()
    {
        var tenant = new Tenant("A", "B");

        tenant.Suspend();
        Assert.Equal(TenantStatus.Suspended, tenant.Status);
        Assert.False(tenant.IsAccessible);

        tenant.Archive();
        Assert.Equal(TenantStatus.Archived, tenant.Status);
        Assert.False(tenant.IsAccessible);

        tenant.Activate();
        Assert.True(tenant.IsAccessible);
    }

    [Fact]
    public void SetMaintenance_TogglesFlag()
    {
        var tenant = new Tenant("A", "B");

        tenant.SetMaintenance(enabled: true);

        Assert.True(tenant.IsMaintenance);
    }
}
