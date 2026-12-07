// <copyright file="GetConsolidationGoodwillScheduleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Reads the goodwill schedule of a consolidation run (Laravel "ConsolidationRunController@goodwillSchedule").
/// </summary>
/// <param name="RunId">The run.</param>
public sealed record GetConsolidationGoodwillScheduleQuery(Guid RunId) : IQuery<GoodwillScheduleDto>;
