// <copyright file="BillingTimings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RecurringContracts;

/// <summary>
/// When a billing cycle is invoiced.
/// </summary>
public static class BillingTimings
{
    /// <summary>The value "in_advance".</summary>
    public const string InAdvance = "in_advance";

    /// <summary>The value "in_arrears".</summary>
    public const string InArrears = "in_arrears";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [InAdvance, InArrears];
}
