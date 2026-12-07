// <copyright file="DeleteIntercompanyMappingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Deletes an account mapping of an intercompany relation (Laravel "ConsolidationGroupController@destroyMapping").
/// </summary>
/// <param name="Id">The mapping to delete.</param>
public sealed record DeleteIntercompanyMappingCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
