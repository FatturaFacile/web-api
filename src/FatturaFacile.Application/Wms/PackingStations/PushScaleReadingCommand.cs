// <copyright file="PushScaleReadingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Stores a weight pushed by the serial bridge of a workbench ("POST /api/v1/wms/packing/stations/{id}/scale-reading").
/// </summary>
/// <param name="PackingStationId">The station.</param>
public sealed record PushScaleReadingCommand(Guid PackingStationId) : ICommand<ScaleReadingDto>, ITransactionalRequest
{
    /// <summary>Gets the weight in kilograms (greater than 0, at most 99999).</summary>
    public Optional<decimal?> WeightKg { get; init; }
}
