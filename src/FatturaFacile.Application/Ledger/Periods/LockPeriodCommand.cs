// <copyright file="LockPeriodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Closes a soft closed period, or locks one of its subledgers (needs "finance.period.lock").
/// </summary>
/// <param name="Id">The period.</param>
public sealed record LockPeriodCommand(Guid Id) : ICommand<AccountingPeriodDto>, ITransactionalRequest
{
    /// <summary>Gets the subledger to lock alone, as "AR"; without it the period is closed.</summary>
    public string? Subledger { get; init; }
}
