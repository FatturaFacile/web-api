// <copyright file="ListCarrierServicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// Lists the carrier services by code, filtered by carrier and search (Laravel "CarrierServiceController::index").
/// </summary>
/// <param name="Grid">The paging, sorting and column filters.</param>
/// <param name="ShippingCarrierId">The carrier, as sent.</param>
/// <param name="Search">Part of the code or the name.</param>
public sealed record ListCarrierServicesQuery(GridRequest Grid, string? ShippingCarrierId, string? Search) : IQuery<GridResult<CarrierServiceDto>>;
