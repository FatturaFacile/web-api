// <copyright file="SubledgerItemTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class SubledgerItemTests
{
    private static readonly DateOnly Posting = new(2026, 1, 15);
    private static readonly DateOnly Due = new(2026, 2, 14);

    [Fact]
    public void ACustomerItem_StartsOpenWithItsFullAmount()
    {
        var customer = Guid.NewGuid();
        var journal = Guid.NewGuid();

        var item = new CustomerSubledgerItem(customer, journal, Posting, Due, 120.5m);

        Assert.Equal((customer, journal, Posting, Due), (item.CustomerId, item.JournalEntryId, item.PostingDate, item.DueDate));
        Assert.Equal((120.5m, 120.5m), (item.OriginalAmount, item.OpenAmount));
        Assert.Equal(("EUR", "open", 0), (item.Currency, item.Status, item.DunningLevel));
        Assert.Null(item.LastDunningDate);
        Assert.Null(item.TenantId);
        Assert.Null(item.CompanyId);
    }

    [Fact]
    public void ACustomerItem_RecordsTheCurrencyTheSettlementAndTheDunning()
    {
        var item = new CustomerSubledgerItem(Guid.NewGuid(), Guid.NewGuid(), Posting, Due, 100m);
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        item.AssignTenant(tenant);
        item.AssignCompany(company);
        item.UseCurrency("chf");
        item.Settle(40m, SubledgerStatuses.Partial);
        item.RecordDunning(2, Due);

        Assert.Equal((tenant, company, "CHF"), (item.TenantId, item.CompanyId, item.Currency));
        Assert.Equal((40m, "partial"), (item.OpenAmount, item.Status));
        Assert.Equal((2, Due), (item.DunningLevel, item.LastDunningDate));
    }

    [Fact]
    public void ACustomerItem_RejectsInvalidChanges()
    {
        var item = new CustomerSubledgerItem(Guid.NewGuid(), Guid.NewGuid(), Posting, Due, 100m);

        Assert.Throws<ArgumentOutOfRangeException>(() => item.RecordDunning(-1, Due));
        Assert.Throws<ArgumentOutOfRangeException>(() => item.UseCurrency("EURO"));
        Assert.Throws<ArgumentException>(() => item.Settle(0m, " "));
    }

    [Fact]
    public void ASupplierItem_StartsOpenWithItsFullAmount()
    {
        var supplier = Guid.NewGuid();
        var journal = Guid.NewGuid();

        var item = new SupplierSubledgerItem(supplier, journal, Posting, Due, 75m);

        Assert.Equal((supplier, journal, Posting, Due), (item.SupplierId, item.JournalEntryId, item.PostingDate, item.DueDate));
        Assert.Equal((75m, 75m), (item.OriginalAmount, item.OpenAmount));
        Assert.Equal(("EUR", "open"), (item.Currency, item.Status));
        Assert.Null(item.TenantId);
        Assert.Null(item.CompanyId);
    }

    [Fact]
    public void ASupplierItem_RecordsTheCurrencyAndTheSettlement()
    {
        var item = new SupplierSubledgerItem(Guid.NewGuid(), Guid.NewGuid(), Posting, Due, 100m);
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        item.AssignTenant(tenant);
        item.AssignCompany(company);
        item.UseCurrency("usd");
        item.Settle(0m, SubledgerStatuses.Settled);

        Assert.Equal((tenant, company, "USD"), (item.TenantId, item.CompanyId, item.Currency));
        Assert.Equal((0m, "settled"), (item.OpenAmount, item.Status));
        Assert.Throws<ArgumentOutOfRangeException>(() => item.UseCurrency("US"));
        Assert.Throws<ArgumentException>(() => item.Settle(0m, string.Empty));
    }
}
