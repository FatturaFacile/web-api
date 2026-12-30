// <copyright file="GetCloseChecklistQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Reads what still stands between a period and its close.
/// </summary>
/// <param name="PeriodId">The period.</param>
public sealed record GetCloseChecklistQuery(Guid PeriodId) : IQuery<CloseChecklistDto>;
