// <copyright file="BankRuleDefinitionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;

namespace FatturaFacile.UnitTests.Domain.Banking;

public sealed class BankRuleDefinitionTests
{
    [Fact]
    public void New_TakesTheDefaults()
    {
        var definition = new BankRuleDefinition { Name = "Fees", Category = "bank_fee" };

        Assert.Equal((BankReconciliationRule.DefaultPriority, true, 0m), (definition.Priority, definition.IsActive, definition.AmountTolerance));
        Assert.Null(definition.Direction);
        Assert.Null(definition.ExpectedAmount);
        Assert.Null(definition.LedgerAccountCode);
    }
}
