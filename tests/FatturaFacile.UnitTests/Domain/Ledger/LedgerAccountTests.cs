// <copyright file="LedgerAccountTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class LedgerAccountTests
{
    [Fact]
    public void Constructor_AppliesTheDefaults()
    {
        var account = NewAccount();

        Assert.Equal("1000", account.AccountCode);
        Assert.Equal("1000", account.HierarchyPath);
        Assert.Equal(1, account.Level);
        Assert.Equal(LedgerAccount.DefaultAccountClass, account.AccountClass);
        Assert.Equal(LedgerAccount.DefaultCurrency, account.Currency);
        Assert.Equal(LedgerAccount.DefaultStandard, account.Standard);
        Assert.True(account.IsActive);
        Assert.Empty(account.AllowedCurrencies);
    }

    [Fact]
    public void Constructor_RejectsAnUnknownType() =>
        Assert.Throws<ArgumentException>(() => new LedgerAccount("1", "n", "bogus", NormalBalances.Debit));

    [Fact]
    public void Constructor_RejectsAnUnknownBalance() =>
        Assert.Throws<ArgumentException>(() => new LedgerAccount("1", "n", LedgerAccountTypes.Asset, "bogus"));

    [Fact]
    public void Constructor_RejectsABlankCode() =>
        Assert.Throws<ArgumentException>(() => new LedgerAccount(" ", "n", LedgerAccountTypes.Asset, NormalBalances.Debit));

    [Fact]
    public void Recode_ChangesTheCodeAndResetsThePath()
    {
        var account = NewAccount();

        account.Recode("1100");

        Assert.Equal("1100", account.AccountCode);
        Assert.Equal("1100", account.HierarchyPath);
    }

    [Fact]
    public void Setters_ChangeTheFields()
    {
        var account = NewAccount();
        var vat = Guid.NewGuid();
        var costCenter = Guid.NewGuid();

        account.Rename("Bank");
        account.Describe(" Main ");
        account.SetAccountClass("detail");
        account.SetAccountType(LedgerAccountTypes.Liability);
        account.SetNormalBalance(NormalBalances.Credit);
        account.SetStandard("fr_pcg");
        account.SetVatCode(vat);
        account.SetDefaultCostCenter(costCenter);
        account.SetOpenItems(enabled: true);
        account.SetCostCenterMandatory(mandatory: true);
        account.SetSystem(isSystem: true);
        account.SetActive(active: false);
        account.SetTemplateCode("fr_pcg");
        account.SetStatutoryCode("101");
        account.SetReportingClass(ReportingClasses.All[0]);
        account.SetReconciliation(isReconciliation: true, "bank");

        Assert.Equal("Bank", account.Name);
        Assert.Equal("Main", account.Description);
        Assert.Equal("detail", account.AccountClass);
        Assert.Equal(LedgerAccountTypes.Liability, account.AccountType);
        Assert.Equal(NormalBalances.Credit, account.NormalBalance);
        Assert.Equal("fr_pcg", account.Standard);
        Assert.Equal(vat, account.VatCodeId);
        Assert.Equal(costCenter, account.DefaultCostCenterId);
        Assert.True(account.OpenItemsEnabled);
        Assert.True(account.IsCostCenterMandatory);
        Assert.True(account.IsSystem);
        Assert.False(account.IsActive);
        Assert.Equal("fr_pcg", account.TemplateCode);
        Assert.Equal("101", account.StatutoryCode);
        Assert.Equal(ReportingClasses.All[0], account.ReportingClass);
        Assert.True(account.IsReconciliationAccount);
        Assert.Equal("bank", account.ReconciliationType);
    }

    [Fact]
    public void SetAccountClass_FallsBackToTheDefaultWhenBlank()
    {
        var account = NewAccount();
        account.SetAccountClass("detail");

        account.SetAccountClass(" ");

        Assert.Equal(LedgerAccount.DefaultAccountClass, account.AccountClass);
    }

    [Fact]
    public void SetStandard_FallsBackToTheDefaultWhenBlank()
    {
        var account = NewAccount();
        account.SetStandard("fr_pcg");

        account.SetStandard(null);

        Assert.Equal(LedgerAccount.DefaultStandard, account.Standard);
    }

    [Fact]
    public void SetReportingClass_AcceptsBlankAndRejectsUnknown()
    {
        var account = NewAccount();
        account.SetReportingClass(ReportingClasses.All[0]);

        account.SetReportingClass(null);

        Assert.Null(account.ReportingClass);
        Assert.Throws<ArgumentException>(() => account.SetReportingClass("bogus"));
    }

    [Fact]
    public void SetCurrency_UppercasesAndFallsBackToTheDefault()
    {
        var account = NewAccount();

        account.SetCurrency("chf");
        Assert.Equal("CHF", account.Currency);

        account.SetCurrency(null);
        Assert.Equal(LedgerAccount.DefaultCurrency, account.Currency);
    }

    [Fact]
    public void SetCurrency_RejectsAWrongLength() =>
        Assert.Throws<ArgumentException>(() => NewAccount().SetCurrency("EU"));

    [Fact]
    public void SetAllowedCurrencies_NormalizesAndReplaces()
    {
        var account = NewAccount();

        account.SetAllowedCurrencies([" eur", "chf"]);
        Assert.Equal(["EUR", "CHF"], account.AllowedCurrencies);

        account.SetAllowedCurrencies(null);
        Assert.Empty(account.AllowedCurrencies);
    }

    [Theory]
    [InlineData("EU")]
    [InlineData("E1R")]
    public void SetAllowedCurrencies_RejectsMalformedCodes(string code) =>
        Assert.Throws<ArgumentException>(() => NewAccount().SetAllowedCurrencies([code]));

    [Fact]
    public void SetPostable_SyncsManualPosting()
    {
        var account = NewAccount();

        account.SetPostable(postable: true);
        Assert.True(account.IsPostable);
        Assert.True(account.AllowsManualPosting);

        account.SetPostable(postable: false);
        Assert.False(account.IsPostable);
        Assert.False(account.AllowsManualPosting);
    }

    [Fact]
    public void SetAllowsManualPosting_SyncsPostable()
    {
        var account = NewAccount();

        account.SetAllowsManualPosting(allowed: true);

        Assert.True(account.IsPostable);
        Assert.True(account.AllowsManualPosting);
    }

    [Fact]
    public void SetPostingFlags_AreIndependent()
    {
        var account = NewAccount();

        account.SetPostingFlags(postable: true, allowsManualPosting: false);

        Assert.True(account.IsPostable);
        Assert.False(account.AllowsManualPosting);
    }

    [Fact]
    public void AssignTenantAndCompany_StampTheOwners()
    {
        var account = NewAccount();
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        account.AssignTenant(tenant);
        account.AssignCompany(company);

        Assert.Equal(tenant, account.TenantId);
        Assert.Equal(company, account.CompanyId);
    }

    [Fact]
    public void PlaceUnder_BuildsTheLevelAndThePath()
    {
        var parent = NewAccount("1000");
        var child = NewAccount("1010");

        child.PlaceUnder(parent);

        Assert.Equal(parent.Id, child.ParentAccountId);
        Assert.Equal(2, child.Level);
        Assert.Equal("1000/1010", child.HierarchyPath);
    }

    [Fact]
    public void PlaceUnder_UsesTheCodeWhenTheParentHasNoPath()
    {
        var parent = NewAccount("1000");
        var child = NewAccount("1010");
        typeof(LedgerAccount).GetProperty(nameof(LedgerAccount.HierarchyPath))!.SetValue(parent, null);

        child.PlaceUnder(parent);

        Assert.Equal("1000/1010", child.HierarchyPath);
    }

    [Fact]
    public void PlaceUnder_NullPromotesToARoot()
    {
        var parent = NewAccount("1000");
        var child = NewAccount("1010");
        child.PlaceUnder(parent);

        child.PlaceUnder(null);

        Assert.Null(child.ParentAccountId);
        Assert.Equal(1, child.Level);
        Assert.Equal("1010", child.HierarchyPath);
    }

    private static LedgerAccount NewAccount(string code = "1000") => new(code, "Cash", LedgerAccountTypes.Asset, NormalBalances.Debit);
}
