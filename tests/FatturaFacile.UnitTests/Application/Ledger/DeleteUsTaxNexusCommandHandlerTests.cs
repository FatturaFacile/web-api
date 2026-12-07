// <copyright file="DeleteUsTaxNexusCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteUsTaxNexusCommandHandlerTests
{
    private readonly UsTaxHarness _harness = new();

    [Fact]
    public async Task Handle_RemovesTheNexus()
    {
        _harness.GrantAccounting();
        var target = _harness.AddNexus("CA");
        var kept = _harness.AddNexus("TX");

        var result = await Handler().Handle(new DeleteUsTaxNexusCommand(target.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal(kept.Id, Assert.Single(_harness.Nexuses.Items).Id);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AMissingNexusIsNotFound()
    {
        _harness.GrantAccounting();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new DeleteUsTaxNexusCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new DeleteUsTaxNexusCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private DeleteUsTaxNexusCommandHandler Handler() => new(_harness.Access, _harness.Nexuses, _harness.Ledger.UnitOfWork.Object);
}
