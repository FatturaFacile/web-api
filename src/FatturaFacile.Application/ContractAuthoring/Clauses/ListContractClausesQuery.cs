// <copyright file="ListContractClausesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Clauses;

/// <summary>
/// Lists the clauses of the library of the active company, ordered by code.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListContractClausesQuery(GridRequest Grid, ContractClauseFilter Filter) : IQuery<GridResult<ContractClauseDto>>;
