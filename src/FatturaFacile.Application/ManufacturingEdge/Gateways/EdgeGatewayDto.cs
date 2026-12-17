// <copyright file="EdgeGatewayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingEdge.Gateways;

/// <summary>A registered gateway; the secret is never returned.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="IsActive">Whether it may send data.</param>
/// <param name="LastSeenAt">The last time it sent data.</param>
public sealed record EdgeGatewayDto(Guid Id, string Name, bool IsActive, DateTime? LastSeenAt);
