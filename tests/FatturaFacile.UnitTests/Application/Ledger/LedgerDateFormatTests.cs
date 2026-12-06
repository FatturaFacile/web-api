// <copyright file="LedgerDateFormatTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerDateFormatTests
{
    [Fact]
    public void Day_FormatsTheCalendarDate() =>
        Assert.Equal("2026-03-05", LedgerDateFormat.Day(new DateOnly(2026, 3, 5)));

    [Fact]
    public void Instant_FormatsIso8601WithTheUtcOffset() =>
        Assert.Equal("2026-03-31T10:05:09+00:00", LedgerDateFormat.Instant(new DateTime(2026, 3, 31, 10, 5, 9, DateTimeKind.Utc)));

    [Fact]
    public void Instant_TreatsAnUnspecifiedKindAsUtc() =>
        Assert.Equal("2026-03-31T10:05:09+00:00", LedgerDateFormat.Instant(new DateTime(2026, 3, 31, 10, 5, 9, DateTimeKind.Unspecified)));

    [Fact]
    public void Instant_IsNullWhenEmpty() =>
        Assert.Null(LedgerDateFormat.Instant(null));
}
