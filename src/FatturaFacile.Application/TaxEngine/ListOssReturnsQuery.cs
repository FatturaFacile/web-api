// <copyright file="ListOssReturnsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Lists the returns, newest quarter first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="RegimeType">Only this scheme, when known.</param>
/// <param name="Year">Only this year, when set.</param>
public sealed record ListOssReturnsQuery(GridRequest Grid, string? RegimeType, int? Year) : IRequest<GridResult<OssReturnDto>>;
