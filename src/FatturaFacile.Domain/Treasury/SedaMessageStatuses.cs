// <copyright file="SedaMessageStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The statuses of a SEDA message.</summary>
public static class SedaMessageStatuses
{
    /// <summary>Waiting for the answer.</summary>
    public const string Pending = "pending";

    /// <summary>Accepted by the debtor bank.</summary>
    public const string Accepted = "accepted";

    /// <summary>Refused by the debtor bank.</summary>
    public const string Rejected = "rejected";
}
