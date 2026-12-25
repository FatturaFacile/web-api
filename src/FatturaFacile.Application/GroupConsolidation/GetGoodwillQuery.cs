// <copyright file="GetGoodwillQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads the goodwill schedules of a perimeter.</summary>
/// <param name="PerimeterId">The perimeter.</param>
public sealed record GetGoodwillQuery(Guid PerimeterId) : IQuery<IReadOnlyList<GoodwillDto>>;
