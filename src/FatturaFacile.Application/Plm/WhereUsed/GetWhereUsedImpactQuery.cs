// <copyright file="GetWhereUsedImpactQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.WhereUsed;

/// <summary>Analyses the impact of a change of an item.</summary>
/// <param name="ItemId">The item.</param>
/// <param name="Date">The effective date, today when null.</param>
public sealed record GetWhereUsedImpactQuery(Guid ItemId, string? Date) : IQuery<WhereUsedImpactDto>;
