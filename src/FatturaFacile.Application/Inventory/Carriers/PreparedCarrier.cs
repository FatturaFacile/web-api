// <copyright file="PreparedCarrier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// A carrier whose driver exists and whose connection settings are complete, ready to be called.
/// </summary>
/// <param name="Definition">The definition of its driver.</param>
/// <param name="Credentials">Its stored settings.</param>
public sealed record PreparedCarrier(CarrierDriverDefinition Definition, JsonObject Credentials);
