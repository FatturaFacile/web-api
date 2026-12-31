// <copyright file="OpenFiscalYearCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Opens a fiscal year and its periods from a fiscal calendar (needs "finance.year.close").
/// </summary>
public sealed record OpenFiscalYearCommand : ICommand<FiscalYearDto>, ITransactionalRequest
{
    /// <summary>Gets the fiscal calendar.</summary>
    public Guid? CalendarId { get; init; }

    /// <summary>Gets the number of the year: the calendar year in which it ends.</summary>
    public int? FiscalYear { get; init; }
}
