// <copyright file="Pbkdf2PasswordHasherTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Infrastructure.Hashing;

namespace FatturaFacile.IntegrationTests.Quoting;

/// <summary>
/// The hasher of the short codes of the customer portal.
/// </summary>
public sealed class Pbkdf2PasswordHasherTests
{
    private readonly Pbkdf2PasswordHasher _hasher = new();

    [Fact]
    public void Hash_IsSalted_AndVerifiesOnlyTheSamePassword()
    {
        var first = _hasher.Hash("123456");
        var second = _hasher.Hash("123456");

        Assert.NotEqual(first, second);
        Assert.StartsWith("PBKDF2-SHA256$600000$", first, StringComparison.Ordinal);
        Assert.True(_hasher.Verify("123456", first));
        Assert.True(_hasher.Verify("123456", second));
        Assert.False(_hasher.Verify("654321", first));
    }

    [Theory]
    [InlineData("")]
    [InlineData("plain text")]
    [InlineData("PBKDF2-SHA256$600000$salt")]
    [InlineData("OTHER$600000$AAAA$AAAA")]
    [InlineData("PBKDF2-SHA256$many$AAAA$AAAA")]
    [InlineData("PBKDF2-SHA256$0$AAAA$AAAA")]
    [InlineData("PBKDF2-SHA256$1000$not base64!$AAAA")]
    public void Verify_AMalformedHash_IsRefused(string encoded) => Assert.False(_hasher.Verify("123456", encoded));

    [Fact]
    public void Verify_ALowerIterationCount_StillWorks()
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var key = Rfc2898DeriveBytes.Pbkdf2("123456", salt, 1000, HashAlgorithmName.SHA256, 32);
        var encoded = string.Join('$', "PBKDF2-SHA256", "1000", Convert.ToBase64String(salt), Convert.ToBase64String(key));

        Assert.True(_hasher.Verify("123456", encoded));
    }

    [Fact]
    public void Arguments_AreChecked()
    {
        _ = Assert.Throws<ArgumentNullException>(() => _hasher.Hash(null!));
        _ = Assert.Throws<ArgumentNullException>(() => _hasher.Verify(null!, "x"));
        _ = Assert.Throws<ArgumentNullException>(() => _hasher.Verify("x", null!));
    }
}
