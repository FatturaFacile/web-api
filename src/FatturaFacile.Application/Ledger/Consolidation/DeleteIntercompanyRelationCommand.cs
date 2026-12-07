// <copyright file="DeleteIntercompanyRelationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Deletes an intercompany relation with its account mappings (Laravel "ConsolidationGroupController@destroyRelation").
/// </summary>
/// <param name="Id">The relation to delete.</param>
public sealed record DeleteIntercompanyRelationCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
