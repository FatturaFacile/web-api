// <copyright file="UpdateShippingCarrierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Changes the connection settings of a carrier. The driver and the code never change. A credential left out or sent empty keeps its
/// stored value.
/// </summary>
/// <param name="Id">The carrier.</param>
public sealed record UpdateShippingCarrierCommand(Guid Id) : ICommand<ShippingCarrierDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the name (at most 150 characters; when sent it cannot be null).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the contract (account) number (at most 100 characters).
    /// </summary>
    public Optional<string?> ContractNumber { get; init; }

    /// <summary>
    /// Gets the tracking URL template (at most 255 characters).
    /// </summary>
    public Optional<string?> TrackingUrlTemplate { get; init; }

    /// <summary>
    /// Gets a value indicating whether the carrier can be used.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>
    /// Gets the connection settings to merge into the stored ones.
    /// </summary>
    public Optional<JsonElement?> Credentials { get; init; }
}
