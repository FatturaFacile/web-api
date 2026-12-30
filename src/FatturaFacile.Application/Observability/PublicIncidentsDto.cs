// <copyright file="PublicIncidentsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The published incidents.</summary>
/// <param name="Active">The running ones.</param>
/// <param name="Recent">The resolved ones of the last 90 days.</param>
public sealed record PublicIncidentsDto(IReadOnlyList<PublicIncidentDto> Active, IReadOnlyList<PublicIncidentDto> Recent);
