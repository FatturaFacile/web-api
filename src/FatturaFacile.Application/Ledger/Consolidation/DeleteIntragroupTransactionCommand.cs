// <copyright file="DeleteIntragroupTransactionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Deletes an intragroup transaction (Laravel "ConsolidationInputController@destroyTransaction").
/// </summary>
/// <param name="Id">The transaction to delete.</param>
public sealed record DeleteIntragroupTransactionCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
