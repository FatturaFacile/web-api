// <copyright file="GetReconciliationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Reconciliations;

/// <summary>
/// Reads one reconciliation run (Laravel "ReconciliationController@show").
/// </summary>
/// <param name="Id">The run.</param>
public sealed record GetReconciliationQuery(Guid Id) : IQuery<ReconciliationRunDto>;
