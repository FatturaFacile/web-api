// <copyright file="CustomsBillingCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Whether the duty and VAT billed on a dossier are those assessed.</summary>
/// <param name="Matches">Whether every category matches.</param>
/// <param name="Lines">The categories.</param>
public sealed record CustomsBillingCheckDto(bool Matches, IReadOnlyList<CustomsBillingCheckLineDto> Lines);
