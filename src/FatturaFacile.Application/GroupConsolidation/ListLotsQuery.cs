// <copyright file="ListLotsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Lists the lots of a perimeter.</summary>
/// <param name="PerimeterId">The perimeter.</param>
public sealed record ListLotsQuery(Guid PerimeterId) : IQuery<IReadOnlyList<LotDto>>;
