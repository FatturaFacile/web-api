// <copyright file="LedgerBudgetLineDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Budgets;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerBudgetLineDtoTests
{
    [Fact]
    public void From_WritesTheAmountWithFourDecimals()
    {
        var account = Guid.NewGuid();
        var center = Guid.NewGuid();

        var dto = LedgerBudgetLineDto.From(new LedgerBudgetLine(Guid.NewGuid(), account, center, 4, 10m));

        Assert.Equal((account, center, 4, "10.0000"), (dto.AccountId, dto.CostCenterId, dto.PeriodNumber, dto.Amount));
    }

    [Fact]
    public void From_RejectsANullLine() =>
        Assert.Throws<ArgumentNullException>(() => LedgerBudgetLineDto.From(null!));
}
