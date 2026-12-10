// <copyright file="BillingRunStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RecurringContracts;

/// <summary>
/// The states of a billing run.
/// </summary>
public static class BillingRunStatuses
{
    /// <summary>The value "running".</summary>
    public const string Running = "running";

    /// <summary>The value "completed".</summary>
    public const string Completed = "completed";

    /// <summary>The value "partial_failure".</summary>
    public const string PartialFailure = "partial_failure";

    /// <summary>The value "failed".</summary>
    public const string Failed = "failed";
}
