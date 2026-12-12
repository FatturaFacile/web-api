// <copyright file="SlottingRuleSelection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The items a slotting rule applies to.
/// </summary>
/// <param name="AbcClass">The ABC class.</param>
/// <param name="MinVelocity">The lowest velocity.</param>
/// <param name="MaxVelocity">The highest velocity.</param>
public sealed record SlottingRuleSelection(string? AbcClass, decimal? MinVelocity, decimal? MaxVelocity);
