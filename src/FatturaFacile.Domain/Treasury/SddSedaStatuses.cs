// <copyright file="SddSedaStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The alignment of a mandate with the debtor bank (SEDA).</summary>
public static class SddSedaStatuses
{
    /// <summary>Not sent.</summary>
    public const string NotSent = "not_sent";

    /// <summary>Waiting for the answer.</summary>
    public const string Pending = "pending";

    /// <summary>Confirmed.</summary>
    public const string Confirmed = "confirmed";

    /// <summary>Refused.</summary>
    public const string Rejected = "rejected";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [NotSent, Pending, Confirmed, Rejected];
}
