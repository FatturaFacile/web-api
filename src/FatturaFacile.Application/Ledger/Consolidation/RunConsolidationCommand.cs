// <copyright file="RunConsolidationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Consolidates a group for a fiscal period of its owner and keeps the result as a new version of the run
/// (Laravel "ConsolidationRunController@store").
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record RunConsolidationCommand(Guid GroupId) : ICommand<ConsolidationRunDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the fiscal period of the group owner.
    /// </summary>
    public Guid? FiscalPeriodId { get; init; }
}
