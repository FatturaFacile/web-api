// <copyright file="ListCmmsSparePartsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>Lists the spare parts.</summary>
/// <param name="Grid">The page, sort and column filters.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListCmmsSparePartsQuery(GridRequest Grid, CmmsSparePartFilters Filters) : IRequest<GridResult<CmmsSparePartDto>>;
