// <copyright file="GetRpAllocationActualsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Planned against actual hours of an allocation.</summary>
/// <param name="Id">The allocation.</param>
public sealed record GetRpAllocationActualsQuery(Guid Id) : IQuery<RpActualsDto>;
