// <copyright file="GetRetailCatalogQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Gets the catalogue shared by the till and the web shops.</summary>
/// <param name="PosTerminalId">The till whose price list and warehouse apply.</param>
/// <param name="Search">Part of name, SKU or barcode.</param>
/// <param name="CategoryId">The category.</param>
/// <param name="PriceListId">The price list.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="UpdatedSince">Only products changed from then on.</param>
/// <param name="Limit">The most products returned.</param>
public sealed record GetRetailCatalogQuery(
    Guid? PosTerminalId,
    string? Search,
    Guid? CategoryId,
    Guid? PriceListId,
    Guid? WarehouseId,
    DateTimeOffset? UpdatedSince,
    int? Limit) : IRequest<RetailCatalogDto>;
