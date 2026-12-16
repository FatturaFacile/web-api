// <copyright file="UpdatePackingParcelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Sets the packaging, the dimensions and the content of an open parcel; the theoretical weight follows the content
/// ("PUT /api/v1/wms/packing/parcels/{id}").
/// </summary>
/// <param name="ParcelId">The parcel.</param>
/// <param name="Change">What changes.</param>
public sealed record UpdatePackingParcelCommand(Guid ParcelId, ParcelChange Change) : ICommand<ShipmentParcelDto>, ITransactionalRequest;
