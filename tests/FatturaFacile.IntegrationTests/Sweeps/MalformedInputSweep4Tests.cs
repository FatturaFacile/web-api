// <copyright file="MalformedInputSweep4Tests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Sweeps;

/// <summary>Partition 4 of the malformed input sweep.</summary>
/// <param name="factory">The API host.</param>
public sealed class MalformedInputSweep4Tests(ApiFactory factory) : MalformedInputSweep(factory), IClassFixture<ApiFactory>
{
    [Fact]
    public Task EveryRoute_RejectsMalformedInputWithoutServerErrors() => SweepAsync(3);
}
