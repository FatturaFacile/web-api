// <copyright file="RecordParcelWeightCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Records the weight of an open parcel from the scale, a manual entry or the theoretical weight
/// ("POST /api/v1/wms/packing/parcels/{id}/weight").
/// </summary>
/// <param name="ParcelId">The parcel.</param>
public sealed record RecordParcelWeightCommand(Guid ParcelId) : ICommand<ShipmentParcelDto>, ITransactionalRequest
{
    /// <summary>Gets where the weight comes from: scale, manual or theoretical.</summary>
    public Optional<string?> Source { get; init; }

    /// <summary>Gets the weight in kilograms; required unless the source is theoretical.</summary>
    public Optional<decimal?> WeightKg { get; init; }
}
