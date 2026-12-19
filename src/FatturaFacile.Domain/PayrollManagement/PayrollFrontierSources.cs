// <copyright file="PayrollFrontierSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>How a day of the work location ledger was recorded.</summary>
public static class PayrollFrontierSources
{
    /// <summary>Typed in by a user.</summary>
    public const string Manual = "manual";

    /// <summary>Imported from the clock-in records.</summary>
    public const string Attendance = "attendance";
}
