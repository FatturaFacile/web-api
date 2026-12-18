// <copyright file="PayableHoursDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>
/// The payable hours of an employee, or of the whole company, for a payroll month, in minutes with the same figures in hours.
/// The worked time splits into ordinary and overtime; night work and Sunday or holiday work are classifications of the worked
/// time, not additions to it. Absences count the minutes of the working days they cover. The payable time is the worked time plus
/// the time credited by paid absences, and the balance is the payable time minus the target.
/// </summary>
public sealed record PayableHoursDto
{
    /// <summary>Gets the worked minutes.</summary>
    public int WorkedMinutes { get; init; }

    /// <summary>Gets the ordinary minutes (worked minus overtime).</summary>
    public int OrdinaryMinutes { get; init; }

    /// <summary>Gets the overtime minutes.</summary>
    public int OvertimeMinutes { get; init; }

    /// <summary>Gets the night work minutes.</summary>
    public int NightMinutes { get; init; }

    /// <summary>Gets the Sunday and public holiday minutes.</summary>
    public int SundayHolidayMinutes { get; init; }

    /// <summary>Gets the paid leave minutes.</summary>
    public int PaidLeaveMinutes { get; init; }

    /// <summary>Gets the unpaid leave minutes.</summary>
    public int UnpaidLeaveMinutes { get; init; }

    /// <summary>Gets the sick leave minutes.</summary>
    public int SickMinutes { get; init; }

    /// <summary>Gets the accident leave minutes.</summary>
    public int AccidentMinutes { get; init; }

    /// <summary>Gets the minutes credited by paid absences.</summary>
    public int CreditedMinutes { get; init; }

    /// <summary>Gets the target minutes of the working time engine.</summary>
    public int TargetMinutes { get; init; }

    /// <summary>Gets the full-time monthly target times the FTE ratio, in minutes.</summary>
    public int FteTargetMinutes { get; init; }

    /// <summary>Gets the overtime by rule.</summary>
    public IReadOnlyList<OvertimeTierDto> OvertimeTiers { get; init; } = [];

    /// <summary>Gets the payable minutes (worked plus credited).</summary>
    public int PayableMinutes => WorkedMinutes + CreditedMinutes;

    /// <summary>Gets the balance in minutes (payable minus target).</summary>
    public int BalanceMinutes => PayableMinutes - TargetMinutes;

    /// <summary>Gets the worked hours.</summary>
    public decimal WorkedHours => HoursOf(WorkedMinutes);

    /// <summary>Gets the ordinary hours.</summary>
    public decimal OrdinaryHours => HoursOf(OrdinaryMinutes);

    /// <summary>Gets the overtime hours.</summary>
    public decimal OvertimeHours => HoursOf(OvertimeMinutes);

    /// <summary>Gets the night work hours.</summary>
    public decimal NightHours => HoursOf(NightMinutes);

    /// <summary>Gets the Sunday and public holiday hours.</summary>
    public decimal SundayHolidayHours => HoursOf(SundayHolidayMinutes);

    /// <summary>Gets the paid leave hours.</summary>
    public decimal PaidLeaveHours => HoursOf(PaidLeaveMinutes);

    /// <summary>Gets the unpaid leave hours.</summary>
    public decimal UnpaidLeaveHours => HoursOf(UnpaidLeaveMinutes);

    /// <summary>Gets the sick leave hours.</summary>
    public decimal SickHours => HoursOf(SickMinutes);

    /// <summary>Gets the accident leave hours.</summary>
    public decimal AccidentHours => HoursOf(AccidentMinutes);

    /// <summary>Gets the credited hours.</summary>
    public decimal CreditedHours => HoursOf(CreditedMinutes);

    /// <summary>Gets the payable hours.</summary>
    public decimal PayableHours => HoursOf(PayableMinutes);

    /// <summary>Gets the target hours.</summary>
    public decimal TargetHours => HoursOf(TargetMinutes);

    /// <summary>Gets the FTE target hours.</summary>
    public decimal FteTargetHours => HoursOf(FteTargetMinutes);

    /// <summary>Gets the balance hours.</summary>
    public decimal BalanceHours => HoursOf(BalanceMinutes);

    /// <summary>Works out the decimal hours of some minutes.</summary>
    /// <param name="minutes">The minutes.</param>
    /// <returns>The hours, with two decimals.</returns>
    public static decimal HoursOf(int minutes) => decimal.Round(minutes / 60m, 2, MidpointRounding.AwayFromZero);

    /// <summary>Works out the breakdown of an employee.</summary>
    /// <param name="facts">The figures.</param>
    /// <returns>The breakdown.</returns>
    public static PayableHoursDto Compute(PayableHoursFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        var overtime = facts.OvertimeTiers.Sum(x => x.Minutes);
        return new PayableHoursDto
        {
            WorkedMinutes = facts.WorkedMinutes,
            OrdinaryMinutes = Math.Max(0, facts.WorkedMinutes - overtime),
            OvertimeMinutes = overtime,
            OvertimeTiers = facts.OvertimeTiers,
            NightMinutes = facts.NightMinutes,
            SundayHolidayMinutes = facts.SundayHolidayMinutes,
            PaidLeaveMinutes = facts.PaidLeaveMinutes,
            UnpaidLeaveMinutes = facts.UnpaidLeaveMinutes,
            SickMinutes = facts.SickMinutes,
            AccidentMinutes = facts.AccidentMinutes,
            CreditedMinutes = facts.CreditedMinutes,
            TargetMinutes = facts.TargetMinutes,
            FteTargetMinutes = facts.FteTargetMinutes,
        };
    }

    /// <summary>Adds several breakdowns; the overtime of the same rule is merged.</summary>
    /// <param name="parts">The breakdowns.</param>
    /// <returns>The sum.</returns>
    public static PayableHoursDto Sum(IReadOnlyCollection<PayableHoursDto> parts)
    {
        ArgumentNullException.ThrowIfNull(parts);
        var tiers = new Dictionary<string, OvertimeTierDto>(StringComparer.Ordinal);
        foreach (var tier in parts.SelectMany(x => x.OvertimeTiers))
        {
            var key = tier.RuleCode ?? string.Empty;
            tiers[key] = tiers.TryGetValue(key, out var known) ? known with { Minutes = known.Minutes + tier.Minutes } : tier;
        }

        return new PayableHoursDto
        {
            WorkedMinutes = parts.Sum(x => x.WorkedMinutes),
            OrdinaryMinutes = parts.Sum(x => x.OrdinaryMinutes),
            OvertimeMinutes = parts.Sum(x => x.OvertimeMinutes),
            OvertimeTiers = [.. tiers.Values],
            NightMinutes = parts.Sum(x => x.NightMinutes),
            SundayHolidayMinutes = parts.Sum(x => x.SundayHolidayMinutes),
            PaidLeaveMinutes = parts.Sum(x => x.PaidLeaveMinutes),
            UnpaidLeaveMinutes = parts.Sum(x => x.UnpaidLeaveMinutes),
            SickMinutes = parts.Sum(x => x.SickMinutes),
            AccidentMinutes = parts.Sum(x => x.AccidentMinutes),
            CreditedMinutes = parts.Sum(x => x.CreditedMinutes),
            TargetMinutes = parts.Sum(x => x.TargetMinutes),
            FteTargetMinutes = parts.Sum(x => x.FteTargetMinutes),
        };
    }
}
