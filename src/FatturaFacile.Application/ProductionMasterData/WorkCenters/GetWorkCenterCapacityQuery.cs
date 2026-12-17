// <copyright file="GetWorkCenterCapacityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Reads the capacity of a work center between two days.</summary>
/// <param name="Id">The work center.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record GetWorkCenterCapacityQuery(Guid Id, string? From, string? To) : IQuery<IReadOnlyList<CapacityDayDto>>;
