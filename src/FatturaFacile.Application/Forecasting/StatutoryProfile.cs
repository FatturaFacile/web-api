// <copyright file="StatutoryProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>The recurring statutory amounts of a tenant, used to size the events of the calendar.</summary>
public sealed record StatutoryProfile
{
    /// <summary>Gets one month of salaries, the amount of a 13th or 14th month payment.</summary>
    public decimal MonthlyPayroll { get; init; }

    /// <summary>Gets the Italian withholding taxes and contributions paid with the F24 of the 16th.</summary>
    public decimal MonthlyWithholdingAndContributions { get; init; }

    /// <summary>Gets the VAT due for a quarter.</summary>
    public decimal QuarterlyVat { get; init; }

    /// <summary>Gets the Italian December VAT advance.</summary>
    public decimal VatAdvance { get; init; }

    /// <summary>Gets the yearly income tax the two advances are taken from.</summary>
    public decimal AnnualIncomeTaxAdvance { get; init; }

    /// <summary>Gets the Swiss social security instalment of a quarter.</summary>
    public decimal QuarterlySocialSecurity { get; init; }

    /// <summary>Gets the Swiss year-end reconciliation of the social security instalments.</summary>
    public decimal SocialSecurityReconciliation { get; init; }

    /// <summary>Gets a value indicating whether a 13th salary is paid.</summary>
    public bool PaysThirteenthSalary { get; init; } = true;

    /// <summary>Gets a value indicating whether the Italian collective agreement pays a 14th salary.</summary>
    public bool PaysFourteenthSalary { get; init; }

    /// <summary>Gets the month (11 or 12) the Swiss 13th salary is paid.</summary>
    public int SwissThirteenthSalaryMonth { get; init; } = 11;
}
