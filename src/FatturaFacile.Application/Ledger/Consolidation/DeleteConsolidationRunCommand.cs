// <copyright file="DeleteConsolidationRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Deletes a consolidation run with its balances and adjustments; a locked run cannot be deleted
/// (Laravel "ConsolidationRunController@destroy").
/// </summary>
/// <param name="RunId">The run to delete.</param>
public sealed record DeleteConsolidationRunCommand(Guid RunId) : ICommand<bool>, ITransactionalRequest;
