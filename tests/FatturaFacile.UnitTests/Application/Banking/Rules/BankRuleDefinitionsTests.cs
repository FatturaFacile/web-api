// <copyright file="BankRuleDefinitionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Rules;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Banking;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Banking.Rules;

public sealed class BankRuleDefinitionsTests
{
    [Fact]
    public void ForNew_TakesTheFieldsAndAppliesTheDefaults()
    {
        var minimal = BankRuleDefinitions.ForNew(new CreateBankReconciliationRuleCommand { Name = Opt.S("  Fees "), Category = Opt.S("bank_fee") });
        var full = BankRuleDefinitions.ForNew(new CreateBankReconciliationRuleCommand
        {
            Name = Opt.S("Rent"),
            Category = Opt.S("other"),
            Priority = Opt.I(3),
            IsActive = Opt.B(false),
            Direction = Opt.S("debit"),
            ExpectedAmount = new Optional<decimal?>(900m),
            AmountTolerance = new Optional<decimal?>(2m),
            MinAmount = new Optional<decimal?>(1m),
            MaxAmount = new Optional<decimal?>(2000m),
            ReferenceContains = Opt.S("r"),
            DescriptionContains = Opt.S("d"),
            CounterpartyIban = Opt.S("CH93"),
            CounterpartyNameContains = Opt.S("n"),
            LedgerAccountCode = Opt.S("6570"),
        });

        Assert.Equal(("Fees", BankReconciliationRule.DefaultPriority, true, 0m), (minimal.Name, minimal.Priority, minimal.IsActive, minimal.AmountTolerance));
        Assert.Equal(("Rent", 3, false, "debit", 900m, 2m), (full.Name, full.Priority, full.IsActive, full.Direction, full.ExpectedAmount, full.AmountTolerance));
        Assert.Equal((1m, 2000m, "r", "d", "CH93", "n", "6570"), (full.MinAmount, full.MaxAmount, full.ReferenceContains, full.DescriptionContains, full.CounterpartyIban, full.CounterpartyNameContains, full.LedgerAccountCode));
        _ = Assert.Throws<ArgumentNullException>(() => BankRuleDefinitions.ForNew(null!));
    }

    [Fact]
    public void Merge_KeepsTheStoredValuesForAbsentFieldsAndClearsTheNullOnes()
    {
        var rule = new BankReconciliationRule(new BankRuleDefinition { Name = "Fees", Category = "bank_fee", Direction = "debit", ExpectedAmount = 5m, Priority = 7, ReferenceContains = "r" });

        var untouched = BankRuleDefinitions.Merge(rule, new UpdateBankReconciliationRuleCommand(rule.Id));
        var changed = BankRuleDefinitions.Merge(rule, new UpdateBankReconciliationRuleCommand(rule.Id)
        {
            Name = Opt.S(" New "),
            Category = Opt.S("tax"),
            Priority = Opt.I(9),
            IsActive = Opt.B(false),
            Direction = Opt.S(null),
            ExpectedAmount = new Optional<decimal?>(null),
            AmountTolerance = new Optional<decimal?>(1m),
            ReferenceContains = Opt.S(null),
        });

        Assert.Equal(("Fees", "bank_fee", 7, true, "debit", 5m), (untouched.Name, untouched.Category, untouched.Priority, untouched.IsActive, untouched.Direction, untouched.ExpectedAmount));
        Assert.Equal(("New", "tax", 9, false, null, null, 1m, null), (changed.Name, changed.Category, changed.Priority, changed.IsActive, changed.Direction, changed.ExpectedAmount, changed.AmountTolerance, changed.ReferenceContains));
        _ = Assert.Throws<ArgumentNullException>(() => BankRuleDefinitions.Merge(null!, new UpdateBankReconciliationRuleCommand(Guid.NewGuid())));
        _ = Assert.Throws<ArgumentNullException>(() => BankRuleDefinitions.Merge(rule, null!));
    }

    [Fact]
    public void RuleId_IsNullOnCreateAndTheIdOnUpdate()
    {
        var id = Guid.NewGuid();

        Assert.Null(new CreateBankReconciliationRuleCommand().RuleId);
        Assert.Equal(id, new UpdateBankReconciliationRuleCommand(id).RuleId);
    }
}
