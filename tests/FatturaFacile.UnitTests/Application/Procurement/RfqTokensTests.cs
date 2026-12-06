// <copyright file="RfqTokensTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqTokensTests
{
    [Fact]
    public void NewToken_IsSixtyFourLowercaseHexCharactersAndNeverRepeats()
    {
        var first = RfqTokens.NewToken();
        var second = RfqTokens.NewToken();

        Assert.Equal(64, first.Length);
        Assert.Matches("^[0-9a-f]{64}$", first);
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Hash_IsTheSha256OfTheTrimmedToken()
    {
        var hash = RfqTokens.Hash("abc");

        Assert.Equal("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", hash);
        Assert.Equal(hash, RfqTokens.Hash("  abc \n"));
    }

    [Fact]
    public void Hash_RejectsAMissingToken() =>
        Assert.Throws<ArgumentNullException>(() => RfqTokens.Hash(null!));
}
