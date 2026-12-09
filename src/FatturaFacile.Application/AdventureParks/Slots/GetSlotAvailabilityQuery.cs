// <copyright file="GetSlotAvailabilityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// Gets the slots of a day with their stock per harness size.
/// </summary>
/// <param name="Date">The day as "yyyy-MM-dd", today when empty.</param>
public sealed record GetSlotAvailabilityQuery(string? Date) : IRequest<AvailabilityDto>;
