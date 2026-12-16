// <copyright file="ListTransactionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Lists the ledger of a position, the latest movement first.</summary>
/// <param name="HoldingId">The position.</param>
public sealed record ListTransactionsQuery(Guid HoldingId) : IQuery<IReadOnlyList<TransactionDto>>;
