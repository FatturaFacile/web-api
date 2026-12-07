// <copyright file="VatPeriodRangeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatPeriodRangeTests
{
    [Theory]
    [InlineData("monthly", 3, "2026-03-01", "2026-03-31")]
    [InlineData("monthly", 2, "2026-02-01", "2026-02-28")]
    [InlineData("quarterly", 2, "2026-04-01", "2026-06-30")]
    [InlineData("quarterly", 4, "2026-10-01", "2026-12-31")]
    [InlineData("semiannual", 1, "2026-01-01", "2026-06-30")]
    [InlineData("semiannual", 2, "2026-07-01", "2026-12-31")]
    public void Calendar_CoversTheMonthQuarterOrHalf(string type, int period, string first, string last)
    {
        var range = VatPeriodRange.Calendar(type, 2026, period);

        Assert.NotNull(range);
        Assert.Equal((first, last, type, 2026, period), (range.From.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), range.To.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), range.PeriodType, range.Year, range.Period));
    }

    [Theory]
    [InlineData("monthly", 0)]
    [InlineData("monthly", 13)]
    [InlineData("quarterly", 5)]
    [InlineData("semiannual", 3)]
    public void Calendar_RefusesANumberTheTypeDoesNotHave(string type, int period) =>
        Assert.Null(VatPeriodRange.Calendar(type, 2026, period));

    [Theory]
    [InlineData("monthly", 12)]
    [InlineData("quarterly", 4)]
    [InlineData("semiannual", 2)]
    public void MaxPeriod_FollowsThePeriodType(string type, int expected) =>
        Assert.Equal(expected, VatPeriodRange.MaxPeriod(type));

    [Theory]
    [InlineData("monthly", 5, 5)]
    [InlineData("quarterly", 5, 2)]
    [InlineData("semiannual", 8, 2)]
    public void FromFiscalPeriod_KeepsTheDatesAndNumbersFromTheFirstDay(string type, int startMonth, int expected)
    {
        var start = new DateOnly(2026, startMonth, 1);
        var end = start.AddMonths(1).AddDays(-1);
        var period = new FiscalPeriod(Guid.NewGuid(), startMonth, "P", start, end);

        var range = VatPeriodRange.FromFiscalPeriod(type, period);

        Assert.Equal((start, end, 2026, expected), (range.From, range.To, range.Year, range.Period));
    }

    [Fact]
    public void FromFiscalPeriod_RefusesAMissingPeriod() =>
        Assert.Throws<ArgumentNullException>(() => VatPeriodRange.FromFiscalPeriod(VatPeriodicities.Monthly, null!));
}
