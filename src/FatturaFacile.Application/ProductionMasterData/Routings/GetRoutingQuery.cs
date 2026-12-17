// <copyright file="GetRoutingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Reads a routing with its operations.</summary>
/// <param name="Id">The routing.</param>
public sealed record GetRoutingQuery(Guid Id) : IQuery<RoutingDto>;
