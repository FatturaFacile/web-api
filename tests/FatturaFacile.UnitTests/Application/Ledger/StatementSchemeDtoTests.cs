// <copyright file="StatementSchemeDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.StatementSchemes;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class StatementSchemeDtoTests
{
    [Fact]
    public void From_NullArguments_Throw()
    {
        var scheme = new StatementScheme("Income", StatementSchemeRules.IncomeStatement, null);

        Assert.Throws<ArgumentNullException>(() => StatementSchemeDto.From(null!, []));
        Assert.Throws<ArgumentNullException>(() => StatementSchemeDto.From(scheme, null!));
    }

    [Fact]
    public void From_CopiesTheSchemeAndItsRowsInOrder()
    {
        var scheme = new StatementScheme("Income", StatementSchemeRules.IncomeStatement, "Layout");
        var rows = new[]
        {
            new StatementSchemeRow(scheme.Id, 0, new StatementRowDefinition("R1", "Revenue", StatementSchemeRules.Accounts, null, ["3"], [])),
            new StatementSchemeRow(scheme.Id, 1, new StatementRowDefinition("R2", "Total", StatementSchemeRules.Subtotal, -1, [], [new StatementFormulaOperand("R1", 1)])),
        };

        var dto = StatementSchemeDto.From(scheme, rows);

        Assert.Equal((scheme.Id, "Income", "income_statement", "Layout", true), (dto.Id, dto.Name, dto.StatementType, dto.Description, dto.IsActive));
        Assert.Equal(["R1", "R2"], dto.Rows.Select(r => r.Code));
        Assert.Equal(1, dto.Rows[0].Sign);
        Assert.Equal(["3"], dto.Rows[0].AccountPrefixes);
        Assert.Equal((-1, "subtotal"), (dto.Rows[1].Sign, dto.Rows[1].RowType));
        Assert.Equal([new StatementFormulaOperand("R1", 1)], dto.Rows[1].Formula);
    }

    [Fact]
    public void From_ASchemeWithoutRows_HasAnEmptyRowList()
    {
        var dto = StatementSchemeDto.From(new StatementScheme("Balance", StatementSchemeRules.BalanceSheet, null), []);

        Assert.Empty(dto.Rows);
        Assert.Null(dto.Description);
    }
}
