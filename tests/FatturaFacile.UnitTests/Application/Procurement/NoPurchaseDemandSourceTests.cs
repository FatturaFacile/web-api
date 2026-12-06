// <copyright file="NoPurchaseDemandSourceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suggestions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class NoPurchaseDemandSourceTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task List_ReportsNoDemand() =>
        Assert.Empty(await new NoPurchaseDemandSource().ListAsync(ProcurementHarness.DefaultToday, CancellationToken.None));

    [Fact]
    public void TheDefaultRegistrationUsesTheEmptySource() =>
        Assert.IsType<NoPurchaseDemandSource>(_harness.Service<IPurchaseDemandSource>());
}
