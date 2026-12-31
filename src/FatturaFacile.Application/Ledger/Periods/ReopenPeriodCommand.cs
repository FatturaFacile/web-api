// <copyright file="ReopenPeriodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Reopens a closed period (needs "finance.period.reopen" and a reason, which is audited).
/// </summary>
/// <param name="Id">The period.</param>
public sealed record ReopenPeriodCommand(Guid Id) : ICommand<AccountingPeriodDto>, ITransactionalRequest
{
    /// <summary>Gets the mandatory reason.</summary>
    public string? Reason { get; init; }
}
