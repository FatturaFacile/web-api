// <copyright file="BankRuleValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Rules;
using FatturaFacile.Application.Messaging;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Banking.Rules;

public sealed class BankRuleValidatorsTests
{
    private readonly BankingHarness _harness = new();

    [Fact]
    public async Task Create_AcceptsAMinimalAndAFullRule()
    {
        var validator = new CreateBankReconciliationRuleCommandValidator(_harness.Rules, _harness.Posting.Ledger.Accounts);
        var full = Valid() with
        {
            Priority = Opt.I(5),
            IsActive = Opt.B(true),
            Direction = Opt.S("debit"),
            ExpectedAmount = new Optional<decimal?>(10m),
            AmountTolerance = new Optional<decimal?>(1m),
            MinAmount = new Optional<decimal?>(1m),
            MaxAmount = new Optional<decimal?>(20m),
            ReferenceContains = Opt.S("r"),
            DescriptionContains = Opt.S("d"),
            CounterpartyNameContains = Opt.S("n"),
            CounterpartyIban = Opt.S("CH9300762011623852957"),
            LedgerAccountCode = Opt.S("6570"),
        };

        Assert.Empty((await validator.ValidateAsync(Valid())).Errors);
        Assert.Empty((await validator.ValidateAsync(full)).Errors);
    }

    [Fact]
    public async Task Create_RequiresANameAndACategory()
    {
        var validator = new CreateBankReconciliationRuleCommandValidator(_harness.Rules, _harness.Posting.Ledger.Accounts);

        Assert.Equal(["name", "category"], Fields(await validator.ValidateAsync(new CreateBankReconciliationRuleCommand())));
        Assert.Equal(["name"], Fields(await validator.ValidateAsync(Valid() with { Name = Opt.S(new string('n', 121)) })));
        Assert.Equal(["category"], Fields(await validator.ValidateAsync(Valid() with { Category = Opt.S("invoice") })));
    }

    [Fact]
    public async Task Create_RefusesADuplicateName()
    {
        _ = _harness.AddRule(BankingHarness.Definition("Fees"));
        var validator = new CreateBankReconciliationRuleCommandValidator(_harness.Rules, _harness.Posting.Ledger.Accounts);

        Assert.Equal(["name"], Fields(await validator.ValidateAsync(Valid())));
    }

    [Fact]
    public async Task Update_OnlyChecksTheFieldsThatAreSentAndAllowsItsOwnName()
    {
        var rule = _harness.AddRule(BankingHarness.Definition("Fees"));
        _ = _harness.AddRule(BankingHarness.Definition("Rent"));
        var validator = new UpdateBankReconciliationRuleCommandValidator(_harness.Rules, _harness.Posting.Ledger.Accounts);

        Assert.Empty((await validator.ValidateAsync(new UpdateBankReconciliationRuleCommand(rule.Id))).Errors);
        Assert.Empty((await validator.ValidateAsync(new UpdateBankReconciliationRuleCommand(rule.Id) { Name = Opt.S("Fees") })).Errors);
        Assert.Equal(["name"], Fields(await validator.ValidateAsync(new UpdateBankReconciliationRuleCommand(rule.Id) { Name = Opt.S("Rent") })));
        Assert.Equal(["category"], Fields(await validator.ValidateAsync(new UpdateBankReconciliationRuleCommand(rule.Id) { Category = Opt.S(null) })));
    }

    [Fact]
    public async Task Validators_CheckTheNumbersTheDirectionTheTextsAndTheLedgerCode()
    {
        var validator = new CreateBankReconciliationRuleCommandValidator(_harness.Rules, _harness.Posting.Ledger.Accounts);
        var text = new string('t', 141);

        Assert.Equal(["priority"], Fields(await validator.ValidateAsync(Valid() with { Priority = Opt.I(0) })));
        Assert.Equal(["priority"], Fields(await validator.ValidateAsync(Valid() with { Priority = Opt.I(null) })));
        Assert.Equal(["is_active"], Fields(await validator.ValidateAsync(Valid() with { IsActive = Opt.B(null) })));
        Assert.Equal(["direction"], Fields(await validator.ValidateAsync(Valid() with { Direction = Opt.S("up") })));
        Assert.Equal(["expected_amount"], Fields(await validator.ValidateAsync(Valid() with { ExpectedAmount = new Optional<decimal?>(0m) })));
        Assert.Equal(["expected_amount"], Fields(await validator.ValidateAsync(Valid() with { ExpectedAmount = new Optional<decimal?>(10_000_000_000_000m) })));
        Assert.Equal(["amount_tolerance"], Fields(await validator.ValidateAsync(Valid() with { AmountTolerance = new Optional<decimal?>(null) })));
        Assert.Equal(["amount_tolerance"], Fields(await validator.ValidateAsync(Valid() with { AmountTolerance = new Optional<decimal?>(2_000_000m) })));
        Assert.Equal(["min_amount"], Fields(await validator.ValidateAsync(Valid() with { MinAmount = new Optional<decimal?>(-1m) })));
        Assert.Equal(["max_amount"], Fields(await validator.ValidateAsync(Valid() with { MaxAmount = new Optional<decimal?>(-1m) })));
        Assert.Equal(["max_amount"], Fields(await validator.ValidateAsync(Valid() with { MinAmount = new Optional<decimal?>(10m), MaxAmount = new Optional<decimal?>(5m) })));
        Assert.Equal(
            ["reference_contains", "description_contains", "counterparty_name_contains", "counterparty_iban"],
            Fields(await validator.ValidateAsync(Valid() with { ReferenceContains = Opt.S(text), DescriptionContains = Opt.S(text), CounterpartyNameContains = Opt.S(text), CounterpartyIban = Opt.S("1234") })));
        Assert.Equal(["ledger_account_code"], Fields(await validator.ValidateAsync(Valid() with { LedgerAccountCode = Opt.S("bad code") })));
        Assert.Equal(["ledger_account_code"], Fields(await validator.ValidateAsync(Valid() with { LedgerAccountCode = Opt.S("9999") })));
    }

    [Fact]
    public void Validators_RejectNullRepositories()
    {
        _ = Assert.Throws<ArgumentNullException>(() => new CreateBankReconciliationRuleCommandValidator(null!, _harness.Posting.Ledger.Accounts));
        _ = Assert.Throws<ArgumentNullException>(() => new UpdateBankReconciliationRuleCommandValidator(_harness.Rules, null!));
    }

    private static string[] Fields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];

    private static CreateBankReconciliationRuleCommand Valid() => new() { Name = Opt.S("Fees"), Category = Opt.S("bank_fee") };
}
