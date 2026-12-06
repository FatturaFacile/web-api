// <copyright file="MoveLedgerAccountCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.Accounts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class MoveLedgerAccountCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public Task Handle_RejectsAnUnknownAccount() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new MoveLedgerAccountCommand(Guid.NewGuid(), null), CancellationToken.None));

    [Fact]
    public async Task Handle_MovesTheAccountAndRefreshesItsSubtree()
    {
        var source = _harness.AddAccount("1");
        var target = _harness.AddAccount("2");
        var child = _harness.AddAccount("10", source);
        var grandChild = _harness.AddAccount("100", child);

        var dto = await CreateHandler().Handle(new MoveLedgerAccountCommand(child.Id, target.Id), CancellationToken.None);

        Assert.Equal(target.Id, dto.ParentAccountId);
        Assert.Equal("2/10", dto.HierarchyPath);
        Assert.Equal("2/10/100", grandChild.HierarchyPath);
        Assert.Equal(3, grandChild.Level);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_PromotesTheAccountToARoot()
    {
        var parent = _harness.AddAccount("1");
        var child = _harness.AddAccount("10", parent);

        var dto = await CreateHandler().Handle(new MoveLedgerAccountCommand(child.Id, null), CancellationToken.None);

        Assert.Null(dto.ParentAccountId);
        Assert.Equal(1, dto.Level);
        Assert.Equal("10", dto.HierarchyPath);
    }

    [Fact]
    public async Task Handle_RejectsAMoveUnderItself()
    {
        var account = _harness.AddAccount("1");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            CreateHandler().Handle(new MoveLedgerAccountCommand(account.Id, account.Id), CancellationToken.None));

        Assert.Contains(LedgerErrors.ParentField, error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RejectsAMoveUnderADescendant()
    {
        var root = _harness.AddAccount("1");
        var child = _harness.AddAccount("10", root);

        _ = await Assert.ThrowsAsync<RequestValidationException>(() =>
            CreateHandler().Handle(new MoveLedgerAccountCommand(root.Id, child.Id), CancellationToken.None));
    }

    private MoveLedgerAccountCommandHandler CreateHandler() => new(_harness.Accounts, _harness.UnitOfWork.Object, _harness.Presenter);
}
