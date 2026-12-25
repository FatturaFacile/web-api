// <copyright file="GetOwnershipTreeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads the ownership tree of a perimeter.</summary>
/// <param name="PerimeterId">The perimeter.</param>
public sealed record GetOwnershipTreeQuery(Guid PerimeterId)
    : IQuery<OwnershipTreeDto>;
