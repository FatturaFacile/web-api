// <copyright file="BankAccountTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;

namespace FatturaFacile.UnitTests.Domain.Banking;

public sealed class BankAccountTests
{
    [Fact]
    public void New_NormalizesTheIbanAndStartsActiveWithoutALedgerLink()
    {
        var account = new BankAccount(" Test bank ", "ch93 0076 2011 6238 5295 7");

        Assert.Equal(("Test bank", "CH9300762011623852957", "EUR"), (account.BankName, account.Iban, account.Currency));
        Assert.True(account.IsActive);
        Assert.False(account.IsDefault);
        Assert.Null(account.GlAccountId);
        Assert.Null(account.TenantId);
    }

    [Fact]
    public void New_RequiresABankNameAndAnIban()
    {
        _ = Assert.Throws<ArgumentException>(() => new BankAccount(" ", "CH9300762011623852957"));
        _ = Assert.Throws<ArgumentException>(() => new BankAccount("Bank", " "));
    }

    [Fact]
    public void Configure_LinksTheLedgerAccountAndSetsTheFlags()
    {
        var ledger = Guid.NewGuid();
        var account = new BankAccount("Bank", "CH9300762011623852957");

        account.Configure("chf", ledger, isDefault: true, isActive: false);

        Assert.Equal(("CHF", ledger, true, false), (account.Currency, account.GlAccountId, account.IsDefault, account.IsActive));
    }

    [Fact]
    public void Configure_RequiresACurrency() =>
        Assert.Throws<ArgumentException>(() => new BankAccount("Bank", "CH9300762011623852957").Configure(" ", null, false, true));

    [Fact]
    public void AssignTenantAndOpeningBalance_StoreTheValues()
    {
        var tenant = Guid.NewGuid();
        var account = new BankAccount("Bank", "CH9300762011623852957");

        account.AssignTenant(tenant);
        account.SetOpeningBalance(12.5m);

        Assert.Equal((tenant, 12.5m), (account.TenantId, account.OpeningBalance));
    }
}
