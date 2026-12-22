// <copyright file="GanacheTemperingInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Ganache;

/// <summary>
/// Optional tempering temperatures in degrees Celsius.
/// </summary>
/// <param name="Melt">The melting temperature.</param>
/// <param name="Cool">The pre-crystallization cooling temperature.</param>
/// <param name="Work">The working temperature.</param>
public sealed record GanacheTemperingInput(decimal? Melt, decimal? Cool, decimal? Work);
