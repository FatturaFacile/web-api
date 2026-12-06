// <copyright file="GetLedgerAccountQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accounts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetLedgerAccountQueryHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public Task Handle_RejectsAnUnknownAccount() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new GetLedgerAccountQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_ReturnsTheBreadcrumbsFromTheRoot()
    {
        var root = _harness.AddAccount("1");
        var child = _harness.AddAccount("10", root);
        var leaf = _harness.AddAccount("100", child);

        var detail = await CreateHandler().Handle(new GetLedgerAccountQuery(leaf.Id), CancellationToken.None);

        Assert.Equal(["1", "10", "100"], detail.Breadcrumbs.Select(b => b.AccountCode));
        Assert.False(detail.HasPostings);
    }

    [Fact]
    public async Task Handle_ReturnsTheOutgoingAndIncomingMappings()
    {
        var source = _harness.AddAccount("1000");
        var target = _harness.AddAccount("2000");
        _ = _harness.AddMapping(source);
        var incoming = _harness.AddMapping(source, "x");
        typeof(FatturaFacile.Domain.Ledger.LedgerAccountMapping).GetProperty(nameof(FatturaFacile.Domain.Ledger.LedgerAccountMapping.TargetAccountId))!.SetValue(incoming, target.Id);

        var outgoing = await CreateHandler().Handle(new GetLedgerAccountQuery(source.Id), CancellationToken.None);
        var viaTarget = await CreateHandler().Handle(new GetLedgerAccountQuery(target.Id), CancellationToken.None);

        Assert.Equal(2, outgoing.Account.OutgoingMappings!.Count);
        Assert.Empty(outgoing.Account.IncomingMappings!);
        var inbound = Assert.Single(viaTarget.Account.IncomingMappings!);
        Assert.Equal("1000", inbound.SourceAccountCode);
    }

    [Fact]
    public async Task Handle_ReportsThePostings()
    {
        var account = _harness.AddAccount("1000");
        _harness.Postings.Setup(p => p.HasPostingsAsync(account.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var detail = await CreateHandler().Handle(new GetLedgerAccountQuery(account.Id), CancellationToken.None);

        Assert.True(detail.HasPostings);
    }

    private GetLedgerAccountQueryHandler CreateHandler() => new(_harness.Accounts, _harness.Mappings, _harness.Postings.Object, _harness.Presenter);
}
