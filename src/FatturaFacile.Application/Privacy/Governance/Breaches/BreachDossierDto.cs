// <copyright file="BreachDossierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Breaches;

/// <summary>
/// The pre-filled notification draft of a data breach.
/// </summary>
/// <param name="Facts">The facts of the incident.</param>
/// <param name="Authorities">The authorities to notify.</param>
public sealed record BreachDossierDto(BreachDossierFactsDto Facts, IReadOnlyList<BreachAuthorityDto> Authorities);
