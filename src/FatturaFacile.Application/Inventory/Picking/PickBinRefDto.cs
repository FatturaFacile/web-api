// <copyright file="PickBinRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// The bin of a pick line.
/// </summary>
/// <param name="Id">The bin.</param>
/// <param name="Code">The code.</param>
/// <param name="Barcode">The barcode.</param>
public sealed record PickBinRefDto(Guid Id, string Code, string Barcode);
