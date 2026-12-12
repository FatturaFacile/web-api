// <copyright file="GetLatestWeighbridgeReadingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Gets the latest reading of a device.
/// </summary>
/// <param name="DeviceCode">The device code (required).</param>
public sealed record GetLatestWeighbridgeReadingQuery(string? DeviceCode) : IQuery<WeighbridgeReadingDto>;
