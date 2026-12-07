// <copyright file="ListIntragroupTransactionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Lists the intragroup transactions of a group (Laravel "ConsolidationInputController@indexTransactions").
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record ListIntragroupTransactionsQuery(Guid GroupId) : IQuery<IReadOnlyList<IntragroupTransactionDto>>;
