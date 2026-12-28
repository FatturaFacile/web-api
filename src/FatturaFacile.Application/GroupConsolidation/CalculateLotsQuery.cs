// <copyright file="CalculateLotsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Previews the unrealized profit of the lots of a perimeter.</summary>
/// <param name="PerimeterId">The perimeter.</param>
public sealed record CalculateLotsQuery(Guid PerimeterId) : IQuery<LotCalculationDto>;
