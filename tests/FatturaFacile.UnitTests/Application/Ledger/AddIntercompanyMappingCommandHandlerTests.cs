// <copyright file="AddIntercompanyMappingCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AddIntercompanyMappingCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsTheRelationWithAllItsMappings()
    {
        var relation = _harness.AddRelation(_harness.AddGroup(), _harness.Parent, _harness.Subsidiary);
        _ = _harness.AddRelationMapping(relation, "revenue_cost");
        var a = Guid.NewGuid();

        var dto = await Handler().Handle(new AddIntercompanyMappingCommand(relation.Id) { MappingType = "investment_equity", AccountAId = a }, CancellationToken.None);

        Assert.Equal(relation.Id, dto.Id);
        Assert.Equal(2, dto.Mappings!.Count);
        var added = Assert.Single(dto.Mappings, m => string.Equals(m.MappingType, "investment_equity", StringComparison.Ordinal));
        Assert.Equal((a, null), (added.AccountAId, added.AccountBId));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_KeepsTheSecondAccountWhenSent()
    {
        var relation = _harness.AddRelation(_harness.AddGroup(), _harness.Parent, _harness.Subsidiary);
        var b = Guid.NewGuid();

        var dto = await Handler().Handle(new AddIntercompanyMappingCommand(relation.Id) { MappingType = "receivable_payable", AccountAId = Guid.NewGuid(), AccountBId = b }, CancellationToken.None);

        Assert.Equal(b, Assert.Single(dto.Mappings!).AccountBId);
    }

    [Fact]
    public async Task Handle_FailsWhenTheRelationDoesNotExist()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(
            new AddIntercompanyMappingCommand(Guid.NewGuid()) { MappingType = "revenue_cost", AccountAId = Guid.NewGuid() },
            CancellationToken.None));

        Assert.Equal(ConsolidationErrors.RelationNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private AddIntercompanyMappingCommandHandler Handler() => new(_harness.Store, _harness.RelationMappings, _harness.UnitOfWork.Object);
}
