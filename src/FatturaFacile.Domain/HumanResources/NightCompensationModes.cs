// <copyright file="NightCompensationModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>How the night work of an employee is compensated (ArG Art. 17b).</summary>
public static class NightCompensationModes
{
    /// <summary>A cash supplement of 25 percent, for occasional night work.</summary>
    public const string Cash25Percent = "cash_25_percent";

    /// <summary>A compensatory rest time of 10 percent, for regular night work.</summary>
    public const string Time10Percent = "time_10_percent";
}
