// <copyright file="GetLoadUnitLabelQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The pallet label of a load unit ("GET /api/v1/wms/load-units/{id}/label").
/// </summary>
/// <param name="LoadUnitId">The unit.</param>
/// <param name="Format">The format: zpl (default), html or pdf.</param>
public sealed record GetLoadUnitLabelQuery(Guid LoadUnitId, string? Format) : IQuery<LoadUnitLabelDto>;
