// <copyright file="LmLeaveTypeCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>The codes of the leave types the leave management rules know.</summary>
public static class LmLeaveTypeCodes
{
    /// <summary>The leave type AnnualVacation_Ferie_Ferien.</summary>
    public const string AnnualVacation = "AnnualVacation_Ferie_Ferien";

    /// <summary>The leave type IT_PermessiROL.</summary>
    public const string ItPermessiRol = "IT_PermessiROL";

    /// <summary>The leave type IT_ExFestivita.</summary>
    public const string ItExFestivita = "IT_ExFestivita";

    /// <summary>The leave type SickLeave_Malattia.</summary>
    public const string SickLeave = "SickLeave_Malattia";

    /// <summary>The leave type Accident_Infortunio_SUVA_INAIL.</summary>
    public const string Accident = "Accident_Infortunio_SUVA_INAIL";

    /// <summary>The leave type MaternityPaternity_Congedo.</summary>
    public const string MaternityPaternity = "MaternityPaternity_Congedo";

    /// <summary>The leave type IT_Legge104_Permessi.</summary>
    public const string ItLegge104 = "IT_Legge104_Permessi";

    /// <summary>The leave type CH_MilitaryCivilService_EO_APG.</summary>
    public const string MilitaryCivilService = "CH_MilitaryCivilService_EO_APG";

    /// <summary>The leave type PaidSpecialLeave_MarriageBereavement.</summary>
    public const string PaidSpecialLeave = "PaidSpecialLeave_MarriageBereavement";

    /// <summary>The leave type UnpaidLeave.</summary>
    public const string UnpaidLeave = "UnpaidLeave";

    private static readonly string[] BalanceConsumers = [AnnualVacation, ItPermessiRol, ItExFestivita];

    private static readonly string[] Curtailing = [SickLeave, Accident, MilitaryCivilService, UnpaidLeave];

    private static readonly string[] HourlyTypes = [ItPermessiRol, ItExFestivita, ItLegge104];

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [AnnualVacation, ItPermessiRol, ItExFestivita, SickLeave, Accident, MaternityPaternity, ItLegge104, MilitaryCivilService, PaidSpecialLeave, UnpaidLeave];

    /// <summary>Tells whether a leave type draws from a balance: the vacation, the ROL hours and the former holidays.</summary>
    /// <param name="code">The leave type code.</param>
    /// <returns>True when the leave consumes a balance.</returns>
    public static bool ConsumesBalance(string code) => BalanceConsumers.Contains(code, StringComparer.Ordinal);

    /// <summary>Tells whether a leave type counts toward the Italian comporto.</summary>
    /// <param name="code">The leave type code.</param>
    /// <returns>True for sick leave.</returns>
    public static bool CountsTowardComporto(string code) => string.Equals(code, SickLeave, StringComparison.Ordinal);

    /// <summary>Tells whether a leave type counts toward the Swiss vacation curtailment of art. 329b CO.</summary>
    /// <param name="code">The leave type code.</param>
    /// <returns>True for sick leave, accident, military or civil service and unpaid leave.</returns>
    public static bool CountsTowardCurtailment(string code) => Curtailing.Contains(code, StringComparer.Ordinal);

    /// <summary>Gets the unit a leave type is requested in when nothing else is chosen.</summary>
    /// <param name="code">The leave type code.</param>
    /// <returns>Hours for the ROL hours, the former holidays and the Legge 104 permits, days otherwise.</returns>
    public static string DefaultUnitMode(string code) => HourlyTypes.Contains(code, StringComparer.Ordinal) ? LmUnitModes.Hours : LmUnitModes.Days;
}
