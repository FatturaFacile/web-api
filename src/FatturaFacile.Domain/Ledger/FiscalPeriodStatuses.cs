// <copyright file="FiscalPeriodStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The statuses of a fiscal period (column "status" of "fiscal_periods").
/// </summary>
public static class FiscalPeriodStatuses
{
    /// <summary>
    /// The period accepts postings.
    /// </summary>
    public const string Open = "open";

    /// <summary>
    /// The period is soft closed: only the holders of the period lock permission post to it.
    /// </summary>
    public const string SoftClosed = "soft_closed";

    /// <summary>
    /// The period was closed: every subledger is locked.
    /// </summary>
    public const string Closed = "closed";

    /// <summary>
    /// The period is locked for good.
    /// </summary>
    public const string HardLocked = "hard_locked";

    /// <summary>
    /// The period was locked by the fiduciary (the external accountant).
    /// </summary>
    public const string LockedByFiduciary = "locked_by_fiduciary";
}
