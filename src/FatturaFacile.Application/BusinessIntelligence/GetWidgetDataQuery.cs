// <copyright file="GetWidgetDataQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The figures of one widget.</summary>
/// <param name="Id">The widget.</param>
/// <param name="View">The choices of the viewer.</param>
public sealed record GetWidgetDataQuery(Guid Id, BiViewRequest View) : IQuery<WidgetDataDto>;
