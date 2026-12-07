// <copyright file="UnletterCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Letterings;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UnletterCommandHandlerTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly JournalHarness _harness = new();
    private readonly InMemoryRepository<JournalLineLettering> _letterings = new();

    public UnletterCommandHandlerTests()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Owner);
    }

    [Fact]
    public async Task Handle_ReleasesTheLinesOfAnExistingCode()
    {
        _ = await Service().LetterAsync(await _harness.PostCancellingLinesAsync(March), March, CancellationToken.None);

        var released = await Handler().Handle(new UnletterCommand("AA"), CancellationToken.None);

        Assert.True(released);
        Assert.Empty(_letterings.Items);
    }

    [Fact]
    public async Task Handle_AnUnknownCodeIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new UnletterCommand("ZZ"), CancellationToken.None));

        Assert.Equal(LetteringErrors.LetteringNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RefusesACallerWithoutAnAccountingRole()
    {
        var handler = new UnletterCommandHandler(new LedgerHarness().Access, Service());

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new UnletterCommand("AA"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private JournalLetteringService Service() => new(_letterings, _harness.Lines, _harness.Entries);

    private UnletterCommandHandler Handler() => new(_harness.Ledger.Access, Service());
}
