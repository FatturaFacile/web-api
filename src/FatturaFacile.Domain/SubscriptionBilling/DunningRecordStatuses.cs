// <copyright file="DunningRecordStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The statuses of a dunning case.
/// </summary>
public static class DunningRecordStatuses
{
    /// <summary>Open.</summary>
    public const string Active = "active";

    /// <summary>Closed because the invoice was paid.</summary>
    public const string Resolved = "resolved";

    /// <summary>Replaced by a newer case of the same invoice.</summary>
    public const string Superseded = "superseded";
}
