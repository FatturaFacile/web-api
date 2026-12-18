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

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [AnnualVacation, ItPermessiRol, ItExFestivita, SickLeave, Accident, MaternityPaternity, ItLegge104, MilitaryCivilService, PaidSpecialLeave, UnpaidLeave];
}
