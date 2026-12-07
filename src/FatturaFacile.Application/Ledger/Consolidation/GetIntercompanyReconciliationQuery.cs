// <copyright file="GetIntercompanyReconciliationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Reconciles the intercompany balances of a group at the end of a fiscal period (Laravel "ConsolidationRunController@reconciliation").
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record GetIntercompanyReconciliationQuery(Guid GroupId) : IQuery<IntercompanyReconciliationDto>
{
    /// <summary>
    /// Gets the fiscal period of the group owner.
    /// </summary>
    public Guid? FiscalPeriodId { get; init; }
}
