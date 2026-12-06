// <copyright file="PayrollPostingStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The statuses of a payroll run towards the ledger (Laravel "PayrollLedgerPosting" constants).
/// </summary>
public static class PayrollPostingStatuses
{
    /// <summary>
    /// The run is closed and waits to be posted.
    /// </summary>
    public const string Pending = "pending";

    /// <summary>
    /// The run is posted.
    /// </summary>
    public const string Posted = "posted";

    /// <summary>
    /// The run was reopened after posting and the reversal could not be booked yet.
    /// </summary>
    public const string ReversalPending = "reversal_pending";

    /// <summary>
    /// The posting of the run was reversed.
    /// </summary>
    public const string Reversed = "reversed";

    /// <summary>
    /// The run was reopened before it ever reached the ledger.
    /// </summary>
    public const string Withdrawn = "withdrawn";

    /// <summary>
    /// The maximum length of the status column.
    /// </summary>
    public const int MaxLength = 30;
}
