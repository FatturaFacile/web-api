// <copyright file="PickWaveListRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// A pick list of a wave, as the list of waves shows it.
/// </summary>
/// <param name="Id">The pick list.</param>
/// <param name="PickListNumber">Its number.</param>
/// <param name="Status">Its status.</param>
public sealed record PickWaveListRefDto(Guid Id, string PickListNumber, string Status);
