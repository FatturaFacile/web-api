// <copyright file="GetRtiUnitTimelineQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The history of a unit.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetRtiUnitTimelineQuery(Guid Id) : IQuery<RtiTimelineDto>;
