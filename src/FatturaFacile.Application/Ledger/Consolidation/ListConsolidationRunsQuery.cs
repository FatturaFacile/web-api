// <copyright file="ListConsolidationRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Lists the runs of a consolidation group (Laravel "ConsolidationRunController@index").
/// </summary>
/// <param name="GroupId">The group.</param>
/// <param name="FiscalPeriodId">The fiscal period to keep, if any.</param>
public sealed record ListConsolidationRunsQuery(Guid GroupId, Guid? FiscalPeriodId) : IQuery<IReadOnlyList<ConsolidationRunDto>>;
