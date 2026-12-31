// <copyright file="GetRetailStockQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Gets the stock across the channels, lowest sellable quantity first.</summary>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Limit">The most products returned.</param>
public sealed record GetRetailStockQuery(Guid? WarehouseId, int? Limit) : IRequest<IReadOnlyList<RetailStockLevelDto>>;
