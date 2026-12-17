// <copyright file="NcrEightDDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>An 8D investigation of an NCR.</summary>
/// <param name="Id">The investigation.</param>
/// <param name="Number">The number.</param>
/// <param name="Status">The status.</param>
/// <param name="CurrentDiscipline">The current discipline, d1 to d8.</param>
public sealed record NcrEightDDto(Guid Id, string Number, string Status, string CurrentDiscipline);
