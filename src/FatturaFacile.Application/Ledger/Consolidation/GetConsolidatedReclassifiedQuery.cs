// <copyright file="GetConsolidatedReclassifiedQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Reads the consolidated figures of a run laid out by a statement scheme (Laravel "ConsolidationRunController@reclassified").
/// </summary>
/// <param name="RunId">The run.</param>
public sealed record GetConsolidatedReclassifiedQuery(Guid RunId) : IQuery<ConsolidatedReclassifiedDto>
{
    /// <summary>
    /// Gets the statement scheme.
    /// </summary>
    public Guid? SchemeId { get; init; }
}
