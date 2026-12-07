// <copyright file="ListSssSectorsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Setup;

namespace FatturaFacile.UnitTests.Application.SwissVat.Setup;

public sealed class ListSssSectorsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsTheCatalog()
    {
        var sectors = await new ListSssSectorsQueryHandler().Handle(new ListSssSectorsQuery(), CancellationToken.None);

        Assert.Same(SaldosteuersatzSectors.All, sectors);
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => new ListSssSectorsQueryHandler().Handle(null!, CancellationToken.None));
}
