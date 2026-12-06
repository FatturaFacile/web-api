// <copyright file="ListLandedCostsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Lists the landed costs of the company, newest cost date first, optionally by status.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status filter, or <see langword="null"/>.</param>
public sealed record ListLandedCostsQuery(GridRequest Grid, string? Status = null) : IQuery<GridResult<LandedCostDto>>;
