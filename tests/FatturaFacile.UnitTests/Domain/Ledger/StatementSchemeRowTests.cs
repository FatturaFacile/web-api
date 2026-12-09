// <copyright file="StatementSchemeRowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class StatementSchemeRowTests
{
    [Fact]
    public void NewRow_StoresTheFieldsAndDefaultsTheSign()
    {
        var scheme = Guid.NewGuid();

        var row = new StatementSchemeRow(scheme, 4, Definition(code: " R1 ", label: " Revenue "));

        Assert.Equal((scheme, 4, "R1", "Revenue", "accounts", 1), (row.SchemeId, row.SortOrder, row.Code, row.Label, row.RowType, row.Sign));
        Assert.Equal(["3", "4"], row.AccountPrefixes);
        Assert.Empty(row.Formula);
        Assert.Equal("[\"3\",\"4\"]", row.AccountPrefixesJson);
        Assert.Equal("[]", row.FormulaJson);
    }

    [Fact]
    public void NewRow_KeepsAnExplicitNegativeSign()
    {
        var row = new StatementSchemeRow(Guid.NewGuid(), 0, Definition(sign: -1));

        Assert.Equal(-1, row.Sign);
    }

    [Fact]
    public void NewRow_RoundTripsTheFormulaOperandsWithAndWithoutSign()
    {
        var row = new StatementSchemeRow(
            Guid.NewGuid(),
            1,
            Definition(rowType: StatementSchemeRules.Subtotal, prefixes: [], formula: [new StatementFormulaOperand("R1", 1), new StatementFormulaOperand("R2", null)]));

        Assert.Equal([new StatementFormulaOperand("R1", 1), new StatementFormulaOperand("R2", null)], row.Formula);
        Assert.Equal(/*lang=json,strict*/ "[{\"row\":\"R1\",\"sign\":1},{\"row\":\"R2\"}]", row.FormulaJson);
    }

    [Fact]
    public void NewRow_RejectsInvalidValues()
    {
        var scheme = Guid.NewGuid();

        Assert.Throws<ArgumentNullException>(() => new StatementSchemeRow(scheme, 0, null!));
        Assert.Throws<ArgumentException>(() => new StatementSchemeRow(scheme, 0, Definition(code: " ")));
        Assert.Throws<ArgumentException>(() => new StatementSchemeRow(scheme, 0, Definition(label: " ")));
        Assert.Throws<ArgumentException>(() => new StatementSchemeRow(scheme, 0, Definition(rowType: "total")));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StatementSchemeRow(scheme, 0, Definition(sign: 2)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StatementSchemeRow(scheme, 0, Definition(code: new string('c', StatementSchemeRules.RowCodeMaxLength + 1))));
    }

    [Fact]
    public void AssignTenant_StoresIt()
    {
        var row = new StatementSchemeRow(Guid.NewGuid(), 0, Definition());
        var tenant = Guid.NewGuid();

        row.AssignTenant(tenant);

        Assert.Equal(tenant, row.TenantId);
    }

    private static StatementRowDefinition Definition(
        string code = "R1",
        string label = "Revenue",
        string rowType = StatementSchemeRules.Accounts,
        int? sign = null,
        IReadOnlyList<string>? prefixes = null,
        IReadOnlyList<StatementFormulaOperand>? formula = null) =>
        new(code, label, rowType, sign, prefixes ?? ["3", "4"], formula ?? []);
}
