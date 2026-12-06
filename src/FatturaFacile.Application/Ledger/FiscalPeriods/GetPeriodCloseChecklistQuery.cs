// <copyright file="GetPeriodCloseChecklistQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Reads the close checklist of a fiscal period: the automatic checks and the tasks of the users.
/// </summary>
/// <param name="Id">The fiscal period identifier.</param>
public sealed record GetPeriodCloseChecklistQuery(Guid Id) : IQuery<PeriodCloseChecklistDto>;
