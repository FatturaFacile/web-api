// <copyright file="GetVarianceWaterfallQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>Walks from the budget margin to the actual margin.</summary>
/// <param name="Filter">The query string.</param>
public sealed record GetVarianceWaterfallQuery(VarianceFilter Filter) : IQuery<WaterfallDto>;
