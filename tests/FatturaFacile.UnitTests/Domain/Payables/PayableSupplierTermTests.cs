// <copyright file="PayableSupplierTermTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.UnitTests.Domain.Payables;

public sealed class PayableSupplierTermTests
{
    [Fact]
    public void New_IsActiveAndKeepsTheDiscount()
    {
        var supplier = Guid.NewGuid();

        var term = new PayableSupplierTerm(supplier, 2m, 10);

        Assert.Equal((supplier, 2m, 10, true), (term.SupplierId, term.SkontoPercentage, term.SkontoDays, term.IsActive));
        Assert.Null(term.TenantId);
    }

    [Fact]
    public void AssignTenant_StampsTheTenant()
    {
        var tenant = Guid.NewGuid();
        var term = new PayableSupplierTerm(Guid.NewGuid(), 2m, 10);

        term.AssignTenant(tenant);

        Assert.Equal(tenant, term.TenantId);
    }

    [Fact]
    public void SetSkontoAndDescribe_ReplaceTheTerms()
    {
        var term = new PayableSupplierTerm(Guid.NewGuid(), 2m, 10);

        term.SetSkonto(3m, 14);
        term.Describe(30, "30 days", "REF", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), isActive: false, "Notes");

        Assert.Equal((3m, 14, 30, "30 days"), (term.SkontoPercentage, term.SkontoDays, term.NetDays, term.Clause));
        Assert.Equal(("REF", "Notes", false), (term.Reference, term.Notes, term.IsActive));
    }

    [Theory]
    [InlineData("2026-06-01", true, true)]
    [InlineData("2025-12-31", true, false)]
    [InlineData("2027-01-01", true, false)]
    [InlineData("2026-01-01", true, true)]
    [InlineData("2026-12-31", true, true)]
    [InlineData("2026-06-01", false, false)]
    public void AppliesOn_RequiresAnActiveAgreementInsideItsValidity(string date, bool active, bool expected)
    {
        var term = new PayableSupplierTerm(Guid.NewGuid(), 2m, 10);
        term.Describe(null, null, null, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), active, null);

        Assert.Equal(expected, term.AppliesOn(DateOnly.Parse(date, System.Globalization.CultureInfo.InvariantCulture)));
    }

    [Fact]
    public void AppliesOn_WithoutBounds_AppliesToEveryDate()
    {
        var term = new PayableSupplierTerm(Guid.NewGuid(), 2m, 10);

        Assert.True(term.AppliesOn(new DateOnly(1999, 1, 1)));
    }
}
