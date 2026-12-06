// <copyright file="RfqDeadlineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqDeadlineTests
{
    [Fact]
    public void Normalize_MovesAMidnightDeadlineToTheEndOfThatDay()
    {
        var result = RfqDeadline.Normalize(new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Unspecified));

        Assert.Equal(new DateTime(2026, 12, 20, 23, 59, 59, DateTimeKind.Utc), result);
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    [Fact]
    public void Normalize_KeepsAnExplicitTimeOfDay()
    {
        var result = RfqDeadline.Normalize(new DateTime(2026, 12, 20, 15, 30, 0, DateTimeKind.Local));

        Assert.Equal(new DateTime(2026, 12, 20, 15, 30, 0, DateTimeKind.Utc), result);
    }

    [Fact]
    public void Resolve_PrefersTheSubmissionInstant()
    {
        var result = RfqDeadline.Resolve(new DateTime(2026, 12, 20, 9, 0, 0, DateTimeKind.Utc), new DateOnly(2026, 12, 25));

        Assert.Equal(new DateTime(2026, 12, 20, 9, 0, 0, DateTimeKind.Utc), result);
    }

    [Fact]
    public void Resolve_FallsBackToTheEndOfTheResponseDay()
    {
        var result = RfqDeadline.Resolve(null, new DateOnly(2026, 12, 25));

        Assert.Equal(new DateTime(2026, 12, 25, 23, 59, 59, DateTimeKind.Utc), result);
    }

    [Fact]
    public void Resolve_ReturnsNothingWithoutAnyDeadline() =>
        Assert.Null(RfqDeadline.Resolve(null, null));
}
