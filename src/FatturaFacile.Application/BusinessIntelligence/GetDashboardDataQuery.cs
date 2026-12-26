// <copyright file="GetDashboardDataQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The figures of every widget of a dashboard.</summary>
/// <param name="Id">The dashboard.</param>
/// <param name="View">The choices of the viewer.</param>
public sealed record GetDashboardDataQuery(Guid Id, BiViewRequest View) : IQuery<IReadOnlyList<WidgetDataDto>>;
