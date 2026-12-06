// <copyright file="UpdatePeriodCloseTaskStatusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Marks a close task done, waived (a note with the reason is required) or open again (Laravel "UpdatePeriodCloseTaskStatusRequest");
/// refused with 409 when the period is closed.
/// </summary>
/// <param name="Id">The fiscal period identifier.</param>
/// <param name="TaskId">The task identifier.</param>
public sealed record UpdatePeriodCloseTaskStatusCommand(Guid Id, Guid TaskId) : ICommand<PeriodCloseTaskDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the new status: "open", "done" or "waived".
    /// </summary>
    public Optional<string?> Status { get; init; }

    /// <summary>
    /// Gets the completion note, up to 1000 characters; required when the task is waived.
    /// </summary>
    public Optional<string?> Note { get; init; }
}
