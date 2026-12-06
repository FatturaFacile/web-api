// <copyright file="LedgerSettingsErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Settings;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerSettingsErrorsTests
{
    [Fact]
    public void PostingAccountType_NamesTheRoleAndTheAcceptedTypes()
    {
        var error = LedgerSettingsErrors.PostingAccountType("purchase_expense", ["expense", "cogs"]);

        var message = Assert.Single(error.Errors["posting_accounts.purchase_expense"]);
        Assert.Contains("[purchase_expense]", message, StringComparison.Ordinal);
        Assert.Contains("expense / cogs", message, StringComparison.Ordinal);
    }

    [Fact]
    public void PostingAccountType_RejectsNullTypes() =>
        Assert.Throws<ArgumentNullException>(() => LedgerSettingsErrors.PostingAccountType("rounding", null!));

    [Fact]
    public void FxProvisionAccountType_NamesTheAcceptedTypes()
    {
        var error = LedgerSettingsErrors.FxProvisionAccountType(["liability", "equity"]);

        Assert.Contains("liability / equity", Assert.Single(error.Errors["fx_unrealised_gain_provision_account_id"]), StringComparison.Ordinal);
    }

    [Fact]
    public void FxProvisionAccountType_RejectsNullTypes() =>
        Assert.Throws<ArgumentNullException>(() => LedgerSettingsErrors.FxProvisionAccountType(null!));

    [Fact]
    public void AccountingRoleMissing_IsAForbiddenError() =>
        Assert.Equal(LedgerSettingsErrors.AccountingRoleRequired, LedgerSettingsErrors.AccountingRoleMissing().Code);
}
