// <copyright file="GetLoadUnitQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Gets a load unit ("GET /api/v1/wms/load-units/{id}").
/// </summary>
/// <param name="LoadUnitId">The load unit.</param>
public sealed record GetLoadUnitQuery(Guid LoadUnitId) : IQuery<LoadUnitDto>;
