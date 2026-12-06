// <copyright file="CidrTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Policies;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class CidrTests
{
    [Theory]
    [InlineData("203.0.113.0/24")]
    [InlineData("203.0.113.7")]
    [InlineData("2001:db8::/32")]
    [InlineData("::1")]
    [InlineData(" 10.0.0.0/8 ")]
    public void IsValid_AcceptsRangesAndSingleAddresses(string value) => Assert.True(Cidr.IsValid(value));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("not-an-ip")]
    [InlineData("10.0.0.0/33")]
    [InlineData("10.0.0.0/-1")]
    [InlineData("10.0.0.0/x")]
    [InlineData("2001:db8::/129")]
    public void IsValid_RejectsMalformedValues(string? value) => Assert.False(Cidr.IsValid(value));

    [Theory]
    [InlineData("203.0.113.0/24", "203.0.113.200", true)]
    [InlineData("203.0.113.0/24", "203.0.114.1", false)]
    [InlineData("203.0.113.7", "203.0.113.7", true)]
    [InlineData("203.0.113.7", "203.0.113.8", false)]
    [InlineData("10.0.0.0/13", "10.7.255.255", true)]
    [InlineData("10.0.0.0/13", "10.8.0.0", false)]
    [InlineData("0.0.0.0/0", "8.8.8.8", true)]
    [InlineData("2001:db8::/32", "2001:db8:1::1", true)]
    [InlineData("2001:db8::/32", "2001:db9::1", false)]
    [InlineData("203.0.113.0/24", "2001:db8::1", false)]
    [InlineData("203.0.113.0/24", "::ffff:203.0.113.9", true)]
    [InlineData("203.0.113.0/24", "garbage", false)]
    [InlineData("garbage", "203.0.113.9", false)]
    public void Contains_MatchesThePrefix(string range, string address, bool expected) => Assert.Equal(expected, Cidr.Contains(range, address));

    [Fact]
    public void Contains_NullRangeThrows() => Assert.Throws<ArgumentNullException>(() => Cidr.Contains(null!, "1.1.1.1"));
}
