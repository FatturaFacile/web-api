// <copyright file="AccountingTemplateLineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class AccountingTemplateLineTests
{
    [Fact]
    public void APlaceholderLine_IsBoundByItsKey()
    {
        var line = new AccountingTemplateLine("$expense", "debit", "amount");

        Assert.True(line.IsPlaceholder);
        Assert.Equal("expense", line.AccountKey);
        Assert.True(line.IsDebit);
        Assert.Null(line.Description);
    }

    [Fact]
    public void AFixedAccountLine_KeepsItsCode()
    {
        var line = new AccountingTemplateLine("2200", "credit", "tax", "VAT");

        Assert.False(line.IsPlaceholder);
        Assert.Equal("2200", line.AccountKey);
        Assert.False(line.IsDebit);
        Assert.Equal("VAT", line.Description);
    }
}
