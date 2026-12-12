// <copyright file="SddMandateStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The statuses of a mandate.</summary>
public static class SddMandateStatuses
{
    /// <summary>In force.</summary>
    public const string Active = "active";

    /// <summary>Temporarily not collectable.</summary>
    public const string Suspended = "suspended";

    /// <summary>Revoked by the debtor or the creditor.</summary>
    public const string Revoked = "revoked";

    /// <summary>Unused or past its validity.</summary>
    public const string Expired = "expired";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Active, Suspended, Revoked, Expired];
}
