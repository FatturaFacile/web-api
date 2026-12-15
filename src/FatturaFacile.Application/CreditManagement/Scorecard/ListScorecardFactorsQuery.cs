// <copyright file="ListScorecardFactorsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Lists the scorecard factors in calculation order.</summary>
/// <param name="Grid">The paging and column filters.</param>
public sealed record ListScorecardFactorsQuery(GridRequest Grid) : IQuery<GridResult<ScorecardFactorDto>>;
