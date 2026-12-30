// <copyright file="CustomsLedgerPostingStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The statuses of a ledger posting.</summary>
public static class CustomsLedgerPostingStatuses
{
    /// <summary>Not yet in the ledger.</summary>
    public const string Pending = "pending";

    /// <summary>In the ledger.</summary>
    public const string Posted = "posted";

    /// <summary>Nothing to post, such as an amount not charged.</summary>
    public const string NotPostable = "not_postable";
}
