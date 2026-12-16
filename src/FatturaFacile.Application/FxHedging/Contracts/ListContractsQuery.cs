// <copyright file="ListContractsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>Lists the FX derivative contracts, the latest maturity first.</summary>
/// <param name="Grid">The paging and sorting of the grid.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListContractsQuery(GridRequest Grid, ContractFilters Filters) : IQuery<GridResult<ContractDto>>;
