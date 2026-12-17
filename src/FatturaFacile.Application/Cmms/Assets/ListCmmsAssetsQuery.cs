// <copyright file="ListCmmsAssetsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Lists the assets.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListCmmsAssetsQuery(GridRequest Grid, CmmsAssetFilters Filters) : IRequest<GridResult<CmmsAssetDto>>;
