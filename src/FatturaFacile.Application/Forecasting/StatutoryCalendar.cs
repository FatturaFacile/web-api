// <copyright file="StatutoryCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Forecasting;

/// <summary>
/// The recurring tax, social security and payroll outflows of a jurisdiction. Italy: F24 on the 16th, quarterly VAT (May 16,
/// Aug 20, Nov 16, Mar 16), the VAT advance on Dec 27, the income tax advances on Jun 30 and Nov 30, the 13th salary in December
/// and the 14th in June. Switzerland: quarterly MWST two months after the quarter, AVS/LPP instalments with the year-end
/// reconciliation, and the 13th salary. A date on a weekend rolls to Monday; public holidays are not modelled.
/// </summary>
public static class StatutoryCalendar
{
    /// <summary>The tax category.</summary>
    public const string Tax = "tax";

    /// <summary>The social security category.</summary>
    public const string SocialSecurity = "social_security";

    /// <summary>The payroll category.</summary>
    public const string Payroll = "payroll";

    /// <summary>Lists the events whose cash date falls within a window, ordered by cash date and code.</summary>
    /// <param name="country">"CH" for Switzerland, anything else for Italy.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="profile">The amounts; events without amount are left out.</param>
    /// <returns>The events.</returns>
    public static IReadOnlyList<StatutoryEventDto> Between(string? country, DateOnly from, DateOnly to, StatutoryProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        var swiss = string.Equals(country, "CH", StringComparison.OrdinalIgnoreCase);
        List<StatutoryEventDto> events = [];
        for (var year = from.Year - 1; year <= to.Year + 1; year++)
        {
            foreach (var (nominal, code, category, amount) in swiss ? Swiss(year, profile) : Italian(year, profile))
            {
                var date = NextBusinessDay(nominal);
                if (amount > 0m && date >= from && date <= to)
                {
                    events.Add(new StatutoryEventDto
                    {
                        Date = Iso(date),
                        NominalDate = Iso(nominal),
                        Code = code,
                        Category = category,
                        Amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero),
                    });
                }
            }
        }

        return [.. events.OrderBy(e => e.Date, StringComparer.Ordinal).ThenBy(e => e.Code, StringComparer.Ordinal)];
    }

    private static List<(DateOnly Date, string Code, string Category, decimal Amount)> Italian(int year, StatutoryProfile profile)
    {
        List<(DateOnly, string, string, decimal)> events = [];
        for (var month = 1; month <= 12; month++)
        {
            events.Add((new DateOnly(year, month, 16), "F24", Tax, profile.MonthlyWithholdingAndContributions));
        }

        events.Add((new DateOnly(year, 5, 16), "LIPE_Q1", Tax, profile.QuarterlyVat));
        events.Add((new DateOnly(year, 8, 20), "LIPE_Q2", Tax, profile.QuarterlyVat));
        events.Add((new DateOnly(year, 11, 16), "LIPE_Q3", Tax, profile.QuarterlyVat));
        events.Add((new DateOnly(year, 3, 16), "LIPE_Q4", Tax, profile.QuarterlyVat));
        events.Add((new DateOnly(year, 12, 27), "IVA_ADVANCE", Tax, profile.VatAdvance));
        events.Add((new DateOnly(year, 6, 30), "TAX_ADVANCE_JUN", Tax, profile.AnnualIncomeTaxAdvance * 0.4m));
        events.Add((new DateOnly(year, 11, 30), "TAX_ADVANCE_NOV", Tax, profile.AnnualIncomeTaxAdvance * 0.6m));
        if (profile.PaysThirteenthSalary)
        {
            events.Add((new DateOnly(year, 12, 20), "SALARY_13TH", Payroll, profile.MonthlyPayroll));
        }

        if (profile.PaysFourteenthSalary)
        {
            events.Add((new DateOnly(year, 6, 20), "SALARY_14TH", Payroll, profile.MonthlyPayroll));
        }

        return events;
    }

    private static List<(DateOnly Date, string Code, string Category, decimal Amount)> Swiss(int year, StatutoryProfile profile)
    {
        List<(DateOnly, string, string, decimal)> events =
        [
            (new DateOnly(year, 5, 31), "MWST_Q1", Tax, profile.QuarterlyVat),
            (new DateOnly(year, 8, 31), "MWST_Q2", Tax, profile.QuarterlyVat),
            (new DateOnly(year, 11, 30), "MWST_Q3", Tax, profile.QuarterlyVat),
            (new DateOnly(year, 2, DateTime.DaysInMonth(year, 2)), "MWST_Q4", Tax, profile.QuarterlyVat),
        ];
        foreach (var month in (int[])[1, 4, 7, 10])
        {
            events.Add((new DateOnly(year, month, 10), "AVS_LPP", SocialSecurity, profile.QuarterlySocialSecurity));
        }

        events.Add((new DateOnly(year, 1, 31), "AVS_LPP_RECONCILIATION", SocialSecurity, profile.SocialSecurityReconciliation));
        if (profile.PaysThirteenthSalary)
        {
            events.Add((new DateOnly(year, profile.SwissThirteenthSalaryMonth == 12 ? 12 : 11, 25), "SALARY_13TH", Payroll, profile.MonthlyPayroll));
        }

        return events;
    }

    private static DateOnly NextBusinessDay(DateOnly date)
    {
        var shift = 0;
        if (date.DayOfWeek == DayOfWeek.Saturday)
        {
            shift = 2;
        }
        else if (date.DayOfWeek == DayOfWeek.Sunday)
        {
            shift = 1;
        }

        return date.AddDays(shift);
    }

    private static string Iso(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
