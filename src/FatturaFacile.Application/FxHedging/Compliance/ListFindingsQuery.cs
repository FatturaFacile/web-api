// <copyright file="ListFindingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Compliance;

/// <summary>Lists the audit trail of the safe harbour checks, the latest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListFindingsQuery(GridRequest Grid, FindingFilters Filters) : IQuery<GridResult<FindingDto>>;
