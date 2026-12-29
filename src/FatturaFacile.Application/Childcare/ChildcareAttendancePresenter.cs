// <copyright file="ChildcareAttendancePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;

namespace FatturaFacile.Application.Childcare;

/// <summary>Turns stored attendances and corrections into their records, opening the encrypted values.</summary>
/// <param name="protector">The field protection.</param>
public sealed class ChildcareAttendancePresenter(ISecretProtector protector)
{
    /// <summary>Presents an attendance.</summary>
    /// <param name="attendance">The attendance.</param>
    /// <returns>The record.</returns>
    public ChildcareAttendanceDto Present(ChildcareAttendance attendance)
    {
        ArgumentNullException.ThrowIfNull(attendance);
        return new ChildcareAttendanceDto(
            attendance.Id,
            attendance.ChildId,
            attendance.Date,
            attendance.Status,
            attendance.AbsenceReason,
            attendance.CheckInAt,
            attendance.CheckOutAt,
            attendance.CheckedInBy,
            attendance.CheckedOutBy,
            attendance.PickedUpBy,
            Temperature(attendance),
            attendance.CreatedAt,
            attendance.UpdatedAt);
    }

    /// <summary>Presents a correction.</summary>
    /// <param name="correction">The correction.</param>
    /// <returns>The record.</returns>
    public ChildcareAttendanceCorrectionDto Present(ChildcareAttendanceCorrection correction)
    {
        ArgumentNullException.ThrowIfNull(correction);
        return new ChildcareAttendanceCorrectionDto(
            correction.Id,
            correction.AttendanceId,
            correction.Field,
            Open(correction.OldValueProtected),
            Open(correction.NewValueProtected),
            correction.Reason,
            correction.CorrectedBy,
            correction.CreatedAt);
    }

    /// <summary>Opens the temperature of an attendance.</summary>
    /// <param name="attendance">The attendance.</param>
    /// <returns>The temperature, or null.</returns>
    public decimal? Temperature(ChildcareAttendance attendance)
    {
        ArgumentNullException.ThrowIfNull(attendance);
        return Open(attendance.TemperatureProtected) is { } text ? decimal.Parse(text, CultureInfo.InvariantCulture) : null;
    }

    /// <summary>Encrypts a temperature.</summary>
    /// <param name="temperature">The temperature.</param>
    /// <returns>The encrypted text, or null.</returns>
    public string? Seal(decimal? temperature) =>
        temperature is { } value ? protector.Protect(value.ToString("0.0", CultureInfo.InvariantCulture)) : null;

    private string? Open(string? value) => value is null ? null : protector.Unprotect(value);
}
