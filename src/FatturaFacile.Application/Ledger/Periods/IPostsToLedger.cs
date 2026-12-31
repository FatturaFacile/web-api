// <copyright file="IPostsToLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Marks a request that posts to the ledger on a date it states, so that the pipeline refuses a locked period before the handler runs.
/// </summary>
public interface IPostsToLedger
{
    /// <summary>
    /// Gets the posting date, when the request states one.
    /// </summary>
    public DateOnly? PostingDate { get; }

    /// <summary>
    /// Gets the ledger, or <see langword="null"/> for the statutory one.
    /// </summary>
    public string? LedgerType { get; }
}
