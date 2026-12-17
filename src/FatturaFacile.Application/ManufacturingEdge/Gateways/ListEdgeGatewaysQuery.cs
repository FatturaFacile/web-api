// <copyright file="ListEdgeGatewaysQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingEdge.Gateways;

/// <summary>Lists the gateways.</summary>
public sealed record ListEdgeGatewaysQuery : IQuery<IReadOnlyList<EdgeGatewayDto>>;
