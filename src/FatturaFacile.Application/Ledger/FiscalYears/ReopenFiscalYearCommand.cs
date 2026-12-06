// <copyright file="ReopenFiscalYearCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// Reopens a closed fiscal year before the general assembly approves it and reverses its closing entries.
/// </summary>
/// <param name="Id">The fiscal year identifier.</param>
public sealed record ReopenFiscalYearCommand(Guid Id) : ICommand<FiscalYearDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the reason, from 3 to 500 characters.
    /// </summary>
    public Optional<string?> Reason { get; init; }
}
