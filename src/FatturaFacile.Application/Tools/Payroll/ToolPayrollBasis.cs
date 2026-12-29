// <copyright file="ToolPayrollBasis.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payroll.Swiss;

namespace FatturaFacile.Application.Tools.Payroll;

/// <summary>
/// The gross salary of a calculation and the shared arithmetic: every contribution is rounded to 5 centimes as on a payslip,
/// per instalment and per year.
/// </summary>
public sealed class ToolPayrollBasis
{
    private const decimal Hundred = 100m;
    private const decimal MonthsPerYear = 12m;

    private ToolPayrollBasis(ToolPayrollRates rates, decimal annual, int instalments, int birthYear)
    {
        Rates = rates;
        Annual = annual;
        Instalments = instalments;
        BirthDate = new DateTime(birthYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
    }

    /// <summary>Gets the statutory rates of the year.</summary>
    public ToolPayrollRates Rates { get; }

    /// <summary>Gets the gross salary of the year, unrounded.</summary>
    public decimal Annual { get; }

    /// <summary>Gets the number of salaries in the year, 12 or 13.</summary>
    public int Instalments { get; }

    /// <summary>Gets the first day of the year of birth; the statutory rules only look at the year.</summary>
    public DateTime BirthDate { get; }

    /// <summary>Gets the gross salary of one instalment, unrounded.</summary>
    public decimal PerInstalment => Annual / Instalments;

    /// <summary>Gets a value indicating whether AHV, ALV and family fund contributions are due at this age.</summary>
    public bool ContributionAge => SwissPayrollRules.IsContributionAge(BirthDate, Rates.Year);

    /// <summary>Builds the basis of a calculation.</summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="amount">The gross amount.</param>
    /// <param name="period">What the amount stands for.</param>
    /// <param name="instalments">The number of salaries in the year.</param>
    /// <param name="birthYear">The year of birth.</param>
    /// <returns>The basis.</returns>
    public static ToolPayrollBasis Of(int year, decimal amount, string period, int instalments, int birthYear)
    {
        var annual = string.Equals(period, ToolPayrollPeriods.Year, StringComparison.Ordinal) ? amount : amount * instalments;
        return new ToolPayrollBasis(ToolPayrollRates.ForYear(year), annual, instalments, birthYear);
    }

    /// <summary>Adds up lines.</summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The sum of the rounded amounts.</returns>
    public static ToolPayrollAmountDto Sum(IEnumerable<ToolPayrollLineDto> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var list = lines.ToList();
        return new ToolPayrollAmountDto(list.Sum(line => line.Month), list.Sum(line => line.Year));
    }

    /// <summary>The pension line: twelve deductions a year, also with thirteen salaries.</summary>
    /// <param name="legalYear">The statutory minimum of the party.</param>
    /// <param name="ownMonthly">The monthly amount of the pension plan, when known.</param>
    /// <param name="ratePercent">The statutory rate of the party, shown when no own amount is used.</param>
    /// <returns>The line.</returns>
    public static ToolPayrollLineDto PensionLine(decimal legalYear, decimal? ownMonthly, decimal ratePercent)
    {
        var year = (ownMonthly * MonthsPerYear) ?? legalYear;
        return new ToolPayrollLineDto(
            ToolPayrollLineCodes.Bvg,
            ownMonthly is null && legalYear > 0m ? ratePercent : null,
            SwissPayrollRules.RoundTo5Centimes(year / MonthsPerYear),
            SwissPayrollRules.RoundTo5Centimes(year));
    }

    /// <summary>Gets the statutory monthly pension contribution of a party.</summary>
    /// <param name="legalYear">The statutory minimum of the year.</param>
    /// <returns>The monthly amount.</returns>
    public static decimal PensionMonthly(decimal legalYear) => SwissPayrollRules.RoundTo5Centimes(legalYear / MonthsPerYear);

    /// <summary>A contribution of a rate on a salary, up to a ceiling of the year.</summary>
    /// <param name="code">The code of the contribution.</param>
    /// <param name="ratePercent">The rate.</param>
    /// <param name="ceiling">The largest annual salary the rate applies to, when there is one.</param>
    /// <returns>The rounded contribution.</returns>
    public ToolPayrollLineDto Contribution(string code, decimal ratePercent, decimal? ceiling = null)
    {
        var salary = ceiling is { } limit ? Math.Min(Annual, limit) : Annual;
        return Line(code, ratePercent, salary * ratePercent / Hundred);
    }

    /// <summary>A line of an annual amount spread over the instalments.</summary>
    /// <param name="code">The code of the line.</param>
    /// <param name="ratePercent">The rate shown, when there is one.</param>
    /// <param name="annualAmount">The unrounded amount of the year.</param>
    /// <returns>The amounts rounded to 5 centimes.</returns>
    public ToolPayrollLineDto Line(string code, decimal? ratePercent, decimal annualAmount) => new(
        code,
        ratePercent,
        SwissPayrollRules.RoundTo5Centimes(annualAmount / Instalments),
        SwissPayrollRules.RoundTo5Centimes(annualAmount));

    /// <summary>Gets the statutory minimum pension contributions.</summary>
    /// <returns>The coordinated salary and the shares.</returns>
    public ToolPayrollPension Pension()
    {
        var coordinated = SwissPayrollRules.BvgCoordinatedSalary(Annual, Rates.Year);
        var credit = SwissPayrollRules.BvgAgeCreditPercent(BirthDate, Rates.Year);
        var total = coordinated * credit / Hundred;
        var employer = total * Rates.BvgEmployerSharePercent / Hundred;
        return new ToolPayrollPension(coordinated, credit, total - employer, employer);
    }
}
