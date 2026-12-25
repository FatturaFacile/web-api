// <copyright file="ListOwnershipNodesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Lists the entities of a perimeter.</summary>
/// <param name="PerimeterId">The perimeter.</param>
public sealed record ListOwnershipNodesQuery(Guid PerimeterId)
    : IQuery<IReadOnlyList<NodeDto>>;
