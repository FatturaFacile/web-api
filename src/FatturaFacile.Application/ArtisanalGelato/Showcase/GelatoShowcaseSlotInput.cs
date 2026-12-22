// <copyright file="GelatoShowcaseSlotInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Showcase;

/// <summary>
/// A showcase slot assignment in a publish request.
/// </summary>
/// <param name="SlotNumber">The 1-based slot number (1..24).</param>
/// <param name="RecipeId">The balanced recipe identifier.</param>
public sealed record GelatoShowcaseSlotInput(int? SlotNumber, Guid? RecipeId);
