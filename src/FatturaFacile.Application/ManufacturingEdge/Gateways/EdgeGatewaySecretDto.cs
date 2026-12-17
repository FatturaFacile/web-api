// <copyright file="EdgeGatewaySecretDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingEdge.Gateways;

/// <summary>A new gateway with its secret, returned only once.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="Secret">The shared HMAC secret.</param>
public sealed record EdgeGatewaySecretDto(Guid Id, string Name, string Secret);
