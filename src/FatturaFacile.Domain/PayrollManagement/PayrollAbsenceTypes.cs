// <copyright file="PayrollAbsenceTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The kinds of absence that reduce the pay of an employee. The codes are what the API reports and the UI translates.</summary>
public static class PayrollAbsenceTypes
{
    /// <summary>Absence because of illness.</summary>
    public const string Sickness = "sickness";

    /// <summary>Absence because of an accident.</summary>
    public const string Accident = "accident";

    /// <summary>Maternity leave.</summary>
    public const string Maternity = "maternity";

    /// <summary>Paternity or parental leave.</summary>
    public const string Paternity = "paternity";

    /// <summary>Military or civil protection service.</summary>
    public const string MilitaryService = "military_service";

    /// <summary>Unpaid leave.</summary>
    public const string UnpaidLeave = "unpaid_leave";

    /// <summary>
    /// Holidays. Recorded by the desktop payroll; not accepted by the absence endpoints.
    /// </summary>
    public const string Vacation = "vacation";

    /// <summary>
    /// Any other paid absence. Recorded by the desktop payroll; not accepted by the absence endpoints.
    /// </summary>
    public const string Other = "other";

    /// <summary>Gets every absence type.</summary>
    public static IReadOnlyList<string> All { get; } = [Sickness, Accident, Maternity, Paternity, MilitaryService, UnpaidLeave];
}
