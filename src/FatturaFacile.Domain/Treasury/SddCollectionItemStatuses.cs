// <copyright file="SddCollectionItemStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The statuses of one direct debit of a batch.</summary>
public static class SddCollectionItemStatuses
{
    /// <summary>Waiting for the bank.</summary>
    public const string Pending = "pending";

    /// <summary>Booked as collected.</summary>
    public const string Collected = "collected";

    /// <summary>Returned or cancelled.</summary>
    public const string Returned = "returned";
}
