// <copyright file="StatementSchemeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class StatementSchemeTests
{
    [Fact]
    public void NewScheme_IsActiveAndTrimsTheText()
    {
        var scheme = new StatementScheme("  Income  ", StatementSchemeRules.IncomeStatement, "  Layout ");

        Assert.Equal(("Income", "income_statement", "Layout", true), (scheme.Name, scheme.StatementType, scheme.Description, scheme.IsActive));
        Assert.Null(scheme.TenantId);
    }

    [Fact]
    public void NewScheme_TurnsABlankDescriptionIntoNull()
    {
        Assert.Null(new StatementScheme("Balance", StatementSchemeRules.BalanceSheet, " ").Description);
        Assert.Null(new StatementScheme("Balance", StatementSchemeRules.BalanceSheet, null).Description);
    }

    [Fact]
    public void NewScheme_RejectsInvalidValues()
    {
        Assert.Throws<ArgumentException>(() => new StatementScheme(" ", StatementSchemeRules.BalanceSheet, null));
        Assert.Throws<ArgumentException>(() => new StatementScheme("Name", "cash_flow", null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StatementScheme(new string('n', StatementSchemeRules.NameMaxLength + 1), StatementSchemeRules.BalanceSheet, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StatementScheme("Name", StatementSchemeRules.BalanceSheet, new string('d', StatementSchemeRules.DescriptionMaxLength + 1)));
    }

    [Fact]
    public void AssignTenant_StoresIt()
    {
        var scheme = new StatementScheme("Name", StatementSchemeRules.BalanceSheet, null);
        var tenant = Guid.NewGuid();

        scheme.AssignTenant(tenant);

        Assert.Equal(tenant, scheme.TenantId);
    }
}
