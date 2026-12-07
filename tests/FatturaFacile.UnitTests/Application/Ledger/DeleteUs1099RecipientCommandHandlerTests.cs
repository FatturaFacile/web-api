// <copyright file="DeleteUs1099RecipientCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteUs1099RecipientCommandHandlerTests
{
    private readonly Us1099Harness _harness = new();

    [Fact]
    public async Task Handle_RemovesTheRecipientAndItsPaymentsOnly()
    {
        _harness.GrantAccounting();
        var target = _harness.AddRecipient("Target");
        var other = _harness.AddRecipient("Other");
        _ = _harness.AddPayment(target);
        _ = _harness.AddPayment(target, "2026-04-01");
        var kept = _harness.AddPayment(other);

        var result = await Handler().Handle(new DeleteUs1099RecipientCommand(target.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal(other.Id, Assert.Single(_harness.Recipients.Items).Id);
        Assert.Equal(kept.Id, Assert.Single(_harness.Payments.Items).Id);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AMissingRecipientIsNotFound()
    {
        _harness.GrantAccounting();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new DeleteUs1099RecipientCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new DeleteUs1099RecipientCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private DeleteUs1099RecipientCommandHandler Handler() => new(_harness.Access, _harness.Recipients, _harness.Payments, _harness.Ledger.UnitOfWork.Object);
}
