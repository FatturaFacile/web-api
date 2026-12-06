// <copyright file="StatementSchemeRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class StatementSchemeRulesTests
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(-1, true)]
    [InlineData(0, false)]
    [InlineData(2, false)]
    public void IsSign_AcceptsOnlyOneAndMinusOne(int sign, bool expected) =>
        Assert.Equal(expected, StatementSchemeRules.IsSign(sign));

    [Fact]
    public void Vocabularies_ListTheAcceptedValues()
    {
        Assert.Equal(["income_statement", "balance_sheet"], StatementSchemeRules.StatementTypes);
        Assert.Equal(["heading", "accounts", "subtotal"], StatementSchemeRules.RowTypes);
    }
}
