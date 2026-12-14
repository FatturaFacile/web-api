// <copyright file="PayablesAgingBucketTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Payables;

namespace FatturaFacile.UnitTests.Domain.Payables;

public sealed class PayablesAgingBucketTests
{
    [Theory]
    [InlineData(-10, "current")]
    [InlineData(0, "current")]
    [InlineData(1, "1_30")]
    [InlineData(30, "1_30")]
    [InlineData(31, "31_60")]
    [InlineData(60, "31_60")]
    [InlineData(61, "61_90")]
    [InlineData(90, "61_90")]
    [InlineData(91, "over_90")]
    [InlineData(400, "over_90")]
    public void ForDaysPastDue_PicksTheBucket(int days, string expected) =>
        Assert.Equal(expected, PayablesAgingBucket.ForDaysPastDue(days));

    [Fact]
    public void KeysAndRanges_DescribeTheSameBuckets()
    {
        Assert.Equal(PayablesAgingBucket.Keys, PayablesAgingBucket.Ranges.Select(r => r.Key));
        Assert.Null(PayablesAgingBucket.Ranges[^1].To);
    }

    [Theory]
    [InlineData("2.005", "2.01")]
    [InlineData("-2.005", "-2.01")]
    [InlineData("2.004", "2.00")]
    public void PayableMoney_RoundsHalfAwayFromZero(string input, string expected) =>
        Assert.Equal(
            decimal.Parse(expected, CultureInfo.InvariantCulture),
            PayableMoney.Round(decimal.Parse(input, CultureInfo.InvariantCulture)));
}
