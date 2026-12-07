// <copyright file="DeleteConsolidationGroupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Deletes a consolidation group with everything it owns (Laravel "ConsolidationGroupController@destroy").
/// </summary>
/// <param name="Id">The group to delete.</param>
public sealed record DeleteConsolidationGroupCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
