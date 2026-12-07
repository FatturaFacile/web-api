// <copyright file="CreateConsolidationAccountMappingCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateConsolidationAccountMappingCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_AddsTheMappingAndReturnsIt()
    {
        var group = _harness.AddGroup();
        var account = Guid.NewGuid();

        var dto = await Handler().Handle(
            new CreateConsolidationAccountMappingCommand(group.Id) { MemberTenantId = _harness.Subsidiary.Id, AccountId = account, GroupAccountCode = "1000", GroupAccountName = "Cash" },
            CancellationToken.None);

        var stored = Assert.Single(_harness.AccountMappings.Added);
        Assert.Equal((stored.Id, group.Id, _harness.Subsidiary.Id, account, "1000", "Cash"), (dto.Id, dto.GroupId, dto.MemberTenantId, dto.AccountId, dto.GroupAccountCode, dto.GroupAccountName));
    }

    [Fact]
    public async Task Handle_TheNameIsOptional()
    {
        var group = _harness.AddGroup();

        var dto = await Handler().Handle(
            new CreateConsolidationAccountMappingCommand(group.Id) { MemberTenantId = _harness.Parent.Id, AccountId = Guid.NewGuid(), GroupAccountCode = "1000" },
            CancellationToken.None);

        Assert.Null(dto.GroupAccountName);
    }

    [Fact]
    public async Task Handle_AnUnknownGroupIsNotFound()
    {
        var command = new CreateConsolidationAccountMappingCommand(Guid.NewGuid()) { MemberTenantId = _harness.Parent.Id, AccountId = Guid.NewGuid(), GroupAccountCode = "1000" };

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(command, CancellationToken.None));

        Assert.Empty(_harness.AccountMappings.Added);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private CreateConsolidationAccountMappingCommandHandler Handler() => new(_harness.Store, _harness.AccountMappings);
}
