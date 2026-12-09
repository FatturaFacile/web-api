// <copyright file="EnasarcoOverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Enasarco;

/// <summary>
/// The Enasarco overview of a year.
/// </summary>
/// <param name="Rows">The position of every agent under the Italian regime.</param>
/// <param name="Year">The year of the overview.</param>
public sealed record EnasarcoOverviewDto(IReadOnlyList<EnasarcoOverviewRowDto> Rows, int Year);
