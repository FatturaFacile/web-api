// <copyright file="DeleteUsTaxJurisdictionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteUsTaxJurisdictionCommandHandlerTests
{
    private readonly UsTaxHarness _harness = new();

    [Fact]
    public async Task Handle_RemovesTheJurisdictionAndItsRatesOnly()
    {
        _harness.GrantAccounting();
        var target = _harness.AddJurisdiction("US-CA", "CA");
        var other = _harness.AddJurisdiction("US-TX", "TX");
        _ = _harness.AddRate(target);
        _ = _harness.AddRate(target, 8m, "2026-01-01");
        var kept = _harness.AddRate(other);

        var result = await Handler().Handle(new DeleteUsTaxJurisdictionCommand(target.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal(other.Id, Assert.Single(_harness.Jurisdictions.Items).Id);
        Assert.Equal(kept.Id, Assert.Single(_harness.Rates.Items).Id);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AMissingJurisdictionIsNotFound()
    {
        _harness.GrantAccounting();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new DeleteUsTaxJurisdictionCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new DeleteUsTaxJurisdictionCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private DeleteUsTaxJurisdictionCommandHandler Handler() => new(_harness.Access, _harness.Jurisdictions, _harness.Rates, _harness.Ledger.UnitOfWork.Object);
}
