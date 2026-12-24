// <copyright file="ListCustomsTariffHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Lists the tariff lines used before, most recent first.</summary>
/// <param name="Search">A part of the description.</param>
/// <param name="CommodityCode">The start of the tariff number.</param>
/// <param name="OriginCountry">The country of origin.</param>
/// <param name="ConsigneeContactId">Only for this consignee.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListCustomsTariffHistoryQuery(string? Search, string? CommodityCode, string? OriginCountry, Guid? ConsigneeContactId, GridRequest Grid)
    : IRequest<GridResult<CustomsTariffHistoryDto>>;
