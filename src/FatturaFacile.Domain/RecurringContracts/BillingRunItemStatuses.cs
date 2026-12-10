// <copyright file="BillingRunItemStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RecurringContracts;

/// <summary>
/// The outcomes of a billing run item.
/// </summary>
public static class BillingRunItemStatuses
{
    /// <summary>The value "success".</summary>
    public const string Success = "success";

    /// <summary>The value "skipped".</summary>
    public const string Skipped = "skipped";

    /// <summary>The value "failed".</summary>
    public const string Failed = "failed";
}
