// <copyright file="ShortTimeCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PayrollManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The compensation of a month of short-time work.</summary>
public sealed class ShortTimeCalculatorTests
{
    /// <summary>The compensation is 80 percent of the wage of the hours lost.</summary>
    [Fact]
    public void Compensation_IsEightyPercent_OfTheLostHours()
    {
        var result = ShortTimeCalculator.Calculate(10_000m, new ShortTimeEmployeeInput(Guid.NewGuid(), 160m, 100m, 0m, 0m, 0m, true));

        Assert.Equal(10_000m, result.InsuredSalary);
        Assert.Equal(60m, result.LostHours);
        Assert.Equal(62.5m, result.HourlyWage);
        Assert.Equal(3_000m, result.Compensation);
    }

    /// <summary>Absences and overtime are not a loss of work, and the loss never exceeds the target.</summary>
    [Fact]
    public void LostHours_AreReduced_ByAbsencesAndOvertime()
    {
        var offset = ShortTimeCalculator.Calculate(5_000m, new ShortTimeEmployeeInput(Guid.NewGuid(), 160m, 120m, 10m, 10m, null, true));
        var worked = ShortTimeCalculator.Calculate(5_000m, new ShortTimeEmployeeInput(Guid.NewGuid(), 160m, 200m, 0m, 0m, 0m, true));
        var nothing = ShortTimeCalculator.Calculate(5_000m, new ShortTimeEmployeeInput(Guid.NewGuid(), 160m, -50m, 0m, 0m, 0m, true));

        Assert.Equal(20m, offset.LostHours);
        Assert.Equal(500m, offset.Compensation);
        Assert.Equal(0m, worked.LostHours);
        Assert.Equal(0m, worked.Compensation);
        Assert.Equal(160m, nothing.LostHours);
    }

    /// <summary>The salary is capped to the insured maximum after the regular allowances are added.</summary>
    [Fact]
    public void Salary_IsCapped_ToTheInsuredMaximum()
    {
        var capped = ShortTimeCalculator.Calculate(16_666.67m, new ShortTimeEmployeeInput(Guid.NewGuid(), 160m, 0m, 0m, 0m, 0m, true));
        var allowances = ShortTimeCalculator.Calculate(10_000m, new ShortTimeEmployeeInput(Guid.NewGuid(), 160m, 80m, 0m, 0m, 500m, true));

        Assert.Equal(ShortTimeCalculator.MaximumMonthlySalary, capped.InsuredSalary);
        Assert.Equal(9_880m, capped.Compensation);
        Assert.Equal(10_500m, allowances.InsuredSalary);
        Assert.Equal(4_200m, allowances.Compensation);
    }

    /// <summary>An employee who did not consent, or has no target, gets nothing.</summary>
    [Fact]
    public void Compensation_IsZero_WithoutConsentOrTarget()
    {
        var notConsented = ShortTimeCalculator.Calculate(5_000m, new ShortTimeEmployeeInput(Guid.NewGuid(), 160m, 0m, 0m, 0m, 0m, false));
        var unknownConsent = ShortTimeCalculator.Calculate(5_000m, new ShortTimeEmployeeInput(Guid.NewGuid(), 160m, 0m, 0m, 0m, 0m, null));
        var noTarget = ShortTimeCalculator.Calculate(5_000m, new ShortTimeEmployeeInput(Guid.NewGuid(), null, null, null, null, null, true));
        var negativeSalary = ShortTimeCalculator.Calculate(-10m, new ShortTimeEmployeeInput(Guid.NewGuid(), 160m, 0m, 0m, 0m, 0m, true));

        Assert.Equal(0m, notConsented.Compensation);
        Assert.Equal(31.25m, notConsented.HourlyWage);
        Assert.Equal(0m, unknownConsent.LostHours);
        Assert.Equal(0m, noTarget.HourlyWage);
        Assert.Equal(0m, noTarget.Compensation);
        Assert.Equal(0m, negativeSalary.Compensation);
        Assert.Throws<ArgumentNullException>(() => ShortTimeCalculator.Calculate(1m, null!));
    }
}
