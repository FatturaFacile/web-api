// <copyright file="MalformedInputSweep1Tests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Sweeps;

/// <summary>Partition 1 of the malformed input sweep.</summary>
/// <param name="factory">The API host.</param>
public sealed class MalformedInputSweep1Tests(ApiFactory factory) : MalformedInputSweep(factory), IClassFixture<ApiFactory>
{
    [Fact]
    public Task EveryRoute_RejectsMalformedInputWithoutServerErrors() => SweepAsync(0);
}
