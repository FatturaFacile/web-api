// <copyright file="GetCarrierServiceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// Reads a carrier service ("GET /api/v1/wms/carrier-services/{id}").
/// </summary>
/// <param name="CarrierServiceId">The service.</param>
public sealed record GetCarrierServiceQuery(Guid CarrierServiceId) : IQuery<CarrierServiceDto>;
