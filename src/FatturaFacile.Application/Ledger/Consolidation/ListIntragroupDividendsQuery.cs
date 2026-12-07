// <copyright file="ListIntragroupDividendsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Lists the intragroup dividends of a group (Laravel "ConsolidationInputController@indexDividends").
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record ListIntragroupDividendsQuery(Guid GroupId) : IQuery<IReadOnlyList<IntragroupDividendDto>>;
