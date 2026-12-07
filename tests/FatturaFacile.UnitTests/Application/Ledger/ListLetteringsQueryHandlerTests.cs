// <copyright file="ListLetteringsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Letterings;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListLetteringsQueryHandlerTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly JournalHarness _harness = new();
    private readonly InMemoryRepository<JournalLineLettering> _letterings = new();

    public ListLetteringsQueryHandlerTests()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Admin);
    }

    [Fact]
    public async Task Handle_ListsTheLetteringsOfAnAccountOrOfAll()
    {
        _ = await Service().LetterAsync(await _harness.PostCancellingLinesAsync(March), March, CancellationToken.None);

        var all = await Handler().Handle(new ListLetteringsQuery(AccountId: null), CancellationToken.None);
        var mine = await Handler().Handle(new ListLetteringsQuery(_harness.Debit.Id), CancellationToken.None);
        var other = await Handler().Handle(new ListLetteringsQuery(Guid.NewGuid()), CancellationToken.None);

        Assert.Equal("AA", Assert.Single(all).LetteringCode);
        Assert.Single(mine);
        Assert.Empty(other);
    }

    [Fact]
    public async Task Handle_RefusesACallerWithoutAnAccountingRole()
    {
        var handler = new ListLetteringsQueryHandler(new LedgerHarness().Access, Service());

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new ListLetteringsQuery(AccountId: null), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private JournalLetteringService Service() => new(_letterings, _harness.Lines, _harness.Entries);

    private ListLetteringsQueryHandler Handler() => new(_harness.Ledger.Access, Service());
}
