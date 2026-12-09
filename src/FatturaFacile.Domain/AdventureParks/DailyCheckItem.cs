// <copyright file="DailyCheckItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// One point of the daily opening check of the courses.
/// </summary>
/// <param name="Key">One of <see cref="AdventureParksDefaults.DailyCheckItems"/>.</param>
/// <param name="Ok">Whether it is in order.</param>
/// <param name="Notes">The notes.</param>
public sealed record DailyCheckItem(string Key, bool Ok, string? Notes);
