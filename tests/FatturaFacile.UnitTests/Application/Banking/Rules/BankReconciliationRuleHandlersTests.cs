// <copyright file="BankReconciliationRuleHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Rules;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Banking.Rules;

public sealed class BankReconciliationRuleHandlersTests
{
    private readonly BankingHarness _harness = new();

    [Fact]
    public async Task Create_StoresTheRuleAndReturnsIt()
    {
        var handler = new CreateBankReconciliationRuleCommandHandler(_harness.Rules, _harness.UnitOfWork.Object, TestMapper.Create());

        var dto = await handler.Handle(new CreateBankReconciliationRuleCommand { Name = Opt.S("Fees"), Category = Opt.S("bank_fee") }, CancellationToken.None);

        Assert.Equal(("Fees", "bank_fee", true), (dto.Name, dto.Category, dto.IsActive));
        _ = Assert.Single(_harness.Rules.Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Update_MergesTheSentFieldsAndRefusesAnUnknownRule()
    {
        var rule = _harness.AddRule();
        var handler = new UpdateBankReconciliationRuleCommandHandler(_harness.Rules, _harness.UnitOfWork.Object, TestMapper.Create());

        var dto = await handler.Handle(new UpdateBankReconciliationRuleCommand(rule.Id) { Priority = Opt.I(3) }, CancellationToken.None);

        Assert.Equal(("Bank fees", 3), (dto.Name, dto.Priority));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new UpdateBankReconciliationRuleCommand(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesTheRuleAndRefusesAnUnknownOne()
    {
        var rule = _harness.AddRule();
        var handler = new DeleteBankReconciliationRuleCommandHandler(_harness.Rules, _harness.UnitOfWork.Object);

        _ = await handler.Handle(new DeleteBankReconciliationRuleCommand(rule.Id), CancellationToken.None);

        Assert.Empty(_harness.Rules.Items);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteBankReconciliationRuleCommand(rule.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_SortsByPriorityThenNameAndFiltersThroughTheGrid()
    {
        var late = _harness.AddRule(new FatturaFacile.Domain.Banking.BankRuleDefinition { Name = "Z", Category = "tax", Priority = 1 });
        var early = _harness.AddRule(new FatturaFacile.Domain.Banking.BankRuleDefinition { Name = "A", Category = "tax", Priority = 1 });
        var last = _harness.AddRule(new FatturaFacile.Domain.Banking.BankRuleDefinition { Name = "B", Category = "other", Priority = 9 });
        var handler = new ListBankReconciliationRulesQueryHandler(_harness.Rules, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());

        var all = await handler.Handle(new ListBankReconciliationRulesQuery(GridRequest.Default), CancellationToken.None);
        var filtered = await handler.Handle(new ListBankReconciliationRulesQuery(GridRequest.Default with { Filters = new Dictionary<string, IReadOnlyList<string>> { ["category"] = ["other"] } }), CancellationToken.None);

        Assert.Equal([early.Id, late.Id, last.Id], all.Page!.Items.Select(r => r.Id));
        Assert.Equal(last.Id, Assert.Single(filtered.Page!.Items).Id);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void Listing_ExposesTheDocumentedColumns() =>
        Assert.Equal(
            ["id", "name", "priority", "is_active", "direction", "category", "ledger_account_code", "created_at"],
            BankReconciliationRuleListing.Columns.Columns.Select(c => c.Name));
}
