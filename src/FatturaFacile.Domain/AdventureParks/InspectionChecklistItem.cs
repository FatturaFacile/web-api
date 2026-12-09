// <copyright file="InspectionChecklistItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// One point of the checklist of an inspection.
/// </summary>
/// <param name="Key">The key of the point.</param>
/// <param name="Ok">Whether it is in order.</param>
public sealed record InspectionChecklistItem(string Key, bool Ok);
