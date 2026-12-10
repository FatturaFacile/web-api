// <copyright file="CreateShippingCarrierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Creates a carrier: its code, its name, the driver that talks to it and the connection settings of that driver.
/// </summary>
public sealed record CreateShippingCarrierCommand : ICommand<ShippingCarrierDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the code (required, at most 50 characters, unique in the tenant).
    /// </summary>
    public Optional<string?> Code { get; init; }

    /// <summary>
    /// Gets the name (required, at most 150 characters).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the driver code (required, one of the carrier drivers).
    /// </summary>
    public Optional<string?> Driver { get; init; }

    /// <summary>
    /// Gets the contract (account) number (at most 100 characters).
    /// </summary>
    public Optional<string?> ContractNumber { get; init; }

    /// <summary>
    /// Gets the tracking URL template (at most 255 characters).
    /// </summary>
    public Optional<string?> TrackingUrlTemplate { get; init; }

    /// <summary>
    /// Gets a value indicating whether the carrier can be used (default true).
    /// </summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>
    /// Gets the connection settings of the driver.
    /// </summary>
    public Optional<JsonElement?> Credentials { get; init; }
}
