// <copyright file="GetMarginParetoQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Classifies a dimension by net revenue.</summary>
/// <param name="Filter">The query string.</param>
public sealed record GetMarginParetoQuery(MarginFilter Filter) : IQuery<MarginParetoDto>;
