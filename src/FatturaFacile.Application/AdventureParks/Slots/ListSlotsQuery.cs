// <copyright file="ListSlotsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// Lists the slot templates by start time.
/// </summary>
public sealed record ListSlotsQuery : IRequest<IReadOnlyList<SlotDto>>;
