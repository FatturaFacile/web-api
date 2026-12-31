// <copyright file="TaxF24CompilationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>A compiled delegation.</summary>
/// <param name="F24">The delegation.</param>
/// <param name="Warnings">The warning codes.</param>
public sealed record TaxF24CompilationDto(TaxF24Dto F24, IReadOnlyList<string> Warnings);
