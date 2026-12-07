// <copyright file="DeleteConsolidationAccountMappingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Deletes a group account mapping (Laravel "ConsolidationInputController@destroyAccountMapping").
/// </summary>
/// <param name="Id">The mapping to delete.</param>
public sealed record DeleteConsolidationAccountMappingCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
