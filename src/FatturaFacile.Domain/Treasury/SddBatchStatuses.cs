// <copyright file="SddBatchStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The life of a SEPA Direct Debit collection batch.</summary>
public static class SddBatchStatuses
{
    /// <summary>Prepared, no file yet.</summary>
    public const string Draft = "draft";

    /// <summary>The pain.008 file is built.</summary>
    public const string Exported = "exported";

    /// <summary>The file was sent to the bank.</summary>
    public const string Submitted = "submitted";

    /// <summary>The bank credited the batch.</summary>
    public const string Settled = "settled";

    /// <summary>Some debits came back.</summary>
    public const string PartiallyReturned = "partially_returned";

    /// <summary>Every debit came back.</summary>
    public const string Returned = "returned";

    /// <summary>Cancelled before being sent.</summary>
    public const string Cancelled = "cancelled";
}
