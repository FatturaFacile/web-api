// <copyright file="BankingMappingProfileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Banking.Rules;
using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.Banking;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Mapping;

public sealed class BankingMappingProfileTests
{
    private readonly IMapper _mapper = TestMapper.Create();

    [Fact]
    public void Configuration_IsValid() =>
        new MapperConfiguration(cfg => cfg.AddProfile<BankingMappingProfile>(), NullLoggerFactory.Instance).AssertConfigurationIsValid();

    [Fact]
    public void Map_Statement_CopiesTheFieldsWithoutTheAssembledParts()
    {
        var statement = new BankStatement(BankingVocabulary.Camt053, "CH93", new DateOnly(2026, 7, 5), "EUR");
        statement.SetBalances(1m, 2m);
        statement.SetTotals(3, 1, 10m, 4m);

        var dto = _mapper.Map<BankStatementDto>(statement);

        Assert.Equal((statement.Id, "CH93", 1m, 2m, 3, 1, 10m, 4m, "draft"), (dto.Id, dto.AccountIban, dto.OpeningBalance, dto.ClosingBalance, dto.TotalEntries, dto.DuplicateLines, dto.TotalCredits, dto.TotalDebits, dto.Status));
        Assert.Null(dto.Lines);
        Assert.Null(dto.ReconciledEntries);
    }

    [Fact]
    public void Map_Line_CopiesTheMovementAndTheReconciliation()
    {
        var line = new BankStatementLine(Guid.NewGuid(), 1, new DateOnly(2026, 7, 5), BankingVocabulary.Debit, 12m, "EUR", new string('a', 64));
        line.SetDetails("ref", null, "desc", "Acme", "CH93", null, 1m);
        line.Categorize("tax", "6700", "n", ruleId: null);

        var dto = _mapper.Map<BankStatementLineDto>(line);

        Assert.Equal((12m, 13m, "ref", "Acme", true, "tax", "6700"), (dto.Amount, dto.GrossAmount, dto.Reference, dto.CounterpartName, dto.Reconciled, dto.ReconciliationCategory, dto.LedgerAccountCode));
    }

    [Fact]
    public void Map_Rule_CopiesTheDefinition()
    {
        var rule = new BankReconciliationRule(new BankRuleDefinition { Name = "Fees", Category = "bank_fee", Priority = 4, ExpectedAmount = 5m });

        var dto = _mapper.Map<BankReconciliationRuleDto>(rule);

        Assert.Equal((rule.Id, "Fees", "bank_fee", 4, 5m), (dto.Id, dto.Name, dto.Category, dto.Priority, dto.ExpectedAmount));
    }
}
