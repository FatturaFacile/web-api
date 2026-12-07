// <copyright file="CreateIntercompanyRelationCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateIntercompanyRelationCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_AddsARelationWithTheDefaultTolerance()
    {
        var group = _harness.AddGroup();

        var dto = await Handler().Handle(
            new CreateIntercompanyRelationCommand(group.Id) { EntityATenantId = _harness.Parent.Id, EntityBTenantId = _harness.Subsidiary.Id },
            CancellationToken.None);

        var stored = Assert.Single(_harness.Relations.Added);
        Assert.Equal((stored.Id, group.Id, "0.0100", null, null), (dto.Id, dto.GroupId, dto.ToleranceAmount, dto.Currency, dto.Description));
        Assert.Empty(dto.Mappings!);
    }

    [Fact]
    public async Task Handle_AddsARelationWithItsTerms()
    {
        var group = _harness.AddGroup();

        var dto = await Handler().Handle(
            new CreateIntercompanyRelationCommand(group.Id)
            {
                EntityATenantId = _harness.Parent.Id,
                EntityBTenantId = _harness.Subsidiary.Id,
                ToleranceAmount = 2.5m,
                Currency = "CHF",
                Description = "Loans",
            },
            CancellationToken.None);

        Assert.Equal(("2.5000", "CHF", "Loans", _harness.Subsidiary.Id), (dto.ToleranceAmount, dto.Currency, dto.Description, dto.EntityBTenantId));
    }

    [Fact]
    public async Task Handle_FailsWhenTheGroupDoesNotExist()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(
            new CreateIntercompanyRelationCommand(Guid.NewGuid()) { EntityATenantId = _harness.Parent.Id, EntityBTenantId = _harness.Subsidiary.Id },
            CancellationToken.None));

        Assert.Equal(ConsolidationErrors.GroupNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private CreateIntercompanyRelationCommandHandler Handler() => new(_harness.Store, _harness.Relations);
}
