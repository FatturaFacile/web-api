// <copyright file="CustomsBillingCheckLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Assessed against billed for one category.</summary>
/// <param name="Category">"duty" or "import_vat".</param>
/// <param name="Assessed">What customs assessed.</param>
/// <param name="Billed">What is billed to the customer.</param>
/// <param name="Difference">Billed less assessed.</param>
/// <param name="Matches">Whether the two are equal.</param>
public sealed record CustomsBillingCheckLineDto(string Category, decimal Assessed, decimal Billed, decimal Difference, bool Matches);
