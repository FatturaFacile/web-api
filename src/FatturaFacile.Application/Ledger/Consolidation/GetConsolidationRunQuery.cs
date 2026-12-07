// <copyright file="GetConsolidationRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Reads a consolidation run with its adjustments (Laravel "ConsolidationRunController@show").
/// </summary>
/// <param name="RunId">The run.</param>
public sealed record GetConsolidationRunQuery(Guid RunId) : IQuery<ConsolidationRunDto>;
