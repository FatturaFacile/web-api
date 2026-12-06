// <copyright file="AccountingTemplateRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class AccountingTemplateRulesTests
{
    [Theory]
    [InlineData("PAYROLL_ALLOCATION", true)]
    [InlineData("A-1_B", true)]
    [InlineData("payroll", false)]
    [InlineData("WITH SPACE", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsCode_AcceptsCapitalLettersDigitsUnderscoreAndHyphen(string? code, bool expected) =>
        Assert.Equal(expected, AccountingTemplateRules.IsCode(code));

    [Theory]
    [InlineData("salary_expense", true)]
    [InlineData("a1", true)]
    [InlineData("1a", false)]
    [InlineData("Upper", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsParameterKey_StartsWithALowercaseLetter(string? key, bool expected) =>
        Assert.Equal(expected, AccountingTemplateRules.IsParameterKey(key));

    [Fact]
    public void Vocabulary_MatchesLaravel()
    {
        Assert.Equal(["general", "payroll", "interest", "self_invoice", "advance", "expense", "revenue", "vat", "tax"], AccountingTemplateRules.Categories);
        Assert.Equal(["standard", "adjusting"], AccountingTemplateRules.JournalTypes);
        Assert.Equal(["statutory", "tax", "ifrs"], AccountingTemplateRules.LedgerTypes);
        Assert.Equal(["account", "amount", "rate"], AccountingTemplateRules.ParameterTypes);
        Assert.Equal(["debit", "credit"], AccountingTemplateRules.Sides);
        Assert.Equal(["amount", "tax", "gross"], AccountingTemplateRules.AmountKinds);
        Assert.Equal(["it", "de", "fr", "en"], AccountingTemplateRules.NameLocales);
        Assert.Equal(["01", "02", "03", "statutory", "tax", "ifrs"], AccountingTemplateRules.LedgerBooks);
        Assert.Equal(3, AccountingTemplateRules.MaxLedgerBooks);
    }
}
