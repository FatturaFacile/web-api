// <copyright file="GetPackingSessionListQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The packing list of an order, as data, printable HTML or PDF ("GET /api/v1/wms/packing/sessions/{id}/packing-list").
/// </summary>
/// <param name="SessionId">The session.</param>
/// <param name="Format">"json" (default), "html" or "pdf".</param>
public sealed record GetPackingSessionListQuery(Guid SessionId, string? Format) : IQuery<PackingListDocument>;
