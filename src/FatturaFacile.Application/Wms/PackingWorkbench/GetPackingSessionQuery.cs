// <copyright file="GetPackingSessionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Reads a packing session with the order, what is left to pack, the parcels and the next order ("GET /api/v1/wms/packing/sessions/{id}").
/// </summary>
/// <param name="SessionId">The session.</param>
public sealed record GetPackingSessionQuery(Guid SessionId) : IQuery<PackingSessionDto>;
