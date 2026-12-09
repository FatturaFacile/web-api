// <copyright file="DailyCheckItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.DailyChecks;

/// <summary>
/// A point of the opening check as received.
/// </summary>
/// <param name="Key">The key.</param>
/// <param name="Ok">Whether it is in order.</param>
/// <param name="Notes">The notes.</param>
public sealed record DailyCheckItemInput(string? Key, bool? Ok, string? Notes);
