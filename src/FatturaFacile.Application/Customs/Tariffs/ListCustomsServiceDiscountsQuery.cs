// <copyright file="ListCustomsServiceDiscountsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Lists the service discounts of the customers.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListCustomsServiceDiscountsQuery(GridRequest Grid) : IRequest<GridResult<CustomsServiceDiscountDto>>;
