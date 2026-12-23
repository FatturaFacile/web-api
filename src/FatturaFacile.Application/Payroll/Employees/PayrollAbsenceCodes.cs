// <copyright file="PayrollAbsenceCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Constants;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.Payroll.Employees;

/// <summary>
/// Maps the absence types of the desktop payroll (<see cref="AbsenceType"/>) to the stored payroll absence codes
/// (<see cref="PayrollAbsenceTypes"/>) and back.
/// </summary>
public static class PayrollAbsenceCodes
{
    private static readonly (string Legacy, string Stored)[] _codes =
    [
        (AbsenceType.Sickness, PayrollAbsenceTypes.Sickness),
        (AbsenceType.Accident, PayrollAbsenceTypes.Accident),
        (AbsenceType.Maternity, PayrollAbsenceTypes.Maternity),
        (AbsenceType.Paternity, PayrollAbsenceTypes.Paternity),
        (AbsenceType.Military, PayrollAbsenceTypes.MilitaryService),
        (AbsenceType.Unpaid, PayrollAbsenceTypes.UnpaidLeave),
        (AbsenceType.Vacation, PayrollAbsenceTypes.Vacation),
        (AbsenceType.Other, PayrollAbsenceTypes.Other),
    ];

    /// <summary>
    /// Converts a desktop absence type to its stored code.
    /// </summary>
    /// <param name="absenceType">The desktop absence type.</param>
    /// <returns>The stored code; an unknown value is returned unchanged.</returns>
    public static string ToStored(string absenceType) =>
        Array.Find(_codes, c => string.Equals(c.Legacy, absenceType, StringComparison.Ordinal)).Stored ?? absenceType;

    /// <summary>
    /// Converts a stored absence code to the desktop absence type.
    /// </summary>
    /// <param name="code">The stored code.</param>
    /// <returns>The desktop absence type; an unknown value is returned unchanged.</returns>
    public static string FromStored(string code) =>
        Array.Find(_codes, c => string.Equals(c.Stored, code, StringComparison.Ordinal)).Legacy ?? code;
}
