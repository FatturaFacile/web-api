// <copyright file="ListSrmScorecardsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// Pages the SRM ratings of the suppliers active in a period ("GET /procurement/srm/scorecards"). The listing parameters are the
/// raw query-string values so that the validator can answer type errors with 422.
/// </summary>
/// <param name="Period">The period (only "from" and "to" are read).</param>
/// <param name="Search">Keeps the suppliers whose name contains the text.</param>
/// <param name="Tier">Keeps one tier: A, B, C or D.</param>
/// <param name="Sort">The sort field (see <see cref="SrmScorecardListing.SortFields"/>); "score" by default.</param>
/// <param name="Direction">"asc" or "desc" (the default).</param>
/// <param name="Page">The page number (1 by default).</param>
/// <param name="PerPage">The page size (20 by default, at most 100).</param>
public sealed record ListSrmScorecardsQuery(
    ProcurementPeriodInput Period,
    string? Search,
    string? Tier,
    string? Sort,
    string? Direction,
    string? Page,
    string? PerPage) : IQuery<GridPagedResult<SrmSupplierRatingDto>>;
