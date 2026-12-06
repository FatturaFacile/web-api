// <copyright file="PostingAccountRolesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class PostingAccountRolesTests
{
    [Fact]
    public void All_ListsTwentyDistinctRoles()
    {
        Assert.Equal(20, PostingAccountRoles.All.Count);
        Assert.Equal(20, PostingAccountRoles.All.Distinct(StringComparer.Ordinal).Count());
    }

    [Theory]
    [InlineData("sales_revenue", true)]
    [InlineData("bad_debt_provision", true)]
    [InlineData("nothing", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValid_RecognisesTheRoles(string? role, bool expected) =>
        Assert.Equal(expected, PostingAccountRoles.IsValid(role));

    [Fact]
    public void AllowedAccountTypes_AreDefinedForEveryRole() =>
        Assert.All(PostingAccountRoles.All, role => Assert.NotEmpty(PostingAccountRoles.AllowedAccountTypes(role)));

    [Theory]
    [InlineData("sales_revenue", "revenue")]
    [InlineData("purchase_expense", "expense,cogs")]
    [InlineData("output_vat", "liability")]
    [InlineData("input_vat", "asset")]
    [InlineData("retained_earnings", "equity")]
    [InlineData("fx_unrealised_gain_provision", "liability,equity")]
    [InlineData("fx_realised_loss", "expense")]
    [InlineData("rounding", "revenue,expense")]
    [InlineData("accrued_expense", "liability")]
    [InlineData("bad_debt_provision", "asset")]
    public void AllowedAccountTypes_FollowTheRole(string role, string expected) =>
        Assert.Equal(expected.Split(','), PostingAccountRoles.AllowedAccountTypes(role));

    [Theory]
    [InlineData("nothing")]
    [InlineData(null)]
    public void AllowedAccountTypes_RejectsAnUnknownRole(string? role) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => PostingAccountRoles.AllowedAccountTypes(role!));

    [Theory]
    [InlineData("sales_revenue", "accounting", "accounts", "revenue_account_code")]
    [InlineData("purchase_expense", "accounting", "accounts", "cost_account_code")]
    [InlineData("output_vat", "accounting", "accounts", "output_vat_account_code")]
    [InlineData("input_vat", "accounting", "accounts", "input_vat_account_code")]
    [InlineData("receivables", "accounting", "accounts", "receivables_account_code")]
    [InlineData("payables", "accounting", "accounts", "payables_account_code")]
    [InlineData("rounding", "accounting", "accounts", "rounding_account_code")]
    [InlineData("cash_discount_received", "accounting", "accounts", "cash_discount_account_code")]
    [InlineData("prepaid_expense", "accounting", "accounts", "prepaid_expense_account_code")]
    [InlineData("deferred_revenue", "accounting", "accounts", "deferred_revenue_account_code")]
    [InlineData("accrued_revenue", "accounting", "accounts", "accrued_revenue_account_code")]
    [InlineData("accrued_expense", "accounting", "accounts", "accrued_expense_account_code")]
    [InlineData("bad_debt_expense", "accounting", "accounts", "bad_debt_expense_account_code")]
    [InlineData("bad_debt_provision", "accounting", "accounts", "bad_debt_provision_account_code")]
    [InlineData("fx_unrealised_gain", "banking", "ledger_defaults", "fx_unrealised_gain_account_code")]
    [InlineData("fx_unrealised_gain_provision", "banking", "ledger_defaults", "fx_unrealised_gain_provision_account_code")]
    [InlineData("fx_unrealised_loss", "banking", "ledger_defaults", "fx_unrealised_loss_account_code")]
    public void PreferencePath_PointsToTheTenantPreference(string role, string group, string nested, string key) =>
        Assert.Equal((group, nested, key), PostingAccountRoles.PreferencePath(role));

    [Theory]
    [InlineData("retained_earnings")]
    [InlineData("fx_realised_gain")]
    [InlineData("fx_realised_loss")]
    public void PreferencePath_IsAbsentForTheRolesWithoutAPreference(string role) =>
        Assert.Null(PostingAccountRoles.PreferencePath(role));
}
