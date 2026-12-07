// <copyright file="GetConsolidationGroupQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Shows a consolidation group with its members and its intercompany relations (Laravel "ConsolidationGroupController@show").
/// </summary>
/// <param name="Id">The group.</param>
public sealed record GetConsolidationGroupQuery(Guid Id) : IQuery<ConsolidationGroupDto>;
