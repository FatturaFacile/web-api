// <copyright file="AddPeriodCloseTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Adds a task to the close checklist of an open fiscal period (Laravel "StorePeriodCloseTaskRequest"); refused with 409 when the
/// period is closed.
/// </summary>
/// <param name="Id">The fiscal period identifier.</param>
public sealed record AddPeriodCloseTaskCommand(Guid Id) : ICommand<PeriodCloseTaskDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the title, up to 190 characters.
    /// </summary>
    public Optional<string?> Title { get; init; }

    /// <summary>
    /// Gets the description, up to 1000 characters.
    /// </summary>
    public Optional<string?> Description { get; init; }

    /// <summary>
    /// Gets a value indicating whether the task stops the closing of the period; blocking when not sent.
    /// </summary>
    public Optional<bool?> IsBlocking { get; init; }
}
