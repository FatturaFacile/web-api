// <copyright file="LmIndemnityRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.LeaveManagement;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Computes the statutory indemnity and the waiting period of an absence: the Italian INPS sick brackets, INAIL accident,
/// Legge 104 and maternity, and the Swiss IJM/KTG Wartefrist, LAINF/UVG/SUVA accident and IPG/EO compensation.
/// </summary>
public static class LmIndemnityRules
{
    private const int ItalianSickWaitingDays = 3;

    private const int ItalianSickFirstBracketDays = 17;

    private const int ItalianAccidentEmployerDays = 4;

    private const int ItalianAccidentFirstBracketDays = 86;

    private const int SwissSickWaitingDays = 30;

    private const int SwissAccidentWaitingDays = 2;

    private const decimal Full = 100m;

    private const decimal SwissCompensation = 80m;

    private const decimal ItalianSickTier2Default = 66.66m;

    /// <summary>Computes the indemnity of an absence.</summary>
    /// <param name="country">The country: CH or IT.</param>
    /// <param name="leaveType">The leave type code.</param>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <param name="policy">The policy of the request, or null.</param>
    /// <param name="ijmKtgWaitingDaysOverride">The waiting days of the IJM/KTG insurance, when the contract fixes them.</param>
    /// <param name="isOccupationalAccident">Whether the accident is occupational (SUVA BU) or not (NBU).</param>
    /// <returns>The breakdown.</returns>
    public static LmIndemnityDto Calculate(
        string country,
        string leaveType,
        DateOnly start,
        DateOnly end,
        LmEntitlementPolicy? policy,
        int? ijmKtgWaitingDaysOverride = null,
        bool? isOccupationalAccident = null)
    {
        ArgumentNullException.ThrowIfNull(country);
        ArgumentNullException.ThrowIfNull(leaveType);
        var calendarDays = Math.Max(1, end.DayNumber - start.DayNumber + 1);
        return string.Equals(country, LmCountries.Italy, StringComparison.Ordinal)
            ? Italian(leaveType, calendarDays, policy)
            : Swiss(leaveType, calendarDays, policy, ijmKtgWaitingDaysOverride, isOccupationalAccident);
    }

    private static LmIndemnityDto Italian(string leaveType, int calendarDays, LmEntitlementPolicy? policy)
    {
        if (string.Equals(leaveType, LmLeaveTypeCodes.SickLeave, StringComparison.Ordinal))
        {
            var carenza = Math.Min(calendarDays, policy?.WaitingPeriodDays ?? ItalianSickWaitingDays);
            var afterCarenza = Math.Max(0, calendarDays - carenza);
            var tier1 = Math.Min(afterCarenza, ItalianSickFirstBracketDays);
            return new LmIndemnityDto
            {
                Country = LmCountries.Italy,
                Regime = "it_inps_sick",
                TotalCalendarDays = calendarDays,
                EmployerWaitingDays = carenza,
                EmployerIndemnityPercent = policy?.EmployerIndemnityPercent ?? Full,
                Tier1InsurerDays = tier1,
                Tier1InsurerPercent = policy?.InsurerIndemnityPercent ?? 50m,
                Tier2InsurerDays = Math.Max(0, afterCarenza - tier1),
                Tier2InsurerPercent = policy?.InsurerIndemnityPercentTier2 ?? ItalianSickTier2Default,
                Notes = "IT INPS Malattia: days 1-3 employer carenza, days 4-20 INPS 50%, days 21+ INPS 66.66% (subject to CCNL integration).",
            };
        }

        if (string.Equals(leaveType, LmLeaveTypeCodes.Accident, StringComparison.Ordinal))
        {
            var employerDays = Math.Min(calendarDays, ItalianAccidentEmployerDays);
            var afterCarenza = Math.Max(0, calendarDays - ItalianAccidentEmployerDays);
            var tier1 = Math.Min(afterCarenza, ItalianAccidentFirstBracketDays);
            return new LmIndemnityDto
            {
                Country = LmCountries.Italy,
                Regime = "it_inail_accident",
                TotalCalendarDays = calendarDays,
                EmployerWaitingDays = employerDays,
                EmployerIndemnityPercent = 60m,
                Tier1InsurerDays = tier1,
                Tier1InsurerPercent = 60m,
                Tier2InsurerDays = Math.Max(0, afterCarenza - tier1),
                Tier2InsurerPercent = 75m,
                Notes = "IT INAIL: day 1 100% employer, days 2-4 employer 60% carenza, days 5-90 INAIL 60%, days 91+ INAIL 75%.",
            };
        }

        return leaveType switch
        {
            LmLeaveTypeCodes.ItLegge104 => Insured(LmCountries.Italy, "it_legge_104", calendarDays, Full, "Legge 104/1992: 100% INPS reimbursed paid permit (monthly cap 3 days / 18 hours)."),
            LmLeaveTypeCodes.MaternityPaternity => Insured(LmCountries.Italy, "it_inps_maternity", calendarDays, 80m, "IT INPS Maternity/Paternity: 80% INPS indemnity (100% for mandatory paternity 10 days)."),
            _ => Standard(LmCountries.Italy, leaveType, calendarDays, policy),
        };
    }

