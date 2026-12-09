// <copyright file="ListZonesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Zones;

/// <summary>
/// Lists the commission zones by code.
/// </summary>
public sealed record ListZonesQuery : IRequest<IReadOnlyList<ZoneDto>>;
