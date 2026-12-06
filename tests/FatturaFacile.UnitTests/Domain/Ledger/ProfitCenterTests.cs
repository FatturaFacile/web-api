// <copyright file="ProfitCenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class ProfitCenterTests
{
    [Fact]
    public void NewCenter_IsActiveAndTrimsTheText()
    {
        var center = new ProfitCenter("  PC-1 ", " Retail ");

        Assert.Equal(("PC-1", "Retail", true), (center.Code, center.Name, center.IsActive));
        Assert.Null(center.TenantId);
        Assert.Null(center.CompanyId);
    }

    [Fact]
    public void NewCenter_RejectsABlankOrTooLongText()
    {
        Assert.Throws<ArgumentException>(() => new ProfitCenter(" ", "Name"));
        Assert.Throws<ArgumentException>(() => new ProfitCenter("PC", null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ProfitCenter(new string('c', DimensionRules.CodeMaxLength + 1), "Name"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ProfitCenter("PC", new string('n', DimensionRules.NameMaxLength + 1)));
    }

    [Fact]
    public void Apply_ChangesOnlyTheFieldsThatAreGiven()
    {
        var center = new ProfitCenter("PC-1", "Retail");

        center.Apply(code: null, name: "Wholesale", isActive: null);
        center.Apply(code: "PC-2", name: null, isActive: false);

        Assert.Equal(("PC-2", "Wholesale", false), (center.Code, center.Name, center.IsActive));
    }

    [Fact]
    public void Apply_RejectsABlankName()
    {
        var center = new ProfitCenter("PC-1", "Retail");

        Assert.Throws<ArgumentException>(() => center.Apply(code: null, name: " ", isActive: null));
    }

    [Fact]
    public void AssignTenantAndCompany_StoreThem()
    {
        var center = new ProfitCenter("PC-1", "Retail");
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        center.AssignTenant(tenant);
        center.AssignCompany(company);

        Assert.Equal((tenant, company), (center.TenantId, center.CompanyId));
    }
}
