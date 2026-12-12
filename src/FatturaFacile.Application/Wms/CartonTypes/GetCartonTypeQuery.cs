// <copyright file="GetCartonTypeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// Reads a carton type ("GET /api/v1/wms/packing/carton-types/{id}").
/// </summary>
/// <param name="CartonTypeId">The carton type.</param>
public sealed record GetCartonTypeQuery(Guid CartonTypeId) : IQuery<CartonTypeDto>;
