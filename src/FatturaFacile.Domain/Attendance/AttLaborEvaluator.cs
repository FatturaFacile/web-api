// <copyright file="AttLaborEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>
/// Judges one working day against the labour law: the Swiss one (ArG, OLL 1, CO) over the three recording regimes of the SECO, and the
/// Italian one (D.Lgs. 66/2003: break, daily and weekly rest, 48 hours on average, overtime), plus the telework quota of the cross-border
/// commuters. The position of the employee is never evaluated here: it is read only at the punch.
/// </summary>
public static class AttLaborEvaluator
{
    /// <summary>The minutes of daily rest between two shifts (art. 15a ArG, art. 7 D.Lgs. 66/2003).</summary>
    public const int DailyRestMinutes = 660;

    /// <summary>The worked minutes above which the Italian break is due (art. 8 D.Lgs. 66/2003).</summary>
    public const int ItalianBreakThresholdMinutes = 360;

    /// <summary>The minutes of the Italian minimum break.</summary>
    public const int ItalianMinimumBreakMinutes = 10;

    /// <summary>The reference period of four months in days.</summary>
    public const int ReferencePeriodDays = 120;

    /// <summary>The maximum average week in minutes.</summary>
    public const int AverageWeeklyLimitMinutes = 2880;

    /// <summary>The weekly rest of 35 consecutive hours in minutes.</summary>
    public const int WeeklyRestMinutes = 2100;

    /// <summary>The days with worked time a year needs before the telework share gives a signal.</summary>
    public const int MinimumWorkingDays = 10;

    private const decimal WarningShareOfQuota = 0.8m;
    private const decimal Percent = 100m;
    private const int Decimals = 2;

    /// <summary>Gives the break an employer owes by the length of the working day (art. 15 ArG).</summary>
    /// <param name="workedMinutes">The worked minutes.</param>
    /// <returns>15 minutes above 5.5 hours, 30 above 7, 60 above 9.</returns>
    public static int SwissRequiredBreak(int workedMinutes) => workedMinutes switch
    {
        > 540 => 60,
        > 420 => 30,
        > 330 => 15,
        _ => 0,
    };

    /// <summary>Evaluates a day.</summary>
    /// <param name="input">The day.</param>
    /// <returns>The verdict.</returns>
    public static AttLaborVerdict Evaluate(AttLaborInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return string.Equals(input.Jurisdiction, AttJurisdictions.Italy, StringComparison.Ordinal) ? Italian(input) : Swiss(input);
    }

