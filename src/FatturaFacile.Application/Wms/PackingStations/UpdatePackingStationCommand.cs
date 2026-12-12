// <copyright file="UpdatePackingStationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Changes a packing station ("PUT /api/v1/wms/packing/stations/{id}"): only the fields that are sent change.
/// </summary>
/// <param name="PackingStationId">The station.</param>
public sealed record UpdatePackingStationCommand(Guid PackingStationId) : ICommand<PackingStationDto>, ITransactionalRequest, IPackingStationBody
{
    /// <inheritdoc />
    public Optional<string?> Code { get; init; }

    /// <inheritdoc />
    public Optional<string?> Name { get; init; }

    /// <inheritdoc />
    public Optional<string?> ScaleMode { get; init; }

    /// <inheritdoc />
    public Optional<string?> ScaleEndpoint { get; init; }

    /// <inheritdoc />
    public Optional<string?> LabelPrinterName { get; init; }

    /// <inheritdoc />
    public Optional<string?> DocPrinterName { get; init; }

    /// <inheritdoc />
    public Optional<bool?> IsActive { get; init; }
}
