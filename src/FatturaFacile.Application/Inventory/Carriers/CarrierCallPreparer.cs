// <copyright file="CarrierCallPreparer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Checks that a carrier can be called (the legacy "AbstractCarrierDriver::credentials()"): its driver exists, every required setting
/// has a value, the sender is set and the contract number is there, because the API of a carrier takes it as the account.
/// </summary>
/// <param name="vault">The credential vault.</param>
public sealed class CarrierCallPreparer(CarrierCredentialVault vault)
{
    /// <summary>
    /// Prepares a carrier for a call to its API.
    /// </summary>
    /// <param name="carrier">The carrier.</param>
    /// <returns>The definition of its driver and its stored settings.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The driver is unknown or a setting is missing.</exception>
    public PreparedCarrier Prepare(ShippingCarrier carrier)
    {
        ArgumentNullException.ThrowIfNull(carrier);
        var definition = CarrierDrivers.Find(carrier.Driver) ?? throw InventoryErrors.DriverUnavailable(carrier.Driver);
        var credentials = vault.Open(carrier.CredentialsProtected);
        if (!string.Equals(definition.Driver, CarrierDrivers.Local, StringComparison.Ordinal))
        {
            EnsureComplete(carrier, definition, credentials);
        }

        return new PreparedCarrier(definition, credentials);
    }

    private static void EnsureComplete(ShippingCarrier carrier, CarrierDriverDefinition definition, System.Text.Json.Nodes.JsonObject credentials)
    {
        foreach (var field in definition.Fields.Where(f => f.Required))
        {
            if (string.IsNullOrEmpty(CarrierCredentialVault.Text(credentials, field.Key)))
            {
                throw InventoryErrors.MissingCredential(carrier.Code, field.Key);
            }
        }

        if (credentials[CarrierDrivers.SenderKey] is not System.Text.Json.Nodes.JsonObject { Count: > 0 })
        {
            throw InventoryErrors.MissingCredential(carrier.Code, CarrierDrivers.SenderKey);
        }

        if (string.IsNullOrEmpty(carrier.ContractNumber))
        {
            throw InventoryErrors.MissingContract(carrier.Code, definition.Name);
        }
    }
}
