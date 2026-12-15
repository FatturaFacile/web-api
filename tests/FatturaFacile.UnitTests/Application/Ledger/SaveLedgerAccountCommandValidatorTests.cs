// <copyright file="SaveLedgerAccountCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accounts;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveLedgerAccountCommandValidatorTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsAMinimalCommand()
    {
        var result = await CreateValidator().ValidateAsync(Valid());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheCodeTheTypeAndTheBalance()
    {
        var result = await CreateValidator().ValidateAsync(new SaveLedgerAccountCommand());

        var fields = result.Errors.ConvertAll(e => e.PropertyName);
        Assert.Contains("account_code", fields);
        Assert.Contains("account_type", fields);
        Assert.Contains("normal_balance", fields);
        Assert.Contains("name", fields);
    }

    [Fact]
    public async Task Validate_AcceptsTheAccountNameInsteadOfTheName()
    {
        var result = await CreateValidator().ValidateAsync(Valid() with { Name = default, AccountName = Opt.S("Cash") });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RejectsADuplicateCode()
    {
        _ = _harness.AddAccount("1000");

        var result = await CreateValidator().ValidateAsync(Valid());

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "account_code", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_IgnoresTheAccountBeingUpdatedWhenCheckingTheCode()
    {
        var existing = _harness.AddAccount("1000");

        var result = await CreateValidator().ValidateAsync(Valid() with { Id = existing.Id });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RejectsALongCode()
    {
        var result = await CreateValidator().ValidateAsync(Valid() with { AccountCode = Opt.S(new string('9', LedgerAccount.CodeMaxLength + 1)) });

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "account_code", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsLongTexts()
    {
        var command = Valid() with
        {
            Name = Opt.S(new string('n', LedgerAccount.NameMaxLength + 1)),
            AccountName = Opt.S(new string('n', LedgerAccount.NameMaxLength + 1)),
            Description = Opt.S(new string('d', LedgerAccount.DescriptionMaxLength + 1)),
            AccountClass = Opt.S(new string('c', LedgerAccount.ClassMaxLength + 1)),
            ReconciliationType = Opt.S(new string('r', LedgerAccount.ReconciliationTypeMaxLength + 1)),
            TemplateCode = Opt.S(new string('t', LedgerAccount.CodeMaxLength + 1)),
            StatutoryCode = Opt.S(new string('s', LedgerAccount.CodeMaxLength + 1)),
        };

        var result = await CreateValidator().ValidateAsync(command);

        var fields = result.Errors.ConvertAll(e => e.PropertyName);
        Assert.Contains("name", fields);
        Assert.Contains("account_name", fields);
        Assert.Contains("description", fields);
        Assert.Contains("account_class", fields);
        Assert.Contains("reconciliation_type", fields);
        Assert.Contains("template_code", fields);
        Assert.Contains("statutory_code", fields);
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownTypeBalanceAndReportingClass()
    {
        var command = Valid() with
        {
            AccountType = Opt.S("bogus"),
            NormalBalance = Opt.S("bogus"),
            ReportingClass = Opt.S("bogus"),
        };

        var result = await CreateValidator().ValidateAsync(command);

        var fields = result.Errors.ConvertAll(e => e.PropertyName);
        Assert.Contains("account_type", fields);
        Assert.Contains("normal_balance", fields);
        Assert.Contains("reporting_class", fields);
    }

    [Fact]
    public async Task Validate_RejectsACurrencyOfTheWrongLength()
    {
        var result = await CreateValidator().ValidateAsync(Valid() with { Currency = Opt.S("EU") });

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "currency", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsMalformedAllowedCurrencies()
    {
        var result = await CreateValidator().ValidateAsync(Valid() with { AllowedCurrencies = Opt.L("EUR", "E1R", "EU") });

        Assert.Equal(["allowed_currencies.1", "allowed_currencies.2"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownParent()
    {
        var result = await CreateValidator().ValidateAsync(Valid() with { ParentAccountId = new Optional<Guid?>(Guid.NewGuid()) });

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "parent_account_id", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_AcceptsAnExistingParent()
    {
        var parent = _harness.AddAccount("1");

        var result = await CreateValidator().ValidateAsync(Valid() with { ParentAccountId = new Optional<Guid?>(parent.Id) });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_ChecksTheVatCodeAndTheCostCenter()
    {
        _harness.References.Setup(r => r.CostCenterExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var result = await CreateValidator().ValidateAsync(Valid() with
        {
            VatCodeId = new Optional<Guid?>(Guid.NewGuid()),
            DefaultCostCenterId = new Optional<Guid?>(Guid.NewGuid()),
        });

        var fields = result.Errors.ConvertAll(e => e.PropertyName);
        Assert.Contains("vat_code_id", fields);
        Assert.Contains("default_cost_center_id", fields);
    }

    [Fact]
    public async Task Validate_AcceptsReferencesThatExist()
    {
        _harness.References.Setup(r => r.VatCodeExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _harness.References.Setup(r => r.CostCenterExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await CreateValidator().ValidateAsync(Valid() with
        {
            VatCodeId = new Optional<Guid?>(Guid.NewGuid()),
            DefaultCostCenterId = new Optional<Guid?>(Guid.NewGuid()),
        });

        Assert.True(result.IsValid);
    }

    private static SaveLedgerAccountCommand Valid() => new()
    {
        AccountCode = Opt.S("1000"),
        Name = Opt.S("Cash"),
        AccountType = Opt.S(LedgerAccountTypes.Asset),
        NormalBalance = Opt.S(NormalBalances.Debit),
    };

    private SaveLedgerAccountCommandValidator CreateValidator() => new(_harness.Accounts, _harness.References.Object);
}
