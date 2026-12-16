// <copyright file="GetPackingParcelLabelQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The carrier label of a closed parcel: raw ZPL or a 100 x 150 mm PDF ("GET /api/v1/wms/packing/parcels/{id}/label").
/// </summary>
/// <param name="ParcelId">The parcel.</param>
/// <param name="Format">"zpl" (default) or "pdf".</param>
public sealed record GetPackingParcelLabelQuery(Guid ParcelId, string? Format) : IQuery<PackingLabelFile>;
