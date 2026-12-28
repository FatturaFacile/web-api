// <copyright file="GetCenterPnlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Gets the profit and loss of one center.</summary>
/// <param name="Id">The center.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record GetCenterPnlQuery(Guid Id, DateOnly? From, DateOnly? To) : IQuery<CenterPnlDto>;