    private static LmIndemnityDto Swiss(string leaveType, int calendarDays, LmEntitlementPolicy? policy, int? ijmKtgWaitingDaysOverride, bool? isOccupationalAccident)
    {
        if (string.Equals(leaveType, LmLeaveTypeCodes.SickLeave, StringComparison.Ordinal))
        {
            var wartefrist = Math.Max(0, ijmKtgWaitingDaysOverride ?? policy?.WaitingPeriodDays ?? SwissSickWaitingDays);
            var employerDays = Math.Min(calendarDays, wartefrist);
            return new LmIndemnityDto
            {
                Country = LmCountries.Switzerland,
                Regime = "ch_ijm_ktg",
                TotalCalendarDays = calendarDays,
                EmployerWaitingDays = employerDays,
                EmployerIndemnityPercent = policy?.EmployerIndemnityPercent ?? Full,
                Tier1InsurerDays = Math.Max(0, calendarDays - employerDays),
                Tier1InsurerPercent = policy?.InsurerIndemnityPercent ?? SwissCompensation,
                Notes = string.Create(CultureInfo.InvariantCulture, $"CH IJM/KTG: {wartefrist}-day Wartefrist at employer burden, 80% IJM/KTG daily allowance thereafter."),
            };
        }

        if (string.Equals(leaveType, LmLeaveTypeCodes.Accident, StringComparison.Ordinal))
        {
            var employerDays = Math.Min(calendarDays, policy?.WaitingPeriodDays ?? SwissAccidentWaitingDays);
            var kind = isOccupationalAccident == false ? "NBU (non-occupational)" : "BU (occupational)";
            return new LmIndemnityDto
            {
                Country = LmCountries.Switzerland,
                Regime = "ch_lainf_suva",
                TotalCalendarDays = calendarDays,
                EmployerWaitingDays = employerDays,
                EmployerIndemnityPercent = SwissCompensation,
                Tier1InsurerDays = Math.Max(0, calendarDays - employerDays),
                Tier1InsurerPercent = SwissCompensation,
                Notes = $"CH LAINF/UVG/SUVA ({kind}): 80% employer on days 1-2, 80% SUVA/UVG indemnity starting from day 3.",
            };
        }

        return string.Equals(leaveType, LmLeaveTypeCodes.MilitaryCivilService, StringComparison.Ordinal) || string.Equals(leaveType, LmLeaveTypeCodes.MaternityPaternity, StringComparison.Ordinal)
            ? Insured(LmCountries.Switzerland, "ch_ipg_eo", calendarDays, SwissCompensation, "CH IPG/EO/APG: 80% daily compensation via compensation fund (Ausgleichskasse / Cassa di compensazione).")
            : Standard(LmCountries.Switzerland, leaveType, calendarDays, policy);
    }

    private static LmIndemnityDto Insured(string country, string regime, int calendarDays, decimal percent, string notes) => new()
    {
        Country = country,
        Regime = regime,
        TotalCalendarDays = calendarDays,
        Tier1InsurerDays = calendarDays,
        Tier1InsurerPercent = percent,
        Notes = notes,
    };

    private static LmIndemnityDto Standard(string country, string leaveType, int calendarDays, LmEntitlementPolicy? policy)
    {
        var paid = policy?.IsPaid ?? !string.Equals(leaveType, LmLeaveTypeCodes.UnpaidLeave, StringComparison.Ordinal);
        return new LmIndemnityDto
        {
            Country = country,
            Regime = paid ? "standard_paid" : "unpaid",
            TotalCalendarDays = calendarDays,
            EmployerWaitingDays = calendarDays,
            EmployerIndemnityPercent = paid ? Full : 0m,
            Notes = paid ? "Standard employer-paid leave." : "Unpaid leave.",
        };
    }
}
