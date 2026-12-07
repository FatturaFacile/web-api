// <copyright file="LockConsolidationRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Locks a consolidation run so that it can no longer be deleted (Laravel "ConsolidationRunController@lock").
/// </summary>
/// <param name="RunId">The run to lock.</param>
public sealed record LockConsolidationRunCommand(Guid RunId) : ICommand<ConsolidationRunDto>, ITransactionalRequest;
