// <copyright file="DeleteLedgerAccountCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.Accounts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteLedgerAccountCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public Task Handle_RejectsAnUnknownAccount() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new DeleteLedgerAccountCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_RemovesTheAccount()
    {
        var account = _harness.AddAccount("1000");

        var deleted = await CreateHandler().Handle(new DeleteLedgerAccountCommand(account.Id), CancellationToken.None);

        Assert.True(deleted);
        Assert.Empty(_harness.Accounts.Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_RefusesAnAccountWithPostings()
    {
        var account = _harness.AddAccount("1000");
        _harness.Postings.Setup(p => p.HasPostingsAsync(account.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var error = await Assert.ThrowsAsync<ConflictException>(() => CreateHandler().Handle(new DeleteLedgerAccountCommand(account.Id), CancellationToken.None));

        Assert.Equal(LedgerErrors.AccountHasPostings, error.Code);
        Assert.Single(_harness.Accounts.Items);
    }

    [Fact]
    public async Task Handle_RefusesAnAccountWithSubAccounts()
    {
        var parent = _harness.AddAccount("1");
        _ = _harness.AddAccount("10", parent);

        var error = await Assert.ThrowsAsync<ConflictException>(() => CreateHandler().Handle(new DeleteLedgerAccountCommand(parent.Id), CancellationToken.None));

        Assert.Equal(LedgerErrors.AccountHasSubAccounts, error.Code);
    }

    [Fact]
    public async Task Handle_RefusesADefaultPostingAccount()
    {
        var account = _harness.AddAccount("1000");
        _harness.Postings.Setup(p => p.IsDefaultPostingAccountAsync(account.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var error = await Assert.ThrowsAsync<ConflictException>(() => CreateHandler().Handle(new DeleteLedgerAccountCommand(account.Id), CancellationToken.None));

        Assert.Equal(LedgerErrors.AccountIsDefaultPosting, error.Code);
    }

    private DeleteLedgerAccountCommandHandler CreateHandler() => new(_harness.Accounts, _harness.Postings.Object, _harness.UnitOfWork.Object);
}
