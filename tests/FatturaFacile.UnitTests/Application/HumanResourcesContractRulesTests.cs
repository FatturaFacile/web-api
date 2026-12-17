// <copyright file="HumanResourcesContractRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.Lifecycle;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The pure rules of notice periods and pay derivations.</summary>
public sealed class HumanResourcesContractRulesTests
{
    /// <summary>The notice ends according to the unit and the legal basis.</summary>
    /// <param name="value">The length.</param>
    /// <param name="unit">The unit.</param>
    /// <param name="basis">The basis.</param>
    /// <param name="expected">The last day.</param>
    [Theory]
    [InlineData(10, "days", null, "2026-01-25")]
    [InlineData(2, "weeks", null, "2026-01-29")]
    [InlineData(1, "months", null, "2026-02-15")]
    [InlineData(1, "months", "co_335c", "2026-02-28")]
    public void Notice_EndsByUnitAndBasis(int value, string unit, string? basis, string expected)
    {
        var contract = new EmploymentContract { NoticePeriodValue = value, NoticePeriodUnit = unit, NoticePeriodBasis = basis };

        var end = NoticePeriod.EndOf(contract, byEmployee: false, new DateOnly(2026, 1, 15));

        Assert.Equal(DateOnly.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), end);
    }

    /// <summary>The period of the terminating party wins; without any period there is no end.</summary>
    [Fact]
    public void Notice_PrefersThePartySpecificPeriod()
    {
        var contract = new EmploymentContract { NoticePeriodEmployeeValue = 3, NoticePeriodEmployeeUnit = "days", NoticePeriodEmployerValue = 5, NoticePeriodEmployerUnit = "days" };
        var day = new DateOnly(2026, 1, 1);

        Assert.Equal(day.AddDays(3), NoticePeriod.EndOf(contract, byEmployee: true, day));
        Assert.Equal(day.AddDays(5), NoticePeriod.EndOf(contract, byEmployee: false, day));
        Assert.Null(NoticePeriod.EndOf(new EmploymentContract(), byEmployee: true, day));
    }

    /// <summary>Hourly rate and loaded cost derive from 2080 hours.</summary>
    [Fact]
    public void Pay_DerivesFromAnnualHours()
    {
        Assert.Equal(30m, HrPay.HourlyRate(62400m));
        Assert.Equal(40.5m, HrPay.LoadedHourlyCost(62400m));
    }
}
