// <copyright file="LockPayrollReconciliationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>
/// Locks a payroll month: the working time of the month is closed and the reconciliation is kept as a snapshot. Blocking anomalies
/// refuse the lock unless they are acknowledged with a reason, which stays in the snapshot and in the history of the working time.
/// </summary>
public sealed record LockPayrollReconciliationCommand : ICommand<PayrollReconciliationLockDto>, ITransactionalRequest
{
    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month (1 to 12).</summary>
    public int Month { get; init; }

    /// <summary>Gets a value indicating whether the blocking anomalies are acknowledged.</summary>
    public Optional<bool?> AcknowledgeBlockingAnomalies { get; init; }

    /// <summary>Gets the reason that overrides the blocking anomalies.</summary>
    public Optional<string?> OverrideReason { get; init; }

    /// <summary>Gets a value indicating whether the working time is transferred to the payroll inputs while locking.</summary>
    public Optional<bool?> TransferToPayroll { get; init; }
}
