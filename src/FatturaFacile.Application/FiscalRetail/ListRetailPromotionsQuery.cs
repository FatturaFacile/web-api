// <copyright file="ListRetailPromotionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Lists the promotions, by priority.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Type">The kind filter.</param>
/// <param name="IsActive">The in-use filter.</param>
public sealed record ListRetailPromotionsQuery(GridRequest Grid, string? Type, bool? IsActive) : IRequest<GridResult<RetailPromotionDto>>;
