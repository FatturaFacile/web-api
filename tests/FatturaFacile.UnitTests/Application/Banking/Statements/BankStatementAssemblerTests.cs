// <copyright file="BankStatementAssemblerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Banking.Statements;

public sealed class BankStatementAssemblerTests
{
    private readonly BankingHarness _harness = new();

    [Fact]
    public async Task Assemble_ListsTheLinesInOrderWithTheReconciledCount()
    {
        var statement = _harness.AddStatement();
        var first = _harness.AddLine(statement, amount: 10m, description: "one");
        var second = _harness.AddLine(statement, BankingVocabulary.Debit, 5m, "two");
        _ = _harness.AddLine(_harness.AddStatement());
        second.Categorize("tax", null, null, ruleId: null);

        var dto = await _harness.Assembler.AssembleAsync(statement, CancellationToken.None);

        Assert.Equal((statement.Id, "EUR", 1), (dto.Id, dto.Currency, dto.ReconciledEntries));
        Assert.Equal([first.Id, second.Id], dto.Lines!.Select(l => l.Id));
        Assert.Equal((true, "tax"), (dto.Lines![1].Reconciled, dto.Lines[1].ReconciliationCategory));
    }

    [Fact]
    public void Map_CopiesTheLineAndItsGrossAmount()
    {
        var line = _harness.AddLine(_harness.AddStatement(), amount: 10m, description: "one", counterpart: "Acme");

        var dto = _harness.Assembler.Map(line);

        Assert.Equal((line.Id, 10m, "one", "Acme", BankingVocabulary.Credit), (dto.Id, dto.Amount, dto.Description, dto.CounterpartName, dto.Direction));
    }

    [Fact]
    public async Task AssembleAndMap_CheckTheirArgument()
    {
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Assembler.AssembleAsync(null!, CancellationToken.None));
        _ = Assert.Throws<ArgumentNullException>(() => _harness.Assembler.Map(null!));
    }
}
