// <copyright file="FrontierTeleworkLevels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>How close a worker is to the 25 % teleworking threshold of the IT-CH agreement.</summary>
public static class FrontierTeleworkLevels
{
    /// <summary>Well below the threshold.</summary>
    public const string Ok = "ok";

    /// <summary>In the warning zone.</summary>
    public const string Warning = "warning";

    /// <summary>At risk.</summary>
    public const string Critical = "critical";

    /// <summary>The threshold is reached: the frontier status is lost.</summary>
    public const string Breach = "breach";

    /// <summary>Gets the severity of a level, from 0 (ok) to 3 (breach).</summary>
    /// <param name="level">The level.</param>
    /// <returns>The severity.</returns>
    public static int Severity(string level) => level switch
    {
        Warning => 1,
        Critical => 2,
        Breach => 3,
        _ => 0,
    };
}
