// <copyright file="ChecklistItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// A checklist point as received.
/// </summary>
/// <param name="Key">The key.</param>
/// <param name="Ok">Whether it is in order.</param>
public sealed record ChecklistItemInput(string? Key, bool? Ok);
