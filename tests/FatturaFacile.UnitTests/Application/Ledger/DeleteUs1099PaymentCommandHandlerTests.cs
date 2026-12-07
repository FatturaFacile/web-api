// <copyright file="DeleteUs1099PaymentCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteUs1099PaymentCommandHandlerTests
{
    private readonly Us1099Harness _harness = new();

    [Fact]
    public async Task Handle_RemovesThePaymentOnly()
    {
        _harness.GrantAccounting();
        var recipient = _harness.AddRecipient();
        var target = _harness.AddPayment(recipient);
        var kept = _harness.AddPayment(recipient, "2026-04-01");

        var result = await Handler().Handle(new DeleteUs1099PaymentCommand(target.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal(kept.Id, Assert.Single(_harness.Payments.Items).Id);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AMissingPaymentIsNotFound()
    {
        _harness.GrantAccounting();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new DeleteUs1099PaymentCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new DeleteUs1099PaymentCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private DeleteUs1099PaymentCommandHandler Handler() => new(_harness.Access, _harness.Payments, _harness.Ledger.UnitOfWork.Object);
}
