// <copyright file="SupplierTotpTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;

namespace FatturaFacile.UnitTests.SupplierPortals;

/// <summary>Tests of the time-based one-time passwords of suppliers.</summary>
public sealed class SupplierTotpTests
{
    /// <summary>"12345678901234567890", the seed of the RFC 6238 test vectors.</summary>
    private const string Secret = "GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ";

    /// <summary>The codes match the vectors of the standard.</summary>
    /// <param name="seconds">The Unix time.</param>
    /// <param name="code">The expected code.</param>
    [Theory]
    [InlineData(59L, "287082")]
    [InlineData(1_111_111_109L, "081804")]
    [InlineData(1_234_567_890L, "005924")]
    public void Code_MatchesTheStandard(long seconds, string code)
    {
        var moment = DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime;

        Assert.Equal(code, SupplierTotp.Code(Secret, SupplierTotp.Step(moment)));
    }

    /// <summary>A code of a neighbouring step is accepted once, never again.</summary>
    [Fact]
    public void Verify_AcceptsTheWindowOnce()
    {
        var now = DateTimeOffset.FromUnixTimeSeconds(1_234_567_890L).UtcDateTime;
        var step = SupplierTotp.Step(now);
        var previous = SupplierTotp.Code(Secret, step - 1);

        Assert.Equal(step - 1, SupplierTotp.Verify(Secret, previous, now));
        Assert.Null(SupplierTotp.Verify(Secret, previous, now, step - 1));
        Assert.Null(SupplierTotp.Verify(Secret, SupplierTotp.Code(Secret, step - 3), now));
        Assert.Null(SupplierTotp.Verify(Secret, "abc", now));
    }

    /// <summary>A new secret is usable and named in the provisioning address.</summary>
    [Fact]
    public void NewSecret_IsProvisioned()
    {
        var secret = SupplierTotp.NewSecret();

        Assert.Equal(32, secret.Length);
        Assert.Equal(6, SupplierTotp.Code(secret, 1).Length);
        Assert.Contains("secret=" + secret, SupplierTotp.Provisioning(secret, "pia@supplier.test"), StringComparison.Ordinal);
    }
}
