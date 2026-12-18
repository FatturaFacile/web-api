// <copyright file="PayableHoursFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>The figures a payable hours breakdown is worked out from.</summary>
/// <param name="WorkedMinutes">The worked minutes.</param>
/// <param name="OvertimeTiers">The overtime by rule.</param>
/// <param name="NightMinutes">The night work minutes.</param>
/// <param name="SundayHolidayMinutes">The Sunday and public holiday minutes.</param>
/// <param name="Leave">The minutes of leave by kind.</param>
/// <param name="CreditedMinutes">The minutes credited by paid absences.</param>
/// <param name="TargetMinutes">The target minutes of the working time engine.</param>
/// <param name="FteTargetMinutes">The FTE target minutes.</param>
public sealed record PayableHoursFacts(
    int WorkedMinutes,
    IReadOnlyList<OvertimeTierDto> OvertimeTiers,
    int NightMinutes,
    int SundayHolidayMinutes,
    LeaveMinutes Leave,
    int CreditedMinutes,
    int TargetMinutes,
    int FteTargetMinutes)
{
    /// <summary>Gets the paid leave minutes.</summary>
    public int PaidLeaveMinutes => Leave.Paid;

    /// <summary>Gets the unpaid leave minutes.</summary>
    public int UnpaidLeaveMinutes => Leave.Unpaid;

    /// <summary>Gets the sick leave minutes.</summary>
    public int SickMinutes => Leave.Sick;

    /// <summary>Gets the accident leave minutes.</summary>
    public int AccidentMinutes => Leave.Accident;
}
