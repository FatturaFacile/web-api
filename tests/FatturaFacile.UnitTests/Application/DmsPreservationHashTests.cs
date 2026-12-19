// <copyright file="DmsPreservationHashTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The hash of the preservation chain and the snippets of the search.</summary>
public sealed class DmsPreservationHashTests
{
    /// <summary>A link hash is a 64 character hexadecimal SHA-256 that depends on every input.</summary>
    [Fact]
    public void LinkHashes_DependOnEveryInput()
    {
        var package = Guid.NewGuid();
        var genesis = DmsPreservationChainLink.GenesisHash;
        var hash = DmsPreservationChain.ComputeHash(1, package, "abc", genesis);

        Assert.Equal(64, hash.Length);
        Assert.Matches("^[0-9a-f]{64}$", hash);
        Assert.Equal(new string('0', 64), genesis);
        Assert.Equal(hash, DmsPreservationChain.ComputeHash(1, package, "abc", genesis));
        Assert.NotEqual(hash, DmsPreservationChain.ComputeHash(2, package, "abc", genesis));
        Assert.NotEqual(hash, DmsPreservationChain.ComputeHash(1, Guid.NewGuid(), "abc", genesis));
        Assert.NotEqual(hash, DmsPreservationChain.ComputeHash(1, package, "abd", genesis));
        Assert.NotEqual(hash, DmsPreservationChain.ComputeHash(1, package, "abc", hash));
    }

    /// <summary>A snippet is cut around the first source that holds the term, with dots where text was cut.</summary>
    [Fact]
    public void Snippets_AreCutAroundTheTerm()
    {
        var long_ = new string('a', 100) + " Needle " + new string('b', 200);

        Assert.Null(DmsSnippets.Build(null, "text"));
        Assert.Null(DmsSnippets.Build("  ", "text"));
        Assert.Null(DmsSnippets.Build("needle", null, "other"));
        Assert.Equal("a needle here", DmsSnippets.Build("NEEDLE", null, "a   needle\n here"));
        Assert.Equal("first needle", DmsSnippets.Build("needle", "first needle", "second needle"));
        Assert.Equal("second needle", DmsSnippets.Build("needle", "nothing", "second needle"));
        var cut = DmsSnippets.Build("needle", long_)!;
        Assert.StartsWith("...", cut, StringComparison.Ordinal);
        Assert.EndsWith("...", cut, StringComparison.Ordinal);
        Assert.Contains("Needle", cut, StringComparison.Ordinal);
        Assert.Throws<ArgumentNullException>(() => DmsSnippets.Build("x", null!));
    }
}
