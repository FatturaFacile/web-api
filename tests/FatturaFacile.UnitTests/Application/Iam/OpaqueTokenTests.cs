// <copyright file="OpaqueTokenTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class OpaqueTokenTests
{
    [Fact]
    public void Generate_ReturnsDistinctLowercaseHexTokens()
    {
        var first = OpaqueToken.Generate();
        var second = OpaqueToken.Generate();

        Assert.Equal(OpaqueToken.Length, first.Length);
        Assert.Matches("^[0-9a-f]+$", first);
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Hash_IsDeterministicAndDiffersFromTheToken()
    {
        var token = OpaqueToken.Generate();

        Assert.Equal(OpaqueToken.Hash(token), OpaqueToken.Hash(token));
        Assert.NotEqual(token, OpaqueToken.Hash(token));
        Assert.Equal(64, OpaqueToken.Hash(token).Length);
    }

    [Fact]
    public void Hash_NullThrows() => Assert.Throws<ArgumentNullException>(() => OpaqueToken.Hash(null!));
}
