// <copyright file="ReverseYearEndCloseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Reverses the year-end close while the next year has no postings beyond its opening entries (needs "finance.year.close").
/// </summary>
/// <param name="Id">The fiscal year.</param>
public sealed record ReverseYearEndCloseCommand(Guid Id) : ICommand<FiscalYearDto>, ITransactionalRequest
{
    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }
}
