// <copyright file="GetPnlOverviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Gets the profit and loss of every center.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record GetPnlOverviewQuery(DateOnly? From, DateOnly? To) : IQuery<IReadOnlyList<CenterScorecardDto>>;
