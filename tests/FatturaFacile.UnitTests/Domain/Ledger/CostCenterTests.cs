// <copyright file="CostCenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class CostCenterTests
{
    [Fact]
    public void NewCenter_IsActiveAndTrimsTheText()
    {
        var center = new CostCenter("  CC-1 ", " Marketing ");

        Assert.Equal(("CC-1", "Marketing", true), (center.Code, center.Name, center.IsActive));
        Assert.Null(center.TenantId);
        Assert.Null(center.CompanyId);
    }

    [Fact]
    public void NewCenter_RejectsABlankOrTooLongText()
    {
        Assert.Throws<ArgumentException>(() => new CostCenter(" ", "Name"));
        Assert.Throws<ArgumentException>(() => new CostCenter("CC", null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CostCenter(new string('c', DimensionRules.CodeMaxLength + 1), "Name"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CostCenter("CC", new string('n', DimensionRules.NameMaxLength + 1)));
    }

    [Fact]
    public void Apply_ChangesOnlyTheFieldsThatAreGiven()
    {
        var center = new CostCenter("CC-1", "Marketing");

        center.Apply(code: null, name: "Sales", isActive: null);
        center.Apply(code: "CC-2", name: null, isActive: false);

        Assert.Equal(("CC-2", "Sales", false), (center.Code, center.Name, center.IsActive));
    }

    [Fact]
    public void Apply_RejectsABlankCode()
    {
        var center = new CostCenter("CC-1", "Marketing");

        Assert.Throws<ArgumentException>(() => center.Apply(code: " ", name: null, isActive: null));
    }

    [Fact]
    public void AssignTenantAndCompany_StoreThem()
    {
        var center = new CostCenter("CC-1", "Marketing");
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        center.AssignTenant(tenant);
        center.AssignCompany(company);

        Assert.Equal((tenant, company), (center.TenantId, center.CompanyId));
    }
}
