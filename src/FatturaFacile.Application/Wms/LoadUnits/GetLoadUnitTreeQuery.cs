// <copyright file="GetLoadUnitTreeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The content tree of a load unit ("GET /api/v1/wms/load-units/{id}/tree").
/// </summary>
/// <param name="LoadUnitId">The unit.</param>
public sealed record GetLoadUnitTreeQuery(Guid LoadUnitId) : IQuery<LoadUnitTreeDto>;
