// <copyright file="ListLeasesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Lists the leases, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListLeasesQuery(GridRequest Grid, LeaseListFilter Filter) : IQuery<GridResult<LeaseContractDto>>;
