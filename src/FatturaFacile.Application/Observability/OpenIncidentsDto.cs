// <copyright file="OpenIncidentsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The unresolved incidents by severity.</summary>
/// <param name="Info">The informational ones.</param>
/// <param name="Warning">The warnings.</param>
/// <param name="Critical">The critical ones.</param>
public sealed record OpenIncidentsDto(int Info, int Warning, int Critical);
