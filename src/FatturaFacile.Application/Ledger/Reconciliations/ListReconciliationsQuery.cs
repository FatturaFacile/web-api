// <copyright file="ListReconciliationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Reconciliations;

/// <summary>
/// Lists the reconciliation runs, newest first (Laravel "ReconciliationController@index").
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListReconciliationsQuery(GridRequest Grid) : IQuery<GridResult<ReconciliationRunDto>>;
