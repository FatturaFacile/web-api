// <copyright file="PayrollShortTimeClaimStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The statuses of a monthly short-time work claim.</summary>
public static class PayrollShortTimeClaimStatuses
{
    /// <summary>The compensation was calculated.</summary>
    public const string Calculated = "calculated";

    /// <summary>The compensation was applied to the payroll inputs of the month.</summary>
    public const string Applied = "applied";
}
