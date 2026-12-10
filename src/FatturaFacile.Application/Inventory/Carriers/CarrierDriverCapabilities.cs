// <copyright file="CarrierDriverCapabilities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// What a carrier driver can do.
/// </summary>
/// <param name="Rates">Whether the carrier has a rating API.</param>
/// <param name="Cancel">Whether a shipment can be cancelled with the carrier.</param>
/// <param name="LabelFormats">The label formats the driver prints.</param>
public sealed record CarrierDriverCapabilities(bool Rates, bool Cancel, IReadOnlyList<string> LabelFormats);
