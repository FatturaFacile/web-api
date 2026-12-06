// <copyright file="SupplierCostRuleHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.CostRules;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

namespace FatturaFacile.UnitTests.Application.Purchases.CostRules;

public sealed class SupplierCostRuleHandlersTests
{
    private readonly PurchasesHarness _purchases = new();

    [Fact]
    public async Task Create_StoresTheRuleAndReturnsIt()
    {
        var supplier = Guid.NewGuid();
        var account = Guid.NewGuid();

        var dto = await CreateHandler().Handle(new CreateSupplierCostRuleCommand(supplier, " fuel ", account), CancellationToken.None);

        var stored = Assert.Single(_purchases.Rules.Added);
        Assert.Equal((supplier, "fuel", account), (stored.SupplierId, stored.Keyword, stored.CostAccountId));
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal("fuel", dto.Keyword);
        _purchases.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_WithoutKeywordStoresAGenericRule()
    {
        var dto = await CreateHandler().Handle(new CreateSupplierCostRuleCommand(Guid.NewGuid(), Keyword: null, Guid.NewGuid()), CancellationToken.None);

        Assert.Null(dto.Keyword);
    }

    [Fact]
    public async Task Create_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Delete_RemovesTheRule()
    {
        var rule = _purchases.AddRule(Guid.NewGuid(), "fuel");
        var handler = new DeleteSupplierCostRuleCommandHandler(_purchases.Rules, _purchases.UnitOfWork.Object);

        var result = await handler.Handle(new DeleteSupplierCostRuleCommand(rule.Id), CancellationToken.None);

        Assert.Equal(Unit.Value, result);
        Assert.Empty(_purchases.Rules.Items);
        _purchases.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_MissingOrNullRequest_Fails()
    {
        var handler = new DeleteSupplierCostRuleCommandHandler(_purchases.Rules, _purchases.UnitOfWork.Object);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteSupplierCostRuleCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_ReturnsEveryRuleBySupplier()
    {
        var low = new Guid(1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
        var high = new Guid(9, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
        _ = _purchases.AddRule(high, "b");
        _ = _purchases.AddRule(low, "a");
        var handler = new ListSupplierCostRulesQueryHandler(_purchases.Rules, TestMapper.Create());

        var rules = await handler.Handle(new ListSupplierCostRulesQuery(), CancellationToken.None);

        Assert.Equal(["a", "b"], rules.Select(r => r.Keyword));
    }

    [Fact]
    public async Task List_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListSupplierCostRulesQueryHandler(_purchases.Rules, TestMapper.Create()).Handle(null!, CancellationToken.None));

    private CreateSupplierCostRuleCommandHandler CreateHandler() =>
        new(_purchases.Rules, _purchases.UnitOfWork.Object, TestMapper.Create());
}
