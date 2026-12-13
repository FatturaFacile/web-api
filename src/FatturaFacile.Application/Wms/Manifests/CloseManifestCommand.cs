// <copyright file="CloseManifestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// Puts every labelled shipment of a carrier in a warehouse on a new manifest.
/// </summary>
public sealed record CloseManifestCommand : ICommand<ManifestDto>, ITransactionalRequest
{
    /// <summary>Gets the warehouse.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the carrier.</summary>
    public Optional<Guid?> ShippingCarrierId { get; init; }

    /// <summary>Gets the day; today when not sent.</summary>
    public Optional<DateOnly?> ManifestDate { get; init; }
}
