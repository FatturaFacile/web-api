// <copyright file="ApproveFiscalYearAgmCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// Records the approval of a closed fiscal year at the general assembly (AGM), locking the year against reopening.
/// </summary>
/// <param name="Id">The fiscal year identifier.</param>
public sealed record ApproveFiscalYearAgmCommand(Guid Id) : ICommand<FiscalYearDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the reference of the resolution, up to 190 characters.
    /// </summary>
    public Optional<string?> ResolutionReference { get; init; }
}
