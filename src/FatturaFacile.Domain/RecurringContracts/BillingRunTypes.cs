// <copyright file="BillingRunTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RecurringContracts;

/// <summary>
/// How a billing run started.
/// </summary>
public static class BillingRunTypes
{
    /// <summary>The value "scheduled".</summary>
    public const string Scheduled = "scheduled";

    /// <summary>The value "manual".</summary>
    public const string Manual = "manual";
}
