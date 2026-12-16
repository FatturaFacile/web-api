// <copyright file="ClosePackingParcelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Closes a parcel: it gets its SSCC and its carrier label ("POST /api/v1/wms/packing/parcels/{id}/close").
/// </summary>
/// <param name="ParcelId">The parcel.</param>
public sealed record ClosePackingParcelCommand(Guid ParcelId) : ICommand<ShipmentParcelDto>, ITransactionalRequest
{
    /// <summary>Gets the format of the carrier label.</summary>
    public Optional<string?> LabelFormat { get; init; }
}
