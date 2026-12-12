// <copyright file="CreatePackingStationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Creates a packing station ("POST /api/v1/wms/packing/stations").
/// </summary>
public sealed record CreatePackingStationCommand : ICommand<PackingStationDto>, ITransactionalRequest, IPackingStationBody
{
    /// <summary>Gets the warehouse the station belongs to.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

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
