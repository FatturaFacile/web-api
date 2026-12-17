// <copyright file="HrPay.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Common;

/// <summary>The pay derivations of the personnel records.</summary>
public static class HrPay
{
    private const decimal AnnualHours = 2080m;

    private const decimal EmployerContributionFactor = 1.35m;

    /// <summary>Rounds an amount to cents, halves away from zero.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>The gross hourly rate of a full-time annual salary.</summary>
    /// <param name="annualSalary">The annual salary.</param>
    /// <returns>The hourly rate.</returns>
    public static decimal HourlyRate(decimal annualSalary) => Round(annualSalary / AnnualHours);

    /// <summary>The hourly cost including employer contributions.</summary>
    /// <param name="annualSalary">The annual salary.</param>
    /// <returns>The loaded hourly cost.</returns>
    public static decimal LoadedHourlyCost(decimal annualSalary) => Round(annualSalary / AnnualHours * EmployerContributionFactor);
}
