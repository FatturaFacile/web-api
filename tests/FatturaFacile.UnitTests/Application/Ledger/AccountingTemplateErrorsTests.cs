// <copyright file="AccountingTemplateErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccountingTemplateErrorsTests
{
    [Fact]
    public void Missing_IsANotFoundError() =>
        Assert.Equal(AccountingTemplateErrors.NotFound, AccountingTemplateErrors.Missing().Code);

    [Fact]
    public void ReadOnly_IsAForbiddenError()
    {
        var error = AccountingTemplateErrors.ReadOnly();

        Assert.IsType<ForbiddenAccessException>(error);
        Assert.Equal(AccountingTemplateErrors.SystemReadonly, error.Code);
    }

    [Fact]
    public void Unbalanced_ReportsTheAmount() =>
        Assert.Equal([AccountingTemplateErrors.UnbalancedMessage], AccountingTemplateErrors.Unbalanced().Errors["amount"]);

    [Fact]
    public void AmountRequired_ReportsTheAmount() =>
        Assert.Equal(["A positive amount is required."], AccountingTemplateErrors.AmountRequired().Errors["amount"]);

    [Fact]
    public void RateRequired_ReportsTheTaxRate() =>
        Assert.Equal([AccountingTemplateErrors.RateRequiredMessage], AccountingTemplateErrors.RateRequired().Errors["tax_rate"]);

    [Fact]
    public void UnknownAccounts_ReportsEveryParameter()
    {
        var error = AccountingTemplateErrors.UnknownAccounts(["expense", "payable"]);

        Assert.Equal(["accounts.expense", "accounts.payable"], error.Errors.Keys.Order(StringComparer.Ordinal));
        Assert.Contains("expense", error.Errors["accounts.expense"][0], StringComparison.Ordinal);
    }

    [Fact]
    public void UnknownAccounts_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => AccountingTemplateErrors.UnknownAccounts(null!));
}
