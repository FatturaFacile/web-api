// <copyright file="GetLedgerSettingsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetLedgerSettingsQueryHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => new GetLedgerSettingsQueryHandler(_harness.Composer).Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ReturnsTheComposedSettings()
    {
        var dto = await new GetLedgerSettingsQueryHandler(_harness.Composer).Handle(new GetLedgerSettingsQuery(), CancellationToken.None);

        Assert.Equal(20, dto.PostingAccounts.Count);
    }
}
