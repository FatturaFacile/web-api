// <copyright file="SwissVatConfigProviderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Setup;

public sealed class SwissVatConfigProviderTests
{
    [Fact]
    public async Task Find_IsNullWhenTheTenantNeverSavedAConfiguration()
    {
        var provider = new SwissVatConfigProvider(new InMemoryRepository<SwissVatConfig>());

        Assert.Null(await provider.FindAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Find_ReturnsTheStoredRow()
    {
        var config = new SwissVatConfig(SwissVatConfigValues.Defaults);
        var provider = new SwissVatConfigProvider(new InMemoryRepository<SwissVatConfig>(config));

        Assert.Same(config, await provider.FindAsync(CancellationToken.None));
    }
}
