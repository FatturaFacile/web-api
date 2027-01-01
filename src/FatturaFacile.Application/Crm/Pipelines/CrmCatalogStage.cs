// <copyright file="CrmCatalogStage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>An entry of the standard sales catalog.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Sequence">The sequence.</param>
/// <param name="Probability">The probability.</param>
/// <param name="ForecastCategory">The forecast category.</param>
/// <param name="IsWon">The is won.</param>
/// <param name="IsLost">The is lost.</param>
/// <param name="StaleDays">The stale days.</param>
/// <param name="Translations">The translations.</param>
public sealed record CrmCatalogStage(string Code, string Name, int Sequence, decimal Probability, string ForecastCategory, bool IsWon, bool IsLost, int StaleDays, string Translations);
