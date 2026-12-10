// <copyright file="CarrierDriverDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// What a carrier driver needs and can do (the legacy "ShippingManager::definitions()"), for the carrier settings screen and the
/// validation of the credentials.
/// </summary>
/// <param name="Driver">The driver code.</param>
/// <param name="Name">The name of the carrier.</param>
/// <param name="Fields">The connection settings the driver reads.</param>
/// <param name="Sender">Whether the driver needs the address of the sender.</param>
/// <param name="Capabilities">What the driver can do.</param>
public sealed record CarrierDriverDefinition(string Driver, string Name, IReadOnlyList<CarrierDriverField> Fields, bool Sender, CarrierDriverCapabilities Capabilities);
