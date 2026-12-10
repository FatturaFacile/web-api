// <copyright file="AuditActorTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AuditLedger;

/// <summary>
/// The kinds of actor of an entry of the audit ledger (Laravel "ActorType").
/// </summary>
public static class AuditActorTypes
{
    /// <summary>A signed-in user.</summary>
    public const string User = "user";

    /// <summary>The system itself.</summary>
    public const string System = "system";

    /// <summary>An API key.</summary>
    public const string ApiKey = "api_key";

    /// <summary>A background job.</summary>
    public const string Job = "job";

    /// <summary>
    /// Normalizes a stored actor type: the legacy "system_job" is a job, an unknown value is the system.
    /// </summary>
    /// <param name="value">The stored value.</param>
    /// <returns>The actor type.</returns>
    public static string FromStored(string? value) => value switch
    {
        User => User,
        ApiKey => ApiKey,
        Job or "system_job" => Job,
        _ => System,
    };
}
