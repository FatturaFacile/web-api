// <copyright file="DockAvailabilityRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A dock of the availability matrix.</summary>
/// <param name="Id">The id.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="DockType">The dock type.</param>
public sealed record DockAvailabilityRefDto(
    Guid Id, string Code, string Name, string DockType);
