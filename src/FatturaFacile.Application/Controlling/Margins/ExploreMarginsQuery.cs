// <copyright file="ExploreMarginsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Explores the margins of one dimension, a page at a time.</summary>
/// <param name="Filter">The query string.</param>
public sealed record ExploreMarginsQuery(MarginFilter Filter) : IQuery<MarginExploreDto>;
