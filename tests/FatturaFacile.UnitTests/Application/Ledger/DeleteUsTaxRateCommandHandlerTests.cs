// <copyright file="DeleteUsTaxRateCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteUsTaxRateCommandHandlerTests
{
    private readonly UsTaxHarness _harness = new();

    [Fact]
    public async Task Handle_RemovesTheRate()
    {
        _harness.GrantAccounting();
        var jurisdiction = _harness.AddJurisdiction();
        var target = _harness.AddRate(jurisdiction);
        var kept = _harness.AddRate(jurisdiction, 8m, "2026-01-01");

        var result = await Handler().Handle(new DeleteUsTaxRateCommand(target.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal(kept.Id, Assert.Single(_harness.Rates.Items).Id);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AMissingRateIsNotFound()
    {
        _harness.GrantAccounting();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new DeleteUsTaxRateCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new DeleteUsTaxRateCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private DeleteUsTaxRateCommandHandler Handler() => new(_harness.Access, _harness.Rates, _harness.Ledger.UnitOfWork.Object);
}
