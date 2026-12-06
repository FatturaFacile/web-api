// <copyright file="DeclarationOfIntentReleaseTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class DeclarationOfIntentReleaseTests
{
    [Theory]
    [InlineData(2025, 12, 31, false)]
    [InlineData(2026, 1, 1, true)]
    [InlineData(2026, 6, 15, true)]
    [InlineData(2026, 12, 31, true)]
    [InlineData(2027, 1, 1, false)]
    public void Covers_IsInclusiveOfBothEndsOfTheValidity(int year, int month, int day, bool expected) =>
        Assert.Equal(expected, New().Covers(new DateOnly(year, month, day)));

    [Fact]
    public void Release_GivesBackTheConsumedAmount_NeverBelowZero()
    {
        var declaration = New();
        declaration.Consume(500m);

        declaration.Release(200m);
        Assert.Equal(300m, declaration.ConsumedAmount);

        declaration.Release(900m);
        Assert.Equal((0m, 1000m), (declaration.ConsumedAmount, declaration.ResidualAmount));
    }

    [Fact]
    public void Release_ANegativeAmount_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => New().Release(-1m));

    [Fact]
    public void IsRevoked_FollowsTheRevocation()
    {
        var declaration = New();
        Assert.False(declaration.IsRevoked);

        declaration.Revoke(new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc), "withdrawn");

        Assert.True(declaration.IsRevoked);
    }

    private static DeclarationOfIntent New() => new(new DeclarationTerms(
        Guid.NewGuid(),
        DeclarationDirections.Received,
        "12345678901234567-000001",
        new DateOnly(2026, 1, 10),
        2026,
        1000m,
        new DateOnly(2026, 1, 1),
        new DateOnly(2026, 12, 31)));
}