    /// <summary>Checks the telework quota of a cross-border commuter on a remote day.</summary>
    /// <param name="input">The day.</param>
    /// <returns>The finding, or null.</returns>
    public static AttLaborAnomaly? Telework(AttLaborInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var remote = string.Equals(input.WorkMode, AttWorkModes.RemoteSmartWorking, StringComparison.Ordinal);
        if (!input.CrossBorderCommuter || !remote || input.WorkingDaysYtd < MinimumWorkingDays)
        {
            return null;
        }

        var percentage = Math.Round(input.TeleworkDaysYtd * Percent / input.WorkingDaysYtd, Decimals, MidpointRounding.AwayFromZero);
        var values = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["percentage"] = percentage,
            ["maximum"] = input.TeleworkMaxPercentage,
            ["telework_days"] = input.TeleworkDaysYtd,
            ["working_days"] = input.WorkingDaysYtd,
        };
        var violation = percentage > input.TeleworkMaxPercentage;
        return violation || percentage >= input.TeleworkMaxPercentage * WarningShareOfQuota
            ? new AttLaborAnomaly(AttAnomalyCodes.FrontaliereTelework25PctThresholdWarning, violation, values)
            : null;
    }

    private static AttLaborVerdict Swiss(AttLaborInput input)
    {
        var regime = input.Regime ?? AttRecordingRegimes.FullArt73;
        var anomalies = new List<AttLaborAnomaly>();
        if (Telework(input) is { } quota)
        {
            anomalies.Add(quota);
        }

        if (string.Equals(regime, AttRecordingRegimes.WaiverArt73a, StringComparison.Ordinal))
        {
            return new AttLaborVerdict(anomalies, 0, 0, 0, 0, 0, 0, MealVoucherEligible: false);
        }

        var required = SwissRequiredBreak(input.WorkedMinutes);
        var deducted = 0;
        if (string.Equals(regime, AttRecordingRegimes.FullArt73, StringComparison.Ordinal))
        {
            if (input.MissingClockOut)
            {
                anomalies.Add(Anomaly(AttAnomalyCodes.MissingClockOut, violation: false));
            }

            if (input.WorkedMinutes > 0 && input.BreakMinutes < required)
            {
                var shortfall = required - input.BreakMinutes;
                deducted = input.AutoDeductMandatoryBreak ? Math.Min(shortfall, input.WorkedMinutes) : 0;
                anomalies.Add(Anomaly(
                    AttAnomalyCodes.ChArgArt15BreakShortfall,
                    violation: !input.AutoDeductMandatoryBreak,
                    ("worked_minutes", input.WorkedMinutes),
                    ("required_minutes", required),
                    ("recorded_minutes", input.BreakMinutes),
                    ("shortfall_minutes", shortfall),
                    ("deducted_minutes", deducted)));
            }

            if (Rest(input) is { } rest && rest < DailyRestMinutes)
            {
                anomalies.Add(Anomaly(AttAnomalyCodes.ChArgDailyRestUnder11h, violation: true, ("rest_minutes", rest), ("required_minutes", DailyRestMinutes)));
            }
        }

        var net = Math.Max(0, input.WorkedMinutes - deducted);
        var week = input.WeekMinutesBefore + net;
        if (week > input.SwissMaxWeeklyLegalMinutes)
        {
            anomalies.Add(Anomaly(AttAnomalyCodes.ChArgWeeklyMaxExceeded, violation: true, ("week_minutes", week), ("maximum_minutes", input.SwissMaxWeeklyLegalMinutes)));
        }

        var (ueberstunden, ueberzeit) = AttOvertime.Swiss(input.WeekMinutesBefore, net, input.WeeklyContractualMinutes, input.SwissMaxWeeklyLegalMinutes);
        if (input.OutsideGeofence)
        {
            anomalies.Add(Anomaly(AttAnomalyCodes.OutsideGeofence, violation: false));
        }

        return new AttLaborVerdict(anomalies, required, deducted, net, ueberstunden, ueberzeit, 0, MealVoucher(input, net));
    }

    private static AttLaborVerdict Italian(AttLaborInput input)
    {
        var anomalies = new List<AttLaborAnomaly>();
        if (input.MissingClockOut)
        {
            anomalies.Add(Anomaly(AttAnomalyCodes.MissingClockOut, violation: false));
        }

        var required = input.WorkedMinutes > ItalianBreakThresholdMinutes ? ItalianMinimumBreakMinutes : 0;
        var deducted = 0;
        if (required > 0 && input.BreakMinutes < required)
        {
            var shortfall = required - input.BreakMinutes;
            deducted = input.AutoDeductMandatoryBreak ? Math.Min(shortfall, input.WorkedMinutes) : 0;
            anomalies.Add(Anomaly(
                AttAnomalyCodes.ItDlgs66Break6hMissing,
                violation: !input.AutoDeductMandatoryBreak,
                ("worked_minutes", input.WorkedMinutes),
                ("required_minutes", required),
                ("recorded_minutes", input.BreakMinutes),
                ("shortfall_minutes", shortfall),
                ("deducted_minutes", deducted)));
        }

        if (Rest(input) is { } rest && rest < DailyRestMinutes)
        {
            anomalies.Add(Anomaly(AttAnomalyCodes.ItDlgs66Rest11hViolation, violation: true, ("rest_minutes", rest), ("required_minutes", DailyRestMinutes)));
        }

        var net = Math.Max(0, input.WorkedMinutes - deducted);
        var average = (int)Math.Round((input.RollingWindowMinutesBefore + net) * 7d / ReferencePeriodDays, MidpointRounding.AwayFromZero);
        if (average > AverageWeeklyLimitMinutes)
        {
            anomalies.Add(Anomaly(AttAnomalyCodes.ItDlgs66Weekly48hAvgExceeded, violation: true, ("average_weekly_minutes", average), ("maximum_minutes", AverageWeeklyLimitMinutes), ("period_days", ReferencePeriodDays)));
        }

        if (Telework(input) is { } quota)
        {
            anomalies.Add(quota);
        }

        if (input.OutsideGeofence)
        {
            anomalies.Add(Anomaly(AttAnomalyCodes.OutsideGeofence, violation: false));
        }

        var overtime = AttOvertime.Italian(input.WeekMinutesBefore, net, input.WeeklyContractualMinutes);
        var ytd = input.YtdOvertimeMinutesBefore + overtime;
        if (input.AnnualOvertimeCapMinutes > 0 && ytd > input.AnnualOvertimeCapMinutes)
        {
            anomalies.Add(Anomaly(AttAnomalyCodes.ItDlgs66AnnualOvertimeCapExceeded, violation: true, ("ytd_overtime_minutes", ytd), ("cap_minutes", input.AnnualOvertimeCapMinutes), ("exceeded_by_minutes", ytd - input.AnnualOvertimeCapMinutes)));
        }

        if (input.MaxConsecutiveRestMinutesLast7Days is { } longest && longest < WeeklyRestMinutes)
        {
            anomalies.Add(Anomaly(AttAnomalyCodes.ItDlgs66WeeklyRest35hViolation, violation: true, ("longest_rest_minutes", longest), ("required_minutes", WeeklyRestMinutes)));
        }

        return new AttLaborVerdict(anomalies, required, deducted, net, 0, 0, overtime, MealVoucher(input, net));
    }

    private static int? Rest(AttLaborInput input) =>
        input.FirstInAt is { } first && input.PreviousShiftEndAt is { } previous ? (int)Math.Floor((first - previous).TotalMinutes) : null;

    private static bool MealVoucher(AttLaborInput input, int net)
    {
        var eats = string.Equals(input.WorkMode, AttWorkModes.OnSiteOffice, StringComparison.Ordinal) || string.Equals(input.WorkMode, AttWorkModes.FieldClientSite, StringComparison.Ordinal);
        return input.MealVoucherEligible && eats && net > 0 && net >= input.MealVoucherMinWorkedMinutes;
    }

    private static AttLaborAnomaly Anomaly(string code, bool violation, params (string Key, object Value)[] values) =>
        new(code, violation, values.ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal));
}
