// <copyright file="PrivacyRetentionRunStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The outcomes of a retention run.
/// </summary>
public static class PrivacyRetentionRunStatuses
{
    /// <summary>
    /// The run finished.
    /// </summary>
    public const string Completed = "completed";

    /// <summary>
    /// The table is no longer eligible for a policy.
    /// </summary>
    public const string Skipped = "skipped";

    /// <summary>
    /// The run failed.
    /// </summary>
    public const string Failed = "failed";
}
