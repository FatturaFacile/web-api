// <copyright file="BeekeepingCensusWindowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The annual census window of a country.
/// </summary>
/// <param name="Start">The first day ("MM-dd").</param>
/// <param name="End">The last day ("MM-dd").</param>
public sealed record BeekeepingCensusWindowDto(string Start, string End);
