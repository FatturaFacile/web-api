// <copyright file="GatewayMessageError.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingEdge.Telemetry;

/// <summary>A message that could not be read.</summary>
/// <param name="Index">Its position in the batch.</param>
/// <param name="Error">The reason.</param>
public sealed record GatewayMessageError(int Index, string Error);
