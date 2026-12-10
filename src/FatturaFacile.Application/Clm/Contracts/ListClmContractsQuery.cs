// <copyright file="ListClmContractsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Lists the contracts of the active company as a grid page, the nearest notice deadline first.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListClmContractsQuery(GridRequest Grid, ClmContractFilter Filter) : IQuery<GridResult<ClmContractDto>>;
